import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

export interface ParkingActual {
  id: string;
  slug: string;
  modulosActivos: string[];
  plantas: number[];
  alturaMaximaMetros: number | null;
  anchoMaximoMetros: number | null;
  prefijoPlaza: string | null;
  separadorPlaza: string | null;
  digitosPlaza: number;
}

export interface PropietarioAdmin {
  id: string;
  parkingId: string;
  userId?: string;
  nombreCompleto: string;
  nif: string;
  telefono: string;
  email: string;
  iban?: string;
  direccion?: string;
  notas?: string;
  numPlazas: number;
  tieneCuenta: boolean;
  createdAt: string;
  updatedAt: string;
}

export interface ContratoAdmin {
  id: string;
  plazaId: string;
  numeroPlaza: string;
  inquilinoId: string;
  nombreInquilino: string;
  solicitudId?: string;
  fechaInicio: string;
  fechaFin?: string;
  precioMensual: number;
  estado: string;
  metodoPagoConfigurado: string;
  notasInternas?: string;
  createdAt: string;
}

export interface ConfiguracionTurnos {
  id: string;
  parkingId: string;
  numTurnos: number;
  horarios: HorarioTurno[];
  createdAt: string;
  updatedAt: string;
}

export interface HorarioTurno {
  numero: number;
  nombre: string;
  horaInicio: string;
  horaFin: string;
}

export interface TurnoAdmin {
  id: string;
  gestorId: string;
  nombreGestor: string;
  fechaInicio: string;
  fechaFin?: string;
  estado: string;
  tipoTurno: string;
  efectivoCobrado?: number;
  efectivoEntregadoPropietarios?: number;
  efectivoEnCajaCierre?: number;
  notasCierre?: string;
  createdAt: string;
}

export interface ComunicadoAdmin {
  id: string;
  titulo: string;
  tipo: string;
  destinatarios: string;
  publicadoEn: string;
  leido: boolean;
}

export interface CategoriaGasto {
  id: string;
  nombre: string;
  descripcion?: string;
  activa: boolean;
  createdAt: string;
}

export interface GastoComunidad {
  id: string;
  categoriaId: string;
  categoriaNombre: string;
  importe: number;
  fecha: string;
  descripcion: string;
  proveedor?: string;
  esRecurrente: boolean;
  documentoUrl?: string;
  creadoPorId?: string;
  creadoPorNombre?: string;
  createdAt: string;
}

@Injectable({ providedIn: 'root' })
export class AdminService {
  private readonly http = inject(HttpClient);

  getParkingActual(): Observable<ParkingActual> {
    return this.http
      .get<{ data: ParkingActual }>('/api/v1/parkings/current')
      .pipe(map(r => r.data));
  }

  updateParkingFisica(req: {
    alturaMaximaMetros?: number | null;
    anchoMaximoMetros?: number | null;
    plantas?: number[];
    prefijoPlaza?: string | null;
    separadorPlaza?: string | null;
    digitosPlaza?: number | null;
  }): Observable<ParkingActual> {
    return this.http
      .patch<{ data: ParkingActual }>('/api/v1/parkings/current', req)
      .pipe(map(r => r.data));
  }

  previewBulk(desde: number, hasta: number, planta?: number): Observable<{ numerosACrear: string[]; colisiones: string[] }> {
    let params = new HttpParams().set('desde', desde).set('hasta', hasta);
    if (planta != null) params = params.set('planta', planta);
    return this.http
      .get<{ data: { numerosACrear: string[]; colisiones: string[] } }>('/api/v1/spots/bulk/preview', { params })
      .pipe(map(r => r.data));
  }

  crearBulk(desde: number, hasta: number, planta?: number): Observable<{ creadas: number; saltadas: number }> {
    return this.http
      .post<{ data: { creadas: number; saltadas: number } }>('/api/v1/spots/bulk', { desde, hasta, planta })
      .pipe(map(r => r.data));
  }

  // ── Propietarios ────────────────────────────────────────────────
  getPropietarios(): Observable<PropietarioAdmin[]> {
    return this.http
      .get<{ data: PropietarioAdmin[] }>('/api/v1/propietarios')
      .pipe(map(r => r.data ?? []));
  }

  invitar(emailDestino: string, rolDestino: string, parkingId: string, nombreCompleto?: string): Observable<void> {
    return this.http.post<void>('/api/v1/invitations', { emailDestino, rolDestino, parkingId });
  }

  eliminarPropietario(id: string): Observable<void> {
    return this.http.delete<void>(`/api/v1/propietarios/${id}`);
  }

