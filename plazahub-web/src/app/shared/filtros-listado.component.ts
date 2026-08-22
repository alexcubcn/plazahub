import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { ParkingService } from '../core/services/parking.service';

const TIPOS_VEHICULO: { value: string; label: string }[] = [
  { value: 'MOTO', label: 'Moto' },
  { value: 'PEQUEÑO', label: 'Pequeño' },
  { value: 'MEDIANO', label: 'Mediano' },
  { value: 'GRANDE', label: 'Grande' },
  { value: 'FURGONETA', label: 'Furgoneta' },
];

@Component({
  selector: 'app-filtros-listado',
  standalone: true,
  imports: [FormsModule, MatFormFieldModule, MatSelectModule, MatButtonModule],
  template: `
    <div class="filtros">
      <mat-form-field appearance="outline" class="filtro">
        <mat-label>Tipo de vehículo</mat-label>
        <mat-select [(ngModel)]="tipoVehiculo" (ngModelChange)="aplicar()">
          <mat-option value="">Todos</mat-option>
          @for (tipo of tiposVehiculo; track tipo.value) {
            <mat-option [value]="tipo.value">{{ tipo.label }}</mat-option>
          }
        </mat-select>
      </mat-form-field>

      <mat-form-field appearance="outline" class="filtro">
        <mat-label>Planta</mat-label>
        <mat-select [(ngModel)]="planta" (ngModelChange)="aplicar()">
          <mat-option value="">Todas</mat-option>
          @for (p of plantas; track p) {
            <mat-option [value]="p">Planta {{ p }}</mat-option>
          }
        </mat-select>
      </mat-form-field>

      @if (tipoVehiculo || planta !== '') {
        <button mat-button color="warn" (click)="limpiar()">Limpiar filtros</button>
      }
    </div>
  `,
  styles: [`
    .filtros { display: flex; flex-wrap: wrap; gap: 16px; align-items: center; margin-bottom: 24px; }
    .filtro { min-width: 180px; }
  `]
})
export class FiltrosListadoComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly parking = inject(ParkingService);

  readonly tiposVehiculo = TIPOS_VEHICULO;
  get plantas(): number[] { return this.parking.info?.plantas ?? []; }

  tipoVehiculo = '';
  planta: number | '' = '';

  ngOnInit(): void {
    const params = this.route.snapshot.queryParams;
    this.tipoVehiculo = params['tipoVehiculo'] ?? '';
    this.planta = params['planta'] !== undefined ? Number(params['planta']) : '';
  }

  aplicar(): void {
    const queryParams: Record<string, string | number | null> = {};
    if (this.tipoVehiculo) queryParams['tipoVehiculo'] = this.tipoVehiculo;
    if (this.planta !== '') queryParams['planta'] = this.planta;
    this.router.navigate([], { queryParams, replaceUrl: true });
  }

  limpiar(): void {
    this.tipoVehiculo = '';
    this.planta = '';
    this.router.navigate([], { queryParams: {}, replaceUrl: true });
  }
}
