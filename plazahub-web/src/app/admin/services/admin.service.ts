import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

export interface ParkingActual {
  id: string;
  slug: string;
  modulosActivos: string[];
  plantas: number[];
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

@Injectable({ providedIn: 'root' })
export class AdminService {
  private readonly http = inject(HttpClient);

  getParkingActual(): Observable<ParkingActual> {
    return this.http
      .get<{ data: ParkingActual }>('/api/v1/parkings/current')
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
}
