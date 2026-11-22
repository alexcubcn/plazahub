import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

export interface FranjaGaritaDto {
  id: string;
  horaInicio: string;
  horaFin: string;
  numVisitas: number;
}

export interface DiaGaritaDto {
  id: string;
  fecha: string;
  franjas: FranjaGaritaDto[];
  habilitado: boolean;
}

export interface DisponibilidadGaritaDto {
  dias: DiaGaritaDto[];
  maxDiasAntelacion: number;
}

export interface VisitaGaritaDto {
  id: string;
  franjaGaritaId: string;
  fecha: string;
  horaInicio: string;
  horaFin: string;
  estado: string;
  nota: string | null;
  inquilinoId: string;
  inquilinoNombre: string | null;
  pagoAlquilerId: string | null;
  estadoPago: string | null;
  creadaEn: string;
}

export interface CrearDiaGaritaRequest {
  fecha: string;
  franjas: { horaInicio: string; horaFin: string }[];
}

export interface ActualizarFranjasRequest {
  franjas: { horaInicio: string; horaFin: string }[];
}

export interface CrearVisitaGaritaRequest {
  franjaGaritaId: string;
  nota?: string;
  pagoAlquilerId?: string;
}

@Injectable({ providedIn: 'root' })
export class GaritaService {
  private readonly http = inject(HttpClient);

  getDisponibilidad(): Observable<DisponibilidadGaritaDto> {
    return this.http
      .get<{ data: DisponibilidadGaritaDto }>('/api/v1/garita/disponibilidad')
      .pipe(map(r => r.data));
  }

  crearDia(req: CrearDiaGaritaRequest): Observable<DiaGaritaDto> {
    return this.http
      .post<{ data: DiaGaritaDto }>('/api/v1/garita/dias', req)
      .pipe(map(r => r.data));
  }

  actualizarFranjas(id: string, req: ActualizarFranjasRequest): Observable<DiaGaritaDto> {
    return this.http
      .put<{ data: DiaGaritaDto }>(`/api/v1/garita/dias/${id}`, req)
      .pipe(map(r => r.data));
  }

  eliminarDia(id: string): Observable<void> {
    return this.http.delete<void>(`/api/v1/garita/dias/${id}`);
  }

  getVisitas(fecha?: string): Observable<VisitaGaritaDto[]> {
    let params = new HttpParams();
    if (fecha) params = params.set('fecha', fecha);
    return this.http
      .get<{ data: VisitaGaritaDto[] }>('/api/v1/garita/visitas', { params })
      .pipe(map(r => r.data ?? []));
  }

  marcarVisita(req: CrearVisitaGaritaRequest): Observable<VisitaGaritaDto> {
    return this.http
      .post<{ data: VisitaGaritaDto }>('/api/v1/garita/visitas', req)
      .pipe(map(r => r.data));
  }

  cancelarVisita(id: string): Observable<void> {
    return this.http.delete<void>(`/api/v1/garita/visitas/${id}`);
  }

  getMisVisitas(): Observable<VisitaGaritaDto[]> {
    return this.http
      .get<{ data: VisitaGaritaDto[] }>('/api/v1/garita/visitas/mis-visitas')
      .pipe(map(r => r.data ?? []));
  }
}
