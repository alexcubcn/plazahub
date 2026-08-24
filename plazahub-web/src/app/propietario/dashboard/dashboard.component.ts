import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule, CurrencyPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { PropietarioApiService } from '../services/propietario-api.service';
import { ContratosService } from '../services/contratos.service';
import { PagosService } from '../services/pagos.service';
import { ComunidadService } from '../services/comunidad.service';

interface Resumen {
  totalPlazas: number;
  contratosActivos: number;
  pagosPendientes: number;
  importePendiente: number;
  comunicadosNoLeidos: number;
}

@Component({
  selector: 'app-dashboard-propietario',
  standalone: true,
  imports: [CommonModule, RouterLink, MatCardModule, MatButtonModule, MatIconModule, MatProgressSpinnerModule, CurrencyPipe],
  template: `
    <div class="dashboard">
      <h1 class="page-title">Dashboard</h1>

      @if (cargando()) {
        <div class="loading"><mat-spinner diameter="48" /></div>
      } @else {
        <div class="kpi-grid">
          <mat-card class="kpi-card" routerLink="../plazas">
            <mat-card-content>
              <mat-icon class="kpi-icon">local_parking</mat-icon>
              <div class="kpi-value">{{ resumen().totalPlazas }}</div>
              <div class="kpi-label">Mis plazas</div>
            </mat-card-content>
          </mat-card>

          <mat-card class="kpi-card" routerLink="../contratos">
            <mat-card-content>
              <mat-icon class="kpi-icon">description</mat-icon>
              <div class="kpi-value">{{ resumen().contratosActivos }}</div>
              <div class="kpi-label">Contratos activos</div>
            </mat-card-content>
          </mat-card>

          <mat-card class="kpi-card kpi-card--alert" routerLink="../pagos">
            <mat-card-content>
              <mat-icon class="kpi-icon">payments</mat-icon>
              <div class="kpi-value">{{ resumen().pagosPendientes }}</div>
              <div class="kpi-label">Pagos pendientes</div>
              @if (resumen().importePendiente > 0) {
                <div class="kpi-sub">{{ resumen().importePendiente | currency:'EUR':'symbol':'1.2-2':'es' }}</div>
              }
            </mat-card-content>
          </mat-card>

          <mat-card class="kpi-card kpi-card--info" routerLink="../comunicados">
            <mat-card-content>
              <mat-icon class="kpi-icon">campaign</mat-icon>
              <div class="kpi-value">{{ resumen().comunicadosNoLeidos }}</div>
              <div class="kpi-label">Comunicados no leídos</div>
            </mat-card-content>
          </mat-card>
        </div>

        @if (resumen().totalPlazas === 0) {
          <div class="empty-hint">
            <mat-icon>info</mat-icon>
            <span>Aún no tienes plazas asignadas. Contacta con el administrador del parking.</span>
          </div>
        }
      }
    </div>
  `,
  styles: [`
    .page-title { margin: 0 0 var(--ph-space-6); font-size: 1.5rem; font-weight: 700; }
    .loading { display: flex; justify-content: center; padding: var(--ph-space-10); }

    .kpi-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(200px, 1fr));
      gap: var(--ph-space-4);
      margin-bottom: var(--ph-space-6);
    }

    .kpi-card {
      cursor: pointer;
      transition: box-shadow 0.2s;
      &:hover { box-shadow: 0 4px 16px rgba(0,0,0,0.12); }
    }

    .kpi-card mat-card-content {
      display: flex;
      flex-direction: column;
      align-items: center;
      gap: var(--ph-space-2);
      padding: var(--ph-space-4) !important;
      text-align: center;
    }

    .kpi-icon { font-size: 2rem; width: 2rem; height: 2rem; color: var(--ph-primary); }
    .kpi-card--alert .kpi-icon { color: var(--ph-warning, #f59e0b); }
    .kpi-card--info .kpi-icon { color: var(--ph-accent); }

    .kpi-value { font-size: 2rem; font-weight: 700; color: var(--ph-text-primary); }
    .kpi-label { font-size: 0.85rem; color: var(--ph-gray-600); }
    .kpi-sub { font-size: 0.8rem; color: var(--ph-gray-500); }

    .empty-hint {
      display: flex;
      align-items: center;
      gap: var(--ph-space-2);
      padding: var(--ph-space-4);
      background: var(--ph-gray-50);
      border-radius: var(--ph-radius-md);
      color: var(--ph-gray-600);
      font-size: 0.9rem;
    }
  `],
})
export class DashboardPropietarioComponent implements OnInit {
  private readonly plazasService = inject(PropietarioApiService);
  private readonly contratosService = inject(ContratosService);
  private readonly pagosService = inject(PagosService);
  private readonly comunidadService = inject(ComunidadService);

  readonly cargando = signal(true);
  readonly resumen = signal<Resumen>({
    totalPlazas: 0,
    contratosActivos: 0,
    pagosPendientes: 0,
    importePendiente: 0,
    comunicadosNoLeidos: 0,
  });

  ngOnInit() {
    forkJoin({
      plazas: this.plazasService.getMisPlazas(),
      contratos: this.contratosService.getMisContratos(),
      pagos: this.pagosService.getPagosAlquiler(),
      comunicados: this.comunidadService.getComunicados(),
    }).subscribe({
      next: ({ plazas, contratos, pagos, comunicados }) => {
        const pendientes = pagos.filter(p => p.estado === 'PENDIENTE');
        this.resumen.set({
          totalPlazas: plazas.length,
          contratosActivos: contratos.filter(c => c.estado === 'ACTIVO').length,
          pagosPendientes: pendientes.length,
          importePendiente: pendientes.reduce((s, p) => s + (p.importe ?? 0), 0),
          comunicadosNoLeidos: comunicados.filter(c => !c.leido).length,
        });
        this.cargando.set(false);
      },
      error: () => this.cargando.set(false),
    });
  }
}
