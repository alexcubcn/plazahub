import { HttpInterceptorFn, HttpRequest, HttpHandlerFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { Subject, catchError, switchMap, take, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';
import { environment } from '../../../environments/environment';

let isRefreshing = false;
// Emits the new token on success, errors on failure — so waiting requests don't hang.
let refreshSubject = new Subject<string>();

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
    refreshSubject = new Subject<string>(); // fresh subject for this refresh cycle

    return auth.refreshToken().pipe(
      switchMap(newToken => {
        isRefreshing = false;
        refreshSubject.next(newToken);
        refreshSubject.complete();
        return next(addAuthHeader(req, newToken));
      }),
      catchError(err => {
        isRefreshing = false;
        refreshSubject.error(err); // unblocks all waiting requests so they fail too
        auth.logout().subscribe();
        return throwError(() => err);
      })
    );
  }

  // Another refresh is already in progress — wait for it to resolve.
  // refreshSubject will either emit the new token (proceed) or error (propagate).
  return refreshSubject.pipe(
    take(1),
    switchMap(token => next(addAuthHeader(req, token)))
  );
}
