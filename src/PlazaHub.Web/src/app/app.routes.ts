import { Routes } from '@angular/router';
import { PublicLayoutComponent } from './public/layout/public-layout.component';

export const routes: Routes = [
  {
    path: '',
    component: PublicLayoutComponent,
    children: [
      { path: '', redirectTo: 'plazas/alquiler', pathMatch: 'full' },
      {
        path: 'plazas/alquiler',
        loadComponent: () =>
          import('./public/catalog/alquiler/alquiler-listado.component').then(
            m => m.AlquilerListadoComponent
          )
      },
      {
        path: 'plazas/alquiler/:id',
        loadComponent: () =>
          import('./public/catalog/alquiler/alquiler-ficha.component').then(
            m => m.AlquilerFichaComponent
          )
      },
      {
        path: 'plazas/comprar',
        loadComponent: () =>
          import('./public/catalog/comprar/comprar-listado.component').then(
            m => m.ComprarListadoComponent
          )
      },
      {
        path: 'plazas/comprar/:id',
        loadComponent: () =>
          import('./public/catalog/comprar/comprar-ficha.component').then(
            m => m.ComprarFichaComponent
          )
      },
      {
        path: 'aparcar-ahora',
        loadComponent: () =>
          import('./public/aparcar-ahora/aparcar-ahora.component').then(
            m => m.AparcarAhoraComponent
          )
      }
    ]
  },
  { path: '**', redirectTo: 'plazas/alquiler' }
];
