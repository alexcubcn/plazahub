import { Component, Input, Output, EventEmitter } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { Spot, AnuncioVenta } from '../core/spot.service';

const VEHICLE_ICONS: Record<string, string> = {
  COCHE: 'directions_car',
  MOTO: 'two_wheeler',
  FURGONETA: 'airport_shuttle',
  CAMIONETA: 'local_shipping'
};

@Component({
  selector: 'app-spot-card-comprar',
  standalone: true,
  imports: [MatCardModule, MatChipsModule],
  template: `
    <mat-card class="spot-card" (click)="clicked.emit(spot.id)">
      <div class="foto-wrapper">
        @if (spot.fotoUrl) {
          <img [src]="spot.fotoUrl" alt="Plaza {{ spot.numero }}" class="foto" />
        } @else {
          <div class="foto-placeholder">
            <span class="material-icons">local_parking</span>
          </div>
        }
      </div>
      <mat-card-content>
        <h3 class="numero">Plaza {{ spot.numero }}</h3>
        <p class="planta">Planta {{ spot.planta }}</p>
        <div class="vehiculos">
          @for (tipo of spot.tiposVehiculo; track tipo) {
            <span class="material-icons vehiculo-icon" [title]="tipo">{{ vehicleIcon(tipo) }}</span>
          }
        </div>
        @if (spot.largo && spot.ancho) {
          <p class="dimensiones">{{ spot.largo }}m × {{ spot.ancho }}m</p>
        }
        <p class="precio" [class.consultar]="anuncio?.visibilidadPrecio === 'CONSULTAR'">
          {{ precioTexto }}
        </p>
      </mat-card-content>
    </mat-card>
  `,
  styles: [`
    .spot-card { cursor: pointer; transition: box-shadow 0.2s; }
    .spot-card:hover { box-shadow: 0 4px 12px rgba(0,0,0,0.15); }
    .foto-wrapper { height: 160px; overflow: hidden; border-radius: 4px 4px 0 0; }
    .foto { width: 100%; height: 100%; object-fit: cover; }
    .foto-placeholder {
      width: 100%; height: 100%;
      display: flex; align-items: center; justify-content: center;
      background: #f5f5f5; color: #bdbdbd;
    }
    .foto-placeholder .material-icons { font-size: 48px; }
    .numero { margin: 0 0 4px; font-size: 1.1rem; font-weight: 500; }
    .planta { margin: 0 0 8px; color: #757575; font-size: 0.9rem; }
    .vehiculos { display: flex; gap: 4px; margin-bottom: 8px; }
    .vehiculo-icon { font-size: 20px; color: #1976d2; }
    .dimensiones { margin: 0 0 8px; font-size: 0.85rem; color: #757575; }
    .precio { margin: 0; font-weight: 600; font-size: 1.05rem; color: #2e7d32; }
    .precio.consultar { color: #757575; font-style: italic; font-weight: 400; }
  `]
})
export class SpotCardComprarComponent {
  @Input({ required: true }) spot!: Spot;
  @Input() anuncio?: AnuncioVenta;
  @Output() clicked = new EventEmitter<string>();

  vehicleIcon(tipo: string): string {
    return VEHICLE_ICONS[tipo] ?? 'directions_car';
  }

  get precioTexto(): string {
    if (!this.anuncio) return '';
    if (this.anuncio.visibilidadPrecio === 'CONSULTAR') return 'Consultar precio';
    if (this.anuncio.precioVenta != null) {
      return new Intl.NumberFormat('es-ES', { style: 'currency', currency: 'EUR', maximumFractionDigits: 0 })
        .format(this.anuncio.precioVenta);
    }
    return 'Consultar precio';
  }
}
