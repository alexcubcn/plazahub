import { HttpInterceptorFn, HttpRequest, HttpHandlerFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { BehaviorSubject, catchError, filter, switchMap, take, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';
import { environment } from '../../../environments/environment';

let isRefreshing = false;
const refreshSubject = new BehaviorSubject<string | null>(null);

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  const apiReq = prependBaseUrl(req);
  const token = auth.getAccessToken();
  const authReq = addAuthHeader(apiReq, token);

  return next(authReq).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 503 && error.error?.code === 'PARKING_INACTIVE') {
        router.navigate(['/parking-inactivo']);
        return throwError(() => error);
      }

      // Only attempt token refresh if we actually sent an auth token with this request.
      // Anonymous endpoints should never trigger the logout/redirect dance.
      const sentToken = !!token && apiReq.url.includes('/api/');
      const isAuthEndpoint = apiReq.url.includes('/auth/');
      if (error.status === 401 && sentToken && !isAuthEndpoint) {
        return handle401(authReq, next, auth);
      }
      return throwError(() => error);
    })
  );
};

function prependBaseUrl(req: HttpRequest<unknown>): HttpRequest<unknown> {
  if (req.url.startsWith('/api/')) {
    return req.clone({ url: `${environment.apiUrl}${req.url}` });
  }
  return req;
}

function addAuthHeader(req: HttpRequest<unknown>, token: string | null): HttpRequest<unknown> {
  if (token && req.url.includes('/api/')) {
    return req.clone({ setHeaders: { Authorization: `Bearer ${token}` } });
  }
  return req;
}

function handle401(
  req: HttpRequest<unknown>,
  next: HttpHandlerFn,
  auth: AuthService
) {
  if (!isRefreshing) {
    isRefreshing = true;
    refreshSubject.next(null);

    return auth.refreshToken().pipe(
      switchMap(newToken => {
        isRefreshing = false;
        refreshSubject.next(newToken);
        return next(addAuthHeader(req, newToken));
      }),
      catchError(err => {
        isRefreshing = false;
        refreshSubject.next(null);
        auth.logout().subscribe();
        return throwError(() => err);
      })
    );
  }

  return refreshSubject.pipe(
    filter(token => token !== null),
    take(1),
    switchMap(token => next(addAuthHeader(req, token)))
  );
}
