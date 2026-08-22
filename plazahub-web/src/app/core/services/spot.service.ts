import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

export interface Spot {
  id: string;
  numero: string;
  estado: string;
  planta?: number;
  largoCm?: number;
  anchoCm?: number;
  altoCm?: number;
  tiposVehiculo: string[];
  tipoAcceso?: string;
  descripcion?: string;
  fotoUrl?: string;
  fotos: string[];
  precioVenta?: number;
  visibilidadPrecio?: 'PUBLICO' | 'CONSULTAR';
  anuncioId?: string;
}

@Injectable({ providedIn: 'root' })
export class SpotService {
  private readonly http = inject(HttpClient);

  getSpots(estado: string, filters?: { tipoVehiculo?: string; planta?: number }): Observable<Spot[]> {
    const params: Record<string, string> = { estado };
    if (filters?.tipoVehiculo) params['tipoVehiculo'] = filters.tipoVehiculo;
    if (filters?.planta !== undefined) params['planta'] = String(filters.planta);
    return this.http
      .get<{ data: Spot[] }>('/api/v1/spots/catalogo', { params })
      .pipe(map(r => r.data ?? []));
  }

  getSpot(id: string): Observable<Spot> {
    return this.http
      .get<{ data: Spot }>(`/api/v1/spots/${id}`)
      .pipe(map(r => r.data));
  }

  enviarContactoInteres(anuncioId: string, body: {
    nombre: string;
    email: string;
    telefono: string;
    mensaje?: string;
  }): Observable<void> {
    return this.http.post<void>(`/api/v1/anuncios-venta/${anuncioId}/contactos`, body);
  }
}
