import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { environment } from '../../environments/environment';

export interface ParkingInfo {
  id: string;
  slug: string;
  modulosActivos: string[];
}

@Injectable({ providedIn: 'root' })
export class ParkingService {
  private readonly http = inject(HttpClient);
  private _info: ParkingInfo | null = null;

  get info(): ParkingInfo | null {
    return this._info;
  }

  async load(): Promise<void> {
    const res = await firstValueFrom(
      this.http.get<{ data: ParkingInfo }>(`${environment.apiUrl}/parkings/current`)
    );
    this._info = res.data;
  }
}
