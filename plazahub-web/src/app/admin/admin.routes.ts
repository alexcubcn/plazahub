import { Routes } from '@angular/router';

export const adminRoutes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  {
    path: 'dashboard',
    loadComponent: () =>
      import('./dashboard/dashboard.component').then((m) => m.DashboardComponent),
  },
  {
    path: 'plazas',
    loadComponent: () => import('./plazas/plazas.component').then(m => m.PlazasAdminComponent),
  },
  {
    path: 'propietarios/:id',
    loadComponent: () => import('./propietarios/ficha/propietario-ficha.component').then(m => m.PropietarioFichaComponent),
  },
  {
    path: 'propietarios',
    loadComponent: () => import('./propietarios/propietarios.component').then(m => m.PropietariosAdminComponent),
  },
  {
    path: 'contratos',
    loadComponent: () => import('./contratos/contratos.component').then(m => m.ContratosAdminComponent),
  },
  {
    path: 'pagos',
    loadComponent: () => import('./pagos/pagos.component').then(m => m.PagosAdminComponent),
  },
  {
    path: 'solicitudes',
    loadComponent: () => import('./solicitudes/solicitudes.component').then(m => m.SolicitudesAdminComponent),
  },
  {
    path: 'gestores',
    loadComponent: () => import('./gestores/gestores.component').then(m => m.GestoresAdminComponent),
  },
  {
    path: 'turnos',
    loadComponent: () => import('./turnos/turnos.component').then(m => m.TurnosAdminComponent),
  },
  {
    path: 'comunicados',
    loadComponent: () => import('./comunicados/comunicados.component').then(m => m.ComunicadosAdminComponent),
  },
  {
    path: 'incidencias',
    loadComponent: () => import('./incidencias/incidencias.component').then(m => m.IncidenciasAdminComponent),
  },
  {
    path: 'sugerencias',
    loadComponent: () => import('./sugerencias/sugerencias-admin.component').then(m => m.SugerenciasAdminComponent),
  },
  {
    path: 'gastos',
    loadComponent: () => import('./gastos/gastos.component').then(m => m.GastosAdminComponent),
  },
  {
    path: 'configuracion',
    loadComponent: () => import('./configuracion/configuracion.component').then(m => m.ConfiguracionAdminComponent),
  },
  {
    path: 'garita',
    loadComponent: () => import('./garita/garita-calendario.component').then(m => m.GaritaCalendarioAdminComponent),
  },
  {
    path: 'documentos',
    loadComponent: () => import('./documentos/documentos-admin.component').then(m => m.DocumentosAdminComponent),
  },
];
