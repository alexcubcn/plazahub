import { inject } from '@angular/core';
import { CanActivateFn, Router, ActivatedRouteSnapshot } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { AppRole } from '../models/auth.models';

export const roleGuard: CanActivateFn = (route: ActivatedRouteSnapshot) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  const requiredRoles: AppRole[] = route.data?.['roles'] ?? [];
  const user = auth.currentUser$.value;

  if (user && requiredRoles.includes(user.role)) return true;

  router.navigate(['/auth/login']);
  return false;
};
