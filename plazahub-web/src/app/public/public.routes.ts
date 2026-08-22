import { Routes } from '@angular/router';

export const publicRoutes: Routes = [
  { path: '', redirectTo: 'plazas/alquiler', pathMatch: 'full' },
  {
    path: 'plazas/alquiler',
    loadComponent: () =>
      import('./catalog/alquiler/alquiler-listado.component').then(m => m.AlquilerListadoComponent)
  },
  {
    path: 'plazas/alquiler/:id',
    loadComponent: () =>
      import('./catalog/alquiler/alquiler-ficha.component').then(m => m.AlquilerFichaComponent)
  },
  {
    path: 'plazas/comprar',
    loadComponent: () =>
      import('./catalog/comprar/comprar-listado.component').then(m => m.ComprarListadoComponent)
  },
  {
    path: 'plazas/comprar/:id',
    loadComponent: () =>
      import('./catalog/comprar/comprar-ficha.component').then(m => m.ComprarFichaComponent)
  },
  {
    path: 'aparcar-ahora',
    loadComponent: () =>
      import('./aparcar-ahora/aparcar-ahora.component').then(m => m.AparcarAhoraComponent)
  }
];
