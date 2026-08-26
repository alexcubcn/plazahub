import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { catchError, of } from 'rxjs';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { GestorService } from '../services/gestor.service';

@Component({
  selector: 'app-dashboard-gestor',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
  ],
  template: `
    <h1 class="page-title">Dashboard</h1>

    @if (cargando()) {
      <div class="spinner-wrap">
        <mat-spinner diameter="40" />
      </div>
    } @else {

      @if (!turno()) {
        <mat-card class="alerta-turno">
          <mat-card-content>
            <mat-icon class="alerta-icon">warning_amber</mat-icon>
            <div>
              <p class="alerta-titulo">No hay turno activo</p>
              <p class="alerta-sub">Para registrar cobros y operar la garita debes abrir un turno.</p>
            </div>
            <a mat-raised-button color="primary" routerLink="/gestor/turno">Abrir turno</a>
          </mat-card-content>
        </mat-card>
      } @else {
        <mat-card class="turno-activo-card">
          <mat-card-content>
            <mat-icon class="turno-icon">schedule</mat-icon>
            <div>
              <p class="turno-titulo">Turno activo</p>
              <p class="turno-sub">Iniciado a las {{ turno()!.fechaInicio | date:'HH:mm' }}</p>
            </div>
            <a mat-stroked-button routerLink="/gestor/turno">Ver turno</a>
          </mat-card-content>
        </mat-card>
      }

      <div class="kpis-grid">
        <mat-card class="kpi-card" routerLink="/gestor/cobros">
          <mat-card-content>
            <mat-icon class="kpi-icon">payments</mat-icon>
            <div class="kpi-info">
              <span class="kpi-value">{{ pagosPendientes() }}</span>
              <span class="kpi-label">Cobros pendientes</span>
            </div>
          </mat-card-content>
        </mat-card>

        <mat-card class="kpi-card" routerLink="/gestor/plazas">
          <mat-card-content>
            <mat-icon class="kpi-icon">local_parking</mat-icon>
            <div class="kpi-info">
              <span class="kpi-value">{{ plazasDelegadas() }}</span>
              <span class="kpi-label">Plazas delegadas</span>
            </div>
          </mat-card-content>
        </mat-card>

        <mat-card class="kpi-card" routerLink="/gestor/solicitudes">
          <mat-card-content>
            <mat-icon class="kpi-icon">assignment</mat-icon>
            <div class="kpi-info">
              <span class="kpi-value">{{ solicitudesPendientes() }}</span>
              <span class="kpi-label">Solicitudes pendientes</span>
            </div>
          </mat-card-content>
        </mat-card>
      </div>
    }
  `,
  styles: [`
    .page-title { font-size: 1.5rem; font-weight: 700; margin-bottom: var(--ph-space-6); }

    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-8); }

    .alerta-turno mat-card-content,
    .turno-activo-card mat-card-content {
      display: flex;
      align-items: center;
      gap: var(--ph-space-4);
      padding: var(--ph-space-4);
    }

    .alerta-turno {
      border-left: 4px solid var(--ph-warning, #f59e0b);
      margin-bottom: var(--ph-space-6);
    }

    .alerta-icon { font-size: 2rem; color: var(--ph-warning, #f59e0b); }
    .alerta-titulo { font-weight: 700; margin: 0; }
    .alerta-sub { margin: 0; color: var(--ph-gray-600); font-size: 0.875rem; }

    .turno-activo-card {
      border-left: 4px solid var(--ph-success, #22c55e);
      margin-bottom: var(--ph-space-6);
    }
    .turno-icon { font-size: 2rem; color: var(--ph-success, #22c55e); }
    .turno-titulo { font-weight: 700; margin: 0; }
    .turno-sub { margin: 0; color: var(--ph-gray-600); font-size: 0.875rem; }

    .kpis-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(200px, 1fr));
      gap: var(--ph-space-4);
    }

    .kpi-card {
      cursor: pointer;
      transition: box-shadow 0.2s;
      &:hover { box-shadow: 0 4px 16px rgba(0,0,0,.1); }
    }

    .kpi-card mat-card-content {
      display: flex;
      align-items: center;
      gap: var(--ph-space-3);
      padding: var(--ph-space-4);
    }

    .kpi-icon { font-size: 2rem; color: var(--ph-primary); }
    .kpi-info { display: flex; flex-direction: column; }
    .kpi-value { font-size: 1.75rem; font-weight: 700; color: var(--ph-text-primary); }
    .kpi-label { font-size: 0.8rem; color: var(--ph-gray-600); }
  `],
})
export class DashboardGestorComponent implements OnInit {
  private readonly gestorService = inject(GestorService);

  readonly cargando = signal(true);
  readonly turno = this.gestorService.turnoActivo;
  readonly pagosPendientes = signal(0);
  readonly plazasDelegadas = signal(0);
  readonly solicitudesPendientes = signal(0);

  ngOnInit(): void {
    forkJoin({
      pagos: this.gestorService.getPagosPendientes().pipe(catchError(() => of([]))),
      plazas: this.gestorService.getPlazasDelegadas().pipe(catchError(() => of([]))),
      solicitudes: this.gestorService.getSolicitudesPendientes().pipe(catchError(() => of([]))),
    }).subscribe(({ pagos, plazas, solicitudes }) => {
      this.pagosPendientes.set(pagos.filter(p => p.estado === 'PENDIENTE' || p.estado === 'NOTIFICADO_POR_INQUILINO').length);
      this.plazasDelegadas.set(plazas.length);
      this.solicitudesPendientes.set(solicitudes.length);
      this.cargando.set(false);
    });
  }
}
