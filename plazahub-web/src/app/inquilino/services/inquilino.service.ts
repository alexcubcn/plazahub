import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

export interface MiContrato {
  id: string;
  plazaNumero: string;
  planta?: number;
  propietarioNombre: string;
  fechaInicio: string;
  fechaFin?: string;
  importeMensual: number;
  metodoPago: string;
  estado: string;
}

@Injectable({ providedIn: 'root' })
export class InquilinoService {
  private readonly http = inject(HttpClient);

  getMiContrato(): Observable<MiContrato> {
    return this.http
      .get<{ data: MiContrato }>('/api/v1/inquilino/mi-contrato')
      .pipe(map(r => r.data));
  }

  notificarPagoBizum(pagoId: string): Observable<void> {
    return this.http
      .patch<void>(`/api/v1/pagos/${pagoId}/estado`, { estado: 'NOTIFICADO_POR_INQUILINO' });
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
