import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { BehaviorSubject, Observable, tap, map } from 'rxjs';
import { AppRole, AuthUser, LoginResponse, RefreshResponse } from '../models/auth.models';

const TOKEN_KEY = 'parkinghub_access_token';

const ROLE_CLAIM = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';

interface JwtPayload extends Record<string, unknown> {
  sub: string;
  email: string;
  parking_id: string;
  exp: number;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);

  readonly currentUser$ = new BehaviorSubject<AuthUser | null>(null);

  constructor() {
    const token = localStorage.getItem(TOKEN_KEY);
    if (token) {
      const user = this.decodeToken(token);
      if (user) {
        this.currentUser$.next(user);
      } else {
        localStorage.removeItem(TOKEN_KEY);
      }
    }
  }

  login(email: string, password: string): Observable<void> {
    return this.http
      .post<{ success: boolean; data: LoginResponse }>('/api/v1/auth/login', { email, password })
      .pipe(
        tap(res => {
          localStorage.setItem(TOKEN_KEY, res.data.accessToken);
          const user = this.decodeToken(res.data.accessToken);
          this.currentUser$.next(user);
        }),
        map(() => void 0)
      );
  }

  logout(): Observable<void> {
    return this.http
      .post<void>('/api/v1/auth/logout', {})
      .pipe(
        tap({
          next: () => this.clearSession(),
          error: () => this.clearSession()
        }),
        map(() => void 0)
      );
  }

  refreshToken(): Observable<string> {
    return this.http
      .post<{ success: boolean; data: RefreshResponse }>('/api/v1/auth/refresh', {})
      .pipe(
        tap(res => {
          localStorage.setItem(TOKEN_KEY, res.data.accessToken);
          const user = this.decodeToken(res.data.accessToken);
          this.currentUser$.next(user);
        }),
        map(res => res.data.accessToken)
      );
  }

  isAuthenticated(): boolean {
    const token = localStorage.getItem(TOKEN_KEY);
    if (!token) return false;
    const payload = this.parsePayload(token);
    if (!payload) return false;
    if (Date.now() / 1000 >= payload.exp) {
      localStorage.removeItem(TOKEN_KEY);
      this.currentUser$.next(null);
      return false;
    }
    return true;
  }

  hasRole(role: AppRole): boolean {
    const user = this.currentUser$.value;
    return user?.role === role;
  }

  getAccessToken(): string | null {
    return localStorage.getItem(TOKEN_KEY);
  }

  getRolePortal(): string {
    const role = this.currentUser$.value?.role;
    const map: Record<AppRole, string> = {
      SUPER_ADMIN: '/superadmin',
      ADMIN: '/admin',
      GESTOR: '/gestor',
      VIGILANTE: '/vigilante',
      PROPIETARIO: '/propietario',
      INQUILINO: '/inquilino'
    };
    return role ? (map[role] ?? '/') : '/';
  }

  private clearSession(): void {
    const hadSession = !!this.currentUser$.value;
    localStorage.removeItem(TOKEN_KEY);
    this.currentUser$.next(null);
    if (hadSession) {
      this.router.navigate(['/auth/login']);
    }
  }

  private decodeToken(token: string): AuthUser | null {
    const payload = this.parsePayload(token);
    if (!payload) return null;
    if (Date.now() / 1000 >= payload.exp) return null;
    const role = (payload[ROLE_CLAIM] ?? payload['role']) as AppRole | undefined;
    if (!role) return null;
    return {
      id: payload.sub,
      email: payload.email,
      role,
      fullName: '',
      parkingId: payload.parking_id || null
    };
  }

  private parsePayload(token: string): JwtPayload | null {
    try {
      const parts = token.split('.');
      if (parts.length !== 3) return null;
      return JSON.parse(atob(parts[1])) as JwtPayload;
    } catch {
      return null;
    }
  }
}
