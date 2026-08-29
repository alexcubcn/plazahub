import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';

export interface ParkingInfo {
  id: string;
  slug: string;
  modulosActivos: string[];
  plantas: number[];
  alturaMaximaMetros: number | null;
  anchoMaximoMetros: number | null;
}

@Injectable({ providedIn: 'root' })
export class ParkingService {
  private readonly http = inject(HttpClient);
  private _info: ParkingInfo | null = null;

  get info(): ParkingInfo | null {
    return this._info;
  }

  async load(): Promise<void> {
    try {
      const res = await firstValueFrom(
        this.http.get<{ data: ParkingInfo }>('/api/v1/parkings/current')
      );
      this._info = res.data;
    } catch {
      // App sigue funcionando sin info del parking; el header mostrará slug vacío
    }
  }
}
