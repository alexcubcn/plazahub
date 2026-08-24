import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

export interface PagoAlquiler {
  id: string;
  tipo: 'ALQUILER';
  periodo: string;
  importe: number;
  estado: string;
  metodoPago: string;
  fechaVencimiento?: string;
  fechaPago?: string;
  contratoId: string;
  plazaNumero?: string;
}

export interface PagoComunidad {
  id: string;
  tipo: 'COMUNIDAD';
  concepto: string;
  importe: number;
  estado: string;
  fechaVencimiento?: string;
  fechaPago?: string;
}

export type PagoUnificado = PagoAlquiler | PagoComunidad;

@Injectable({ providedIn: 'root' })
export class PagosService {
  private readonly http = inject(HttpClient);

  getPagosAlquiler(): Observable<PagoAlquiler[]> {
    return this.http
      .get<{ data: PagoAlquiler[] }>('/api/v1/pagos')
      .pipe(map(r => (r.data ?? []).map(p => ({ ...p, tipo: 'ALQUILER' as const }))));
  }

  getPagosComunidad(): Observable<PagoComunidad[]> {
    return this.http
      .get<{ data: PagoComunidad[] }>('/api/v1/comunidad/pagos')
      .pipe(map(r => (r.data ?? []).map(p => ({ ...p, tipo: 'COMUNIDAD' as const }))));
  }

  descargarRecibo(pagoId: string, nombre: string): void {
    this.http
      .get(`/api/v1/pagos/${pagoId}/recibo`, { responseType: 'blob' })
      .subscribe(blob => {
        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = nombre;
        a.click();
        URL.revokeObjectURL(url);
      });
  }
}
