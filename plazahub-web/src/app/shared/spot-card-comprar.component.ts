import { Component, Input, Output, EventEmitter } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { Spot } from '../core/services/spot.service';
import { StatusBadgeComponent } from './status-badge.component';

const VEHICLE_ICONS: Record<string, string> = {
  MOTO: 'two_wheeler',
  PEQUEÑO: 'directions_car',
  MEDIANO: 'directions_car',
  GRANDE: 'directions_car',
  FURGONETA: 'airport_shuttle',
};

@Component({
  selector: 'app-spot-card-comprar',
  standalone: true,
  imports: [MatCardModule, MatIconModule, StatusBadgeComponent],
  template: `
    <mat-card class="spot-card" (click)="clicked.emit(spot.id)">
      <div class="foto-wrapper">
        <img [src]="fotoError || !spot.fotoUrl ? defaultFoto : spot.fotoUrl"
             alt="Plaza {{ spot.numero }}" class="foto"
             (error)="fotoError = true" />
      </div>
      <mat-card-content class="card-body">
        <div class="card-header-row">
          <h3 class="numero">Plaza {{ spot.numero }}</h3>
          <app-status-badge estado="EN_VENTA" />
        </div>
        @if (spot.planta != null) {
          <p class="planta text-sm">Planta {{ spot.planta }}</p>
        }
        <div class="vehiculos">
          @for (tipo of spot.tiposVehiculo; track tipo) {
            <mat-icon class="vehiculo-icon" [title]="tipo">{{ vehicleIcon(tipo) }}</mat-icon>
          }
        </div>
        @if (spot.largoCm && spot.anchoCm) {
          <p class="dimensiones text-sm">{{ spot.largoCm / 100 }}m × {{ spot.anchoCm / 100 }}m</p>
        }
        <p class="precio" [class.consultar]="spot.visibilidadPrecio === 'CONSULTAR'">
          {{ precioTexto }}
        </p>
      </mat-card-content>
    </mat-card>
  `,
  styles: [`
    .spot-card {
      cursor: pointer;
      transition: box-shadow var(--ph-transition), transform var(--ph-transition);
      border-radius: var(--ph-radius) !important;
      overflow: hidden;
    }
    .spot-card:hover {
      transform: translateY(-3px);
      box-shadow: var(--ph-shadow-hover) !important;
    }
    .spot-card:hover .foto { transform: scale(1.04); }
    .foto-wrapper { height: 160px; overflow: hidden; margin: -16px -16px 0; }
    .foto {
      width: 100%; height: 100%; object-fit: cover;
      transition: transform 300ms var(--ph-easing-out);
    }
    .foto-placeholder {
      width: 100%; height: 100%;
      display: flex; align-items: center; justify-content: center;
      background: var(--ph-gray-100);
      color: var(--ph-gray-300);
    }
    .foto-placeholder mat-icon { font-size: 48px; width: 48px; height: 48px; }
    .card-body { padding-top: var(--ph-space-4) !important; }
    .card-header-row { display: flex; align-items: center; justify-content: space-between; gap: var(--ph-space-2); margin-bottom: var(--ph-space-2); }
    .numero { margin: 0; font-size: 1rem; font-weight: 600; color: var(--ph-gray-900); }
    .planta { margin: 0 0 var(--ph-space-2); }
    .vehiculos { display: flex; gap: var(--ph-space-1); margin-bottom: var(--ph-space-2); }
    .vehiculo-icon { font-size: 20px; width: 20px; height: 20px; color: var(--ph-primary-400); }
    .dimensiones { margin: 0 0 var(--ph-space-2); }
    .precio { margin: 0; font-weight: 700; font-size: 1.05rem; color: var(--ph-accent); }
    .precio.consultar { color: var(--ph-gray-500); font-style: italic; font-weight: 400; }
  `]
})
export class SpotCardComprarComponent {
  @Input({ required: true }) spot!: Spot;
  @Output() clicked = new EventEmitter<string>();

  readonly defaultFoto = '/images/plaza-default.jpg';
  fotoError = false;

  vehicleIcon(tipo: string): string {
    return VEHICLE_ICONS[tipo] ?? 'directions_car';
  }

  get precioTexto(): string {
    if (this.spot.visibilidadPrecio === 'CONSULTAR') return 'Consultar precio';
    if (this.spot.precioVenta != null) {
      return new Intl.NumberFormat('es-ES', { style: 'currency', currency: 'EUR', maximumFractionDigits: 0 })
        .format(this.spot.precioVenta);
    }
    return 'Consultar precio';
  }
}
