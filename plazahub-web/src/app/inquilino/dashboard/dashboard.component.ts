import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule, CurrencyPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { forkJoin, catchError, of } from 'rxjs';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { InquilinoService, MiContrato } from '../services/inquilino.service';
import { PagosService, PagoAlquiler } from '../../propietario/services/pagos.service';
import { ComunidadService, Comunicado } from '../../propietario/services/comunidad.service';

@Component({
  selector: 'app-dashboard-inquilino',
  standalone: true,
  imports: [CommonModule, RouterLink, CurrencyPipe, MatCardModule, MatButtonModule, MatIconModule, MatProgressSpinnerModule],
  template: `
    <div class="dashboard">
      <h1 class="page-title">Dashboard</h1>

      @if (cargando()) {
        <div class="loading"><mat-spinner diameter="48" /></div>
      } @else {
        <div class="kpi-grid">
          @if (contrato()) {
            <mat-card class="kpi-card" routerLink="../contrato">
              <mat-card-content>
                <mat-icon class="kpi-icon">description</mat-icon>
                <div class="kpi-value">{{ contrato()!.plazaNumero }}</div>
                <div class="kpi-label">Plaza alquilada</div>
                <div class="kpi-sub">{{ contrato()!.importeMensual | currency:'EUR':'symbol':'1.2-2':'es' }}/mes</div>
              </mat-card-content>
            </mat-card>
          } @else {
            <mat-card class="kpi-card">
              <mat-card-content>
                <mat-icon class="kpi-icon">description</mat-icon>
                <div class="kpi-value">—</div>
                <div class="kpi-label">Sin contrato activo</div>
              </mat-card-content>
            </mat-card>
          }

          <mat-card class="kpi-card kpi-card--alert" routerLink="../pagos">
            <mat-card-content>
              <mat-icon class="kpi-icon">payments</mat-icon>
              <div class="kpi-value">{{ pagosPendientes() }}</div>
              <div class="kpi-label">Pagos pendientes</div>
            </mat-card-content>
          </mat-card>

          <mat-card class="kpi-card kpi-card--info" routerLink="../comunicados">
            <mat-card-content>
              <mat-icon class="kpi-icon">campaign</mat-icon>
              <div class="kpi-value">{{ comunicadosNoLeidos() }}</div>
              <div class="kpi-label">Comunicados no leídos</div>
            </mat-card-content>
          </mat-card>
        </div>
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
  `],
})
export class DashboardInquilinoComponent implements OnInit {
  private readonly inquilinoService = inject(InquilinoService);
  private readonly pagosService = inject(PagosService);
  private readonly comunidadService = inject(ComunidadService);

  readonly cargando = signal(true);
  readonly contrato = signal<MiContrato | null>(null);
  readonly pagosPendientes = signal(0);
  readonly comunicadosNoLeidos = signal(0);

  ngOnInit() {
    forkJoin({
      contrato: this.inquilinoService.getMiContrato().pipe(catchError(() => of(null))),
      pagos: this.pagosService.getPagosAlquiler().pipe(catchError(() => of([]))),
      comunicados: this.comunidadService.getComunicados().pipe(catchError(() => of([]))),
    }).subscribe({
      next: ({ contrato, pagos, comunicados }) => {
        this.contrato.set(contrato);
        this.pagosPendientes.set((pagos as PagoAlquiler[]).filter(p => p.estado === 'PENDIENTE').length);
        this.comunicadosNoLeidos.set((comunicados as Comunicado[]).filter(c => !c.leido).length);
        this.cargando.set(false);
      },
      error: () => this.cargando.set(false),
    });
  }
}
