import { Routes } from '@angular/router';

export const authRoutes: Routes = [
  {
    path: 'login',
    loadComponent: () =>
      import('./login/login-page.component').then((m) => m.LoginPageComponent),
  },
  {
    path: 'invite/:token',
    loadComponent: () =>
      import('./accept-invite/accept-invite-page.component').then(
        (m) => m.AcceptInvitePageComponent
      ),
  },
  { path: '**', redirectTo: 'login' },
];