  // ── Contratos ────────────────────────────────────────────────────
  getContratos(estado?: string): Observable<ContratoAdmin[]> {
    let params = new HttpParams();
    if (estado) params = params.set('estado', estado);
    return this.http
      .get<{ data: ContratoAdmin[] }>('/api/v1/contratos', { params })
      .pipe(map(r => r.data ?? []));
  }

  actualizarEstadoContrato(id: string, estado: string): Observable<void> {
    return this.http.patch<void>(`/api/v1/contratos/${id}/estado`, { estado });
  }

  // ── Turnos ───────────────────────────────────────────────────────
  getHistorialTurnos(): Observable<TurnoAdmin[]> {
    return this.http
      .get<{ data: TurnoAdmin[] }>('/api/v1/turnos?estado=CERRADO')
      .pipe(map(r => r.data ?? []));
  }

  getConfiguracionTurnos(parkingId: string): Observable<ConfiguracionTurnos> {
    return this.http
      .get<{ data: ConfiguracionTurnos }>(`/api/v1/parkings/${parkingId}/configuracion-turnos`)
      .pipe(map(r => r.data));
  }

  actualizarConfiguracionTurnos(parkingId: string, req: { numTurnos: number; horarios: HorarioTurno[] }): Observable<ConfiguracionTurnos> {
    return this.http
      .put<{ data: ConfiguracionTurnos }>(`/api/v1/parkings/${parkingId}/configuracion-turnos`, req)
      .pipe(map(r => r.data));
  }

  // ── Comunicados ──────────────────────────────────────────────────
  getComunicados(): Observable<ComunicadoAdmin[]> {
    return this.http
      .get<{ data: ComunicadoAdmin[] }>('/api/v1/comunicados')
      .pipe(map(r => r.data ?? []));
  }

  crearComunicado(req: { titulo: string; cuerpo: string; tipo: string; destinatarios: string }): Observable<void> {
    return this.http.post<void>('/api/v1/comunicados', req);
  }

  // ── Categorías de gasto ─────────────────────────────────────────
  getCategorias(): Observable<CategoriaGasto[]> {
    return this.http
      .get<{ data: CategoriaGasto[] }>('/api/v1/comunidad/gastos/categorias')
      .pipe(map(r => r.data ?? []));
  }

  createCategoria(req: { nombre: string; descripcion?: string }): Observable<CategoriaGasto> {
    return this.http
      .post<{ data: CategoriaGasto }>('/api/v1/comunidad/gastos/categorias', req)
      .pipe(map(r => r.data));
  }

  updateCategoria(id: string, req: { nombre?: string; descripcion?: string; activa?: boolean }): Observable<CategoriaGasto> {
    return this.http
      .patch<{ data: CategoriaGasto }>(`/api/v1/comunidad/gastos/categorias/${id}`, req)
      .pipe(map(r => r.data));
  }

  // ── Gastos ──────────────────────────────────────────────────────
  getGastos(params?: { desde?: string; hasta?: string; categoriaId?: string }): Observable<GastoComunidad[]> {
    let p = new HttpParams();
    if (params?.desde) p = p.set('desde', params.desde);
    if (params?.hasta) p = p.set('hasta', params.hasta);
    if (params?.categoriaId) p = p.set('categoriaId', params.categoriaId);
    return this.http
      .get<{ data: GastoComunidad[] }>('/api/v1/comunidad/gastos', { params: p })
      .pipe(map(r => r.data ?? []));
  }

  createGasto(req: {
    categoriaId: string; importe: number; fecha: string;
    descripcion: string; proveedor?: string; esRecurrente: boolean; documentoUrl?: string;
  }): Observable<GastoComunidad> {
    return this.http
      .post<{ data: GastoComunidad }>('/api/v1/comunidad/gastos', req)
      .pipe(map(r => r.data));
  }

  updateGasto(id: string, req: {
    categoriaId?: string; importe?: number; fecha?: string;
    descripcion?: string; proveedor?: string; esRecurrente?: boolean;
  }): Observable<GastoComunidad> {
    return this.http
      .patch<{ data: GastoComunidad }>(`/api/v1/comunidad/gastos/${id}`, req)
      .pipe(map(r => r.data));
  }

  deleteGasto(id: string): Observable<void> {
    return this.http.delete<void>(`/api/v1/comunidad/gastos/${id}`);
  }

  exportarGastos(params?: { desde?: string; hasta?: string; categoriaId?: string }): Observable<Blob> {
    let p = new HttpParams();
    if (params?.desde) p = p.set('desde', params.desde);
    if (params?.hasta) p = p.set('hasta', params.hasta);
    if (params?.categoriaId) p = p.set('categoriaId', params.categoriaId);
    return this.http.get('/api/v1/comunidad/gastos/export', { params: p, responseType: 'blob' });
  }
}
