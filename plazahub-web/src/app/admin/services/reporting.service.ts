import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';

export interface ResumenFinanciero {
  ingresosAlquilerMesActual: number;
  cuotasRecaudadasMesActual: number;
  totalMorosos: number;
  importeMorosos: number;
  contratosActivos: number;
  ibanComunidad: string | null;
  pagosComunidadPendientes: number;
  pagosComunidadPagados: number;
  pagosComunidadMorosos: number;
  totalGastosMesActual: number;
  saldoFondoMesActual: number;
}

export interface GastosPorCategoria {
  categoriaId: string;
  nombre: string;
  total: number;
  porcentaje: number;
}

export interface ResumenGastos {
  totalGastos: number;
  porCategoria: GastosPorCategoria[];
}

export interface OcupacionPlazas {
  total: number;
  disponibles: number;
  alquiladas: number;
  enVenta: number;
  usoPropio: number;
  mantenimiento: number;
  porcentajeOcupacion: number;
}

export interface SeriePoint {
  periodo: string;
  importe: number;
  cantidad: number;
}

export interface SerieTemporalResponse {
  tipo: string;
  puntos: SeriePoint[];
}

export interface TurnoResumen {
  id: string;
  gestorNombre: string;
  fechaInicio: string;
  fechaFin: string;
  efectivoCobrado: number;
  efectivoEntregadoPropietarios: number;
  efectivoEnCajaCierre: number;
}

@Injectable({ providedIn: 'root' })
export class ReportingService {
  private readonly http = inject(HttpClient);

  async getResumenFinanciero(): Promise<ResumenFinanciero> {
    const res = await firstValueFrom(
      this.http.get<{ data: ResumenFinanciero }>('/api/v1/reporting/financiero')
    );
    return res.data;
  }

  async getOcupacion(): Promise<OcupacionPlazas> {
    const res = await firstValueFrom(
      this.http.get<{ data: OcupacionPlazas }>('/api/v1/reporting/ocupacion')
    );
    return res.data;
  }

  async getSeries(tipo: string, meses: number = 6): Promise<SerieTemporalResponse> {
    const res = await firstValueFrom(
      this.http.get<{ data: SerieTemporalResponse }>(
        `/api/v1/reporting/series?tipo=${tipo}&meses=${meses}`
      )
    );
    return res.data;
  }

  async getUltimosTurnos(): Promise<TurnoResumen[]> {
    const res = await firstValueFrom(
      this.http.get<{ data: TurnoResumen[] }>('/api/v1/reporting/turnos/resumen')
    );
    return res.data;
  }

  async getResumenGastos(): Promise<ResumenGastos> {
    const res = await firstValueFrom(
      this.http.get<{ data: ResumenGastos }>('/api/v1/comunidad/gastos/resumen')
    );
    return res.data;
  }

  downloadExcel(endpoint: string, filename: string): void {
    this.http.get(`/api/v1/reporting/${endpoint}`, { responseType: 'blob' }).subscribe(blob => {
      const url = URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = filename;
      a.click();
      URL.revokeObjectURL(url);
    });
  }
}
