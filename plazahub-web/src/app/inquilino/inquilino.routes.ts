import { Routes } from '@angular/router';

export const inquilinoRoutes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  {
    path: 'dashboard',
    loadComponent: () => import('./dashboard/dashboard.component').then(m => m.DashboardInquilinoComponent),
  },
  {
    path: 'contrato',
    loadComponent: () => import('./contrato/contrato.component').then(m => m.ContratoInquilinoComponent),
  },
  {
    path: 'pagos',
    loadComponent: () => import('./pagos/pagos.component').then(m => m.PagosInquilinoComponent),
  },
  {
    path: 'comunicados',
    loadComponent: () => import('./comunicados/comunicados.component').then(m => m.ComunicadosInquilinoComponent),
  },
  {
    path: 'comunicados/:id',
    loadComponent: () => import('./comunicados/comunicado-detalle.component').then(m => m.ComunicadoDetalleInquilinoComponent),
  },
  {
    path: 'reuniones',
    loadComponent: () => import('./reuniones/reuniones.component').then(m => m.ReunionesInquilinoComponent),
  },
  {
    path: 'documentos',
    loadComponent: () => import('./documentos/documentos.component').then(m => m.DocumentosInquilinoComponent),
  },
  {
    path: 'directorio',
    loadComponent: () => import('./directorio/directorio.component').then(m => m.DirectorioInquilinoComponent),
  },
  {
    path: 'incidencias',
    loadComponent: () => import('./incidencias/incidencias.component').then(m => m.IncidenciasInquilinoComponent),
  },
  {
    path: 'incidencias/nueva',
    loadComponent: () => import('./incidencias/nueva-incidencia.component').then(m => m.NuevaIncidenciaInquilinoComponent),
  },
  {
    path: 'sugerencias',
    loadComponent: () => import('./sugerencias/sugerencias.component').then(m => m.SugerenciasInquilinoComponent),
  },
  {
    path: 'sugerencias/nueva',
    loadComponent: () => import('./sugerencias/nueva-sugerencia.component').then(m => m.NuevaSugerenciaInquilinoComponent),
  },
  {
    path: 'garita',
    loadComponent: () => import('./garita/garita-inquilino.component').then(m => m.GaritaInquilinoComponent),
  },
];
