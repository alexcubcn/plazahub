import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

export interface IncidenciaListItem {
  id: string;
  titulo: string;
  categoria: string;
  urgencia: string;
  estado: string;
  creadaEn: string;
  totalAdjuntos: number;
  reportadaPor?: string;
  motivoResolucion?: string;
  fechaResolucion?: string;
  cerradoPorNombre?: string;
  zona?: string;
}

export interface IncidenciaDetalle extends IncidenciaListItem {
  descripcion: string;
  autorId: string;
  asignadaAId?: string;
}

export interface CrearIncidenciaRequest {
  titulo: string;
  descripcion: string;
  categoria: string;
  urgencia: string;
  zona?: string;
}

export interface SugerenciaListItem {
  id: string;
  tipo: string;
  estado: string;
  autorId?: string;
  anonima: boolean;
  creadaEn: string;
}

export interface CrearSugerenciaRequest {
  tipo: string;
  contenido: string;
  anonima: boolean;
}

@Injectable({ providedIn: 'root' })
export class IncidenciasPortalService {
  private readonly http = inject(HttpClient);

  getMisIncidencias(filtros?: { estado?: string }): Observable<IncidenciaListItem[]> {
    let params = new HttpParams();
    if (filtros?.estado) params = params.set('estado', filtros.estado);
    return this.http
      .get<{ data: IncidenciaListItem[] }>('/api/v1/incidencias', { params })
      .pipe(map(r => r.data ?? []));
  }

  getIncidencia(id: string): Observable<IncidenciaDetalle> {
    return this.http
      .get<{ data: IncidenciaDetalle }>(`/api/v1/incidencias/${id}`)
      .pipe(map(r => r.data));
  }

  crearIncidencia(req: CrearIncidenciaRequest): Observable<IncidenciaListItem> {
    return this.http
      .post<{ data: IncidenciaListItem }>('/api/v1/incidencias', req)
      .pipe(map(r => r.data));
  }

  actualizarEstado(id: string, estado: string, motivoResolucion?: string): Observable<IncidenciaListItem> {
    const body: Record<string, string> = { estado };
    if (motivoResolucion) body['motivoResolucion'] = motivoResolucion;
    return this.http
      .patch<{ data: IncidenciaListItem }>(`/api/v1/incidencias/${id}`, body)
      .pipe(map(r => r.data));
  }

  getMisSugerencias(): Observable<SugerenciaListItem[]> {
    return this.http
      .get<{ data: SugerenciaListItem[] }>('/api/v1/sugerencias')
      .pipe(map(r => r.data ?? []));
  }

  crearSugerencia(req: CrearSugerenciaRequest): Observable<SugerenciaListItem> {
    return this.http
      .post<{ data: SugerenciaListItem }>('/api/v1/sugerencias', req)
      .pipe(map(r => r.data));
  }
}
