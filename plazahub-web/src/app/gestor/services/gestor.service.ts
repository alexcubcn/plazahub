import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, catchError, of, tap } from 'rxjs';
import { map } from 'rxjs/operators';

export interface TurnoGestor {
  id: string;
  parkingId: string;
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
  sinDisponibilidadProximos7Dias?: boolean;
}

export interface CerrarTurnoPayload {
  efectivoCobrado: number;
  efectivoEntregadoPropietarios: number;
  notasCierre?: string;
}

export interface PlazaDelegada {
  id: string;
  numeroPlaza: string;
  estado: string;
  flexHabilitada: boolean;
  delegadaAGestor: boolean;
  propietarioId: string;
  nombrePropietario: string;
  createdAt: string;
}

export interface SolicitudGestor {
  id: string;
  plazaId: string;
  numeroPlaza: string;
  nombre: string;
  email: string;
  telefono: string;
  mensaje?: string;
  estado: string;
  invitacionId?: string;
  createdAt: string;
}

export interface PagoGarita {
  id: string;
  numeroPlaza: string;
  nombreInquilino: string;
  periodo: string;
  monto: number;
  metodo: string;
  estado: string;
  fechaPago?: string;
  createdAt: string;
}

@Injectable({ providedIn: 'root' })
export class GestorService {
  private readonly http = inject(HttpClient);

  readonly turnoActivo = signal<TurnoGestor | null>(null);

  cargarTurnoActivo(): void {
    this.http
      .get<{ data: TurnoGestor }>('/api/v1/turnos/activo')
      .pipe(catchError(() => of(null)))
      .subscribe(r => this.turnoActivo.set(r?.data ?? null));
  }

  abrirTurno(): Observable<TurnoGestor> {
    return this.http
      .post<{ data: TurnoGestor }>('/api/v1/turnos', {})
      .pipe(
        map(r => r.data),
        tap(t => this.turnoActivo.set(t))
      );
  }

  cerrarTurno(id: string, payload: CerrarTurnoPayload): Observable<TurnoGestor> {
    return this.http
      .patch<{ data: TurnoGestor }>(`/api/v1/turnos/${id}/cierre`, payload)
      .pipe(
        map(r => r.data),
        tap(() => this.turnoActivo.set(null))
      );
  }

  getHistorialTurnos(): Observable<TurnoGestor[]> {
    return this.http
      .get<{ data: TurnoGestor[] }>('/api/v1/turnos?estado=CERRADO')
      .pipe(map(r => r.data ?? []));
  }

  getPlazasDelegadas(): Observable<PlazaDelegada[]> {
    return this.http
      .get<{ data: PlazaDelegada[] }>('/api/v1/spots')
      .pipe(map(r => (r.data ?? []).filter(p => p.delegadaAGestor)));
  }

  getPagosPendientes(): Observable<PagoGarita[]> {
    return this.http
      .get<{ data: PagoGarita[] }>('/api/v1/pagos')
      .pipe(map(r => (r.data ?? []).filter(p => p.estado !== 'ENTREGADO_PROPIETARIO')));
  }

  actualizarEstadoPago(id: string, estado: string): Observable<void> {
    return this.http.patch<void>(`/api/v1/pagos/${id}/estado`, { estado });
  }

  descargarRecibo(pagoId: string, periodo: string): void {
    this.http
      .get(`/api/v1/pagos/${pagoId}/recibo`, { responseType: 'blob' })
      .subscribe(blob => {
        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = `recibo-${periodo}.pdf`;
        a.click();
        URL.revokeObjectURL(url);
      });
  }

  getSolicitudesPendientes(): Observable<SolicitudGestor[]> {
    return this.http
      .get<{ data: SolicitudGestor[] }>('/api/v1/solicitudes-alquiler?estado=PENDIENTE')
      .pipe(map(r => r.data ?? []));
  }

  aprobarSolicitud(id: string): Observable<void> {
    return this.http.patch<void>(`/api/v1/solicitudes-alquiler/${id}/estado`, { estado: 'APROBADA' });
  }

  rechazarSolicitud(id: string): Observable<void> {
    return this.http.patch<void>(`/api/v1/solicitudes-alquiler/${id}/estado`, { estado: 'RECHAZADA' });
  }
}
