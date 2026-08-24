import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

export interface ContratoResumen {
  id: string;
  plazaNumero: string;
  inquilinoNombre: string;
  inquilinoEmail: string;
  fechaInicio: string;
  fechaFin?: string;
  importeMensual: number;
  estado: string;
  metodoPago: string;
}

export interface ContratoDetalle extends ContratoResumen {
  plazaId: string;
  notas?: string;
}

@Injectable({ providedIn: 'root' })
export class ContratosService {
  private readonly http = inject(HttpClient);

  getMisContratos(): Observable<ContratoResumen[]> {
    return this.http
      .get<{ data: ContratoResumen[] }>('/api/v1/contratos')
      .pipe(map(r => r.data ?? []));
  }

  getContrato(id: string): Observable<ContratoDetalle> {
    return this.http
      .get<{ data: ContratoDetalle }>(`/api/v1/contratos/${id}`)
      .pipe(map(r => r.data));
  }
}
