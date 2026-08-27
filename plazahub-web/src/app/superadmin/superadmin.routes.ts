import { Routes } from '@angular/router';

export const superadminRoutes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  {
    path: 'dashboard',
    loadComponent: () =>
      import('./dashboard/dashboard.component').then((m) => m.DashboardSuperadminComponent),
  },
  {
    path: 'parkings',
    loadComponent: () =>
      import('./parkings/parkings.component').then((m) => m.ParkingsSuperadminComponent),
  },
];
