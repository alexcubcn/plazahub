import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { TitleCasePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';

const TIPOS_VEHICULO = ['COCHE', 'MOTO', 'FURGONETA', 'CAMIONETA'];
const PLANTAS = [-3, -2, -1, 0, 1, 2, 3, 4];

@Component({
  selector: 'app-filtros-listado',
  standalone: true,
  imports: [TitleCasePipe, FormsModule, MatFormFieldModule, MatSelectModule, MatButtonModule],
  template: `
    <div class="filtros">
      <mat-form-field appearance="outline" class="filtro">
        <mat-label>Tipo de vehículo</mat-label>
        <mat-select [(ngModel)]="tipoVehiculo" (ngModelChange)="aplicar()">
          <mat-option value="">Todos</mat-option>
          @for (tipo of tiposVehiculo; track tipo) {
            <mat-option [value]="tipo">{{ tipo | titlecase }}</mat-option>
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

  readonly tiposVehiculo = TIPOS_VEHICULO;
  readonly plantas = PLANTAS;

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
