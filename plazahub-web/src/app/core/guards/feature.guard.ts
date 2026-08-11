import { CanActivateFn, ActivatedRouteSnapshot } from '@angular/router';

export const featureGuard: CanActivateFn = (_route: ActivatedRouteSnapshot) => {
  // Stub: feature flag check implemented in Change 12 (FLEX module)
  // Route data expected: data: { feature: 'FLEX' | 'BARRERAS' | 'REPORTING_AVANZADO' }
  return true;
};
