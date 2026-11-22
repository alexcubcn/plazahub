import { Routes } from '@angular/router';

export const propietarioRoutes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  {
    path: 'dashboard',
    loadComponent: () => import('./dashboard/dashboard.component').then(m => m.DashboardPropietarioComponent),
  },
  {
    path: 'plazas',
    loadComponent: () => import('./plazas/plazas.component').then(m => m.PlazasPropietarioComponent),
  },
  {
    path: 'contratos',
    loadComponent: () => import('./contratos/contratos.component').then(m => m.ContratosPropietarioComponent),
  },
  {
    path: 'contratos/:id',
    loadComponent: () => import('./contratos/contrato-detalle.component').then(m => m.ContratoDetalleComponent),
  },
  {
    path: 'pagos',
    loadComponent: () => import('./pagos/pagos.component').then(m => m.PagosPropietarioComponent),
  },
  {
    path: 'comunicados',
    loadComponent: () => import('./comunicados/comunicados.component').then(m => m.ComunicadosComponent),
  },
  {
    path: 'comunicados/:id',
    loadComponent: () => import('./comunicados/comunicado-detalle.component').then(m => m.ComunicadoDetalleComponent),
  },
  {
    path: 'reuniones',
    loadComponent: () => import('./reuniones/reuniones.component').then(m => m.ReunionesComponent),
  },
  {
    path: 'documentos',
    loadComponent: () => import('./documentos/documentos.component').then(m => m.DocumentosComponent),
  },
  {
    path: 'directorio',
    loadComponent: () => import('./directorio/directorio.component').then(m => m.DirectorioComponent),
  },
  {
    path: 'incidencias',
    loadComponent: () => import('./incidencias/incidencias.component').then(m => m.IncidenciasComponent),
  },
  {
    path: 'incidencias/nueva',
    loadComponent: () => import('./incidencias/nueva-incidencia.component').then(m => m.NuevaIncidenciaComponent),
  },
  {
    path: 'sugerencias',
    loadComponent: () => import('./sugerencias/sugerencias.component').then(m => m.SugerenciasComponent),
  },
  {
    path: 'sugerencias/nueva',
    loadComponent: () => import('./sugerencias/nueva-sugerencia.component').then(m => m.NuevaSugerenciaComponent),
  },
  {
    path: 'solicitudes',
    loadComponent: () => import('./solicitudes/solicitudes.component').then(m => m.SolicitudesPropietarioComponent),
  },
];
