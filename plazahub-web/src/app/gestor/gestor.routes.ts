import { Routes } from '@angular/router';

export const gestorRoutes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  {
    path: 'dashboard',
    loadComponent: () => import('./dashboard/dashboard.component').then(m => m.DashboardGestorComponent),
  },
  {
    path: 'turno',
    loadComponent: () => import('./turno/turno.component').then(m => m.TurnoGestorComponent),
  },
  {
    path: 'turnos',
    loadComponent: () => import('./turnos/turnos.component').then(m => m.HistorialTurnosComponent),
  },
  {
    path: 'plazas',
    loadComponent: () => import('./plazas/plazas.component').then(m => m.PlazasDelegadasComponent),
  },
  {
    path: 'cobros',
    loadComponent: () => import('./cobros/cobros.component').then(m => m.CobrosGaritaComponent),
  },
  {
    path: 'solicitudes',
    loadComponent: () => import('./solicitudes/solicitudes.component').then(m => m.SolicitudesGestorComponent),
  },
  {
    path: 'incidencias',
    loadComponent: () => import('./incidencias/incidencias.component').then(m => m.IncidenciasGestorComponent),
  },
  {
    path: 'incidencias/nueva',
    loadComponent: () => import('./incidencias/nueva-incidencia.component').then(m => m.NuevaIncidenciaGestorComponent),
  },
  {
    path: 'comunicados',
    loadComponent: () => import('./comunicados/comunicados.component').then(m => m.ComunicadosGestorComponent),
  },
  {
    path: 'garita',
    loadComponent: () => import('./garita/garita-gestor.component').then(m => m.GaritaGestorComponent),
  },
];
