import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

export interface PlazaPropia {
  id: string;
  numeroPlaza: string;
  planta?: number;
  estado: string;
  flexHabilitada: boolean;
  delegadaAGestor: boolean;
  largoCm?: number;
  anchoCm?: number;
  tiposVehiculo?: string[];
}

@Injectable({ providedIn: 'root' })
export class PropietarioApiService {
  private readonly http = inject(HttpClient);

  getMisPlazas(): Observable<PlazaPropia[]> {
    return this.http
      .get<{ data: PlazaPropia[] }>('/api/v1/spots/mias')
      .pipe(map(r => r.data ?? []));
  }

  setDelegacion(plazaId: string, delegada: boolean): Observable<void> {
    return this.http
      .patch<void>(`/api/v1/spots/${plazaId}/delegacion`, { delegadaAGestor: delegada });
  }
}
