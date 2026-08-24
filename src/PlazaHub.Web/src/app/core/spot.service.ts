import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { environment } from '../../environments/environment';

export interface Spot {
  id: string;
  numero: string;
  planta: number;
  tiposVehiculo: string[];
  largo?: number;
  ancho?: number;
  descripcion?: string;
  estado: string;
  fotoUrl?: string;
  fotos?: string[];
  propietarioId?: string;
  parkingId: string;
}

export interface AnuncioVenta {
  id: string;
  plazaId: string;
  precioVenta?: number;
  visibilidadPrecio: 'PUBLICO' | 'CONSULTAR';
  descripcionVenta?: string;
  estado: string;
}

@Injectable({ providedIn: 'root' })
export class SpotService {
  private readonly http = inject(HttpClient);
  private readonly base = environment.apiUrl;

  getSpots(estado: string, filters?: { tipoVehiculo?: string; planta?: number }): Observable<Spot[]> {
    let params: Record<string, string> = { estado };
    if (filters?.tipoVehiculo) params['tipoVehiculo'] = filters.tipoVehiculo;
    if (filters?.planta !== undefined) params['planta'] = String(filters.planta);
    return this.http
      .get<{ data: Spot[] }>(`${this.base}/spots`, { params })
      .pipe(map(r => r.data ?? []));
  }

  getSpot(id: string): Observable<Spot> {
    return this.http
      .get<{ data: Spot }>(`${this.base}/spots/${id}`)
      .pipe(map(r => r.data));
  }

  getAnuncioVenta(spotId: string): Observable<AnuncioVenta> {
    return this.http
      .get<{ data: AnuncioVenta }>(`${this.base}/spots/${spotId}/anuncio-venta`)
      .pipe(map(r => r.data));
  }

  enviarContactoInteres(anuncioId: string, body: {
    nombre: string;
    email: string;
    telefono: string;
    mensaje?: string;
  }): Observable<void> {
    return this.http
      .post<void>(`${this.base}/anuncios-venta/${anuncioId}/contactos`, body);
  }
}
