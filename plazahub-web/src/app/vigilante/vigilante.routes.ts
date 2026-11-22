import { Routes } from '@angular/router';

export const vigilanteRoutes: Routes = [
  { path: '', redirectTo: 'turno', pathMatch: 'full' },
  {
    path: 'turno',
    loadComponent: () => import('./turno/vigilante-turno.component').then(m => m.VigilanteTurnoComponent),
  },
  {
    path: 'incidencias',
    loadComponent: () => import('./incidencias/vigilante-incidencias.component').then(m => m.VigilanteIncidenciasComponent),
  },
  {
    path: 'garita',
    loadComponent: () => import('./garita/vigilante-garita.component').then(m => m.VigilanteGaritaComponent),
  },
  {
    path: 'comunicados',
    loadComponent: () => import('./comunicados/vigilante-comunicados.component').then(m => m.VigilanteComunicadosComponent),
  },
];
