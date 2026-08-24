import { Injectable, inject } from '@angular/core';
import { ParkingService } from './parking.service';

@Injectable({ providedIn: 'root' })
export class FeatureService {
  private readonly parking = inject(ParkingService);

  isActive(modulo: string): boolean {
    return this.parking.info?.modulosActivos.includes(modulo.toUpperCase()) ?? false;
  }
}
