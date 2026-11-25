import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./public/public-shell').then((m) => m.PublicShellComponent),
    loadChildren: () =>
      import('./public/public.routes').then((m) => m.publicRoutes),
  },
  {
    path: 'auth',
    loadComponent: () =>
      import('./auth/auth-shell').then((m) => m.AuthShellComponent),
    loadChildren: () =>
      import('./auth/auth.routes').then((m) => m.authRoutes),
  },
  {
    path: 'propietario',
    canActivate: [authGuard, roleGuard],
    data: { roles: ['PROPIETARIO', 'ADMIN', 'SUPER_ADMIN'] },
    loadComponent: () =>
      import('./propietario/propietario-shell').then((m) => m.PropietarioShellComponent),
    loadChildren: () =>
      import('./propietario/propietario.routes').then((m) => m.propietarioRoutes),
  },
  {
    path: 'inquilino',
    canActivate: [authGuard, roleGuard],
    data: { roles: ['INQUILINO', 'PROPIETARIO', 'ADMIN', 'SUPER_ADMIN'] },
    loadComponent: () =>
      import('./inquilino/inquilino-shell').then((m) => m.InquilinoShellComponent),
    loadChildren: () =>
      import('./inquilino/inquilino.routes').then((m) => m.inquilinoRoutes),
  },
  {
    path: 'gestor',
    canActivate: [authGuard, roleGuard],
    data: { roles: ['GESTOR', 'ADMIN', 'SUPER_ADMIN'] },
    loadComponent: () =>
      import('./gestor/gestor-shell').then((m) => m.GestorShellComponent),
    loadChildren: () =>
      import('./gestor/gestor.routes').then((m) => m.gestorRoutes),
  },
  {
    path: 'admin',
    canActivate: [authGuard, roleGuard],
    data: { roles: ['ADMIN', 'SUPER_ADMIN'] },
    loadComponent: () =>
      import('./admin/admin-shell').then((m) => m.AdminShellComponent),
    loadChildren: () =>
      import('./admin/admin.routes').then((m) => m.adminRoutes),
  },
  {
    path: 'vigilante',
    canActivate: [authGuard, roleGuard],
    data: { roles: ['VIGILANTE'] },
    loadComponent: () =>
      import('./vigilante/vigilante-shell').then((m) => m.VigilanteShellComponent),
    loadChildren: () =>
      import('./vigilante/vigilante.routes').then((m) => m.vigilanteRoutes),
  },
  {
    path: 'superadmin',
    canActivate: [authGuard, roleGuard],
    data: { roles: ['SUPER_ADMIN'] },
    loadComponent: () =>
      import('./superadmin/superadmin-shell').then((m) => m.SuperadminShellComponent),
    loadChildren: () =>
      import('./superadmin/superadmin.routes').then((m) => m.superadminRoutes),
  },
  {
    path: 'parking-inactivo',
    loadComponent: () =>
      import('./shared/parking-inactivo/parking-inactivo.component').then((m) => m.ParkingInactivoComponent),
  },
  { path: '**', redirectTo: '' },
];
