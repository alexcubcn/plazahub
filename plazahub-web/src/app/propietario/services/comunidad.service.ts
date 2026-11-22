import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

export interface Comunicado {
  id: string;
  titulo: string;
  tipo: string;
  destinatarios: string;
  publicadoEn: string;
  leido: boolean;
}

export interface ComunicadoDetalle extends Comunicado {
  cuerpo: string;
  autorId: string;
}

export interface Reunion {
  id: string;
  titulo: string;
  descripcion?: string;
  fechaHora: string;
  lugar: string;
  modalidad: string;
  estado: string;
  acta?: string;
  miAsistencia: string;
}

export interface Documento {
  id: string;
  nombre: string;
  tipoMime: string;
  categoria: string;
  tamanioBytes: number;
  subidoEn: string;
  descripcion?: string;
}

// Interfaz que coincide con DocumentoResumenResponse del backend
export interface DocumentoResumen {
  id: string;
  nombre: string;
  tipo: string;
  descripcion: string | null;
  visibleParaInquilinos: boolean;
  versionVigenteId: string | null;
}

export interface ContactoDirectorio {
  id: string;
  nombreCompleto: string;
  plazaNumero: string;
  telefono?: string;
  email?: string;
}

@Injectable({ providedIn: 'root' })
export class ComunidadService {
  private readonly http = inject(HttpClient);

  getComunicados(): Observable<Comunicado[]> {
    return this.http
      .get<{ data: Comunicado[] }>('/api/v1/comunicados')
      .pipe(map(r => r.data ?? []));
  }

  getComunicado(id: string): Observable<ComunicadoDetalle> {
    return this.http
      .get<{ data: ComunicadoDetalle }>(`/api/v1/comunicados/${id}`)
      .pipe(map(r => r.data));
  }

  marcarLeido(id: string): Observable<void> {
    return this.http.post<void>(`/api/v1/comunicados/${id}/leer`, {});
  }

  getReuniones(): Observable<Reunion[]> {
    return this.http
      .get<{ data: Reunion[] }>('/api/v1/reuniones')
      .pipe(map(r => r.data ?? []));
  }

  confirmarAsistencia(reunionId: string, estado: string): Observable<void> {
    return this.http
      .put<void>(`/api/v1/reuniones/${reunionId}/asistencia`, { estado });
  }

  getDocumentos(): Observable<DocumentoResumen[]> {
    return this.http
      .get<{ data: DocumentoResumen[] }>('/api/v1/documentos')
      .pipe(map(r => r.data ?? []));
  }

  getDocumentosPublicos(): Observable<DocumentoResumen[]> {
    return this.http
      .get<{ data: DocumentoResumen[] }>('/api/v1/documentos/publicos')
      .pipe(map(r => r.data ?? []));
  }

  actualizarVisibilidadDocumento(id: string, visibleParaInquilinos: boolean): Observable<DocumentoResumen> {
    return this.http
      .patch<{ data: DocumentoResumen }>(`/api/v1/documentos/${id}/visibilidad`, { visibleParaInquilinos })
      .pipe(map(r => r.data));
  }

  eliminarDocumento(id: string): Observable<void> {
    return this.http.delete<void>(`/api/v1/documentos/${id}`);
  }

  descargarDocumento(id: string, fallbackNombre: string): Observable<void> {
    return this.http
      .get(`/api/v1/documentos/${id}/descargar`, { responseType: 'blob', observe: 'response' })
      .pipe(map(response => {
        const blob = response.body!;
        const cd = response.headers.get('Content-Disposition') ?? '';
        const match = cd.match(/filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/);
        const filename = match?.[1]?.replace(/['"]/g, '') || fallbackNombre;
        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = filename;
        a.click();
        URL.revokeObjectURL(url);
      }));
  }

  getDirectorio(): Observable<ContactoDirectorio[]> {
    return this.http
      .get<{ data: ContactoDirectorio[] }>('/api/v1/directorio')
      .pipe(map(r => r.data ?? []));
  }
}
