import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';

export interface ParkingItem {
  id: string;
  slug: string;
  dominioCustom: string | null;
  plan: string;
  estado: string;
  adminEmail: string | null;
  adminInvitacionPendiente: boolean;
  modulosActivos: string[];
  createdAt: string;
  updatedAt: string;
}

export interface CreateParkingBody {
  slug: string;
  adminEmail: string;
  plan: string;
  dominioCustom?: string;
}

interface ApiResponse<T> {
  data: T;
  success: boolean;
}

@Injectable({ providedIn: 'root' })
export class SuperAdminService {
  private readonly http = inject(HttpClient);
  private readonly base = '/api/v1';

  async getParkings(): Promise<ParkingItem[]> {
    const res = await firstValueFrom(
      this.http.get<ApiResponse<ParkingItem[]>>(`${this.base}/parkings`)
    );
    return res.data;
  }

  async createParking(body: CreateParkingBody): Promise<ParkingItem> {
    const res = await firstValueFrom(
      this.http.post<ApiResponse<ParkingItem>>(`${this.base}/parkings`, body)
    );
    return res.data;
  }

  async activarModulo(parkingId: string, modulo: string): Promise<void> {
    await firstValueFrom(
      this.http.post(`${this.base}/parkings/${parkingId}/modulos/${modulo}`, {})
    );
  }

  async desactivarModulo(parkingId: string, modulo: string): Promise<void> {
    await firstValueFrom(
      this.http.delete(`${this.base}/parkings/${parkingId}/modulos/${modulo}`)
    );
  }

  async updateEstado(parkingId: string, estado: 'ACTIVO' | 'INACTIVO'): Promise<void> {
    await firstValueFrom(
      this.http.patch(`${this.base}/parkings/${parkingId}/estado`, { estado })
    );
  }
}
