import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule, CurrencyPipe, DatePipe } from '@angular/common';
import { BaseChartDirective } from 'ng2-charts';
import { ChartData, ChartOptions } from 'chart.js';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import {
  ReportingService,
  ResumenFinanciero,
  ResumenGastos,
  OcupacionPlazas,
  TurnoResumen,
} from '../services/reporting.service';
import { AdminService } from '../services/admin.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    BaseChartDirective,
    MatCardModule,
    MatButtonModule,
    MatProgressSpinnerModule,
    MatTableModule,
    MatIconModule,
    CurrencyPipe,
    DatePipe,
  ],
  template: `
    <div class="dashboard-container">
      <h1>Dashboard</h1>

      @if (cargando()) {
        <div class="loading-center">
          <mat-spinner diameter="48"></mat-spinner>
        </div>
      } @else {

        <!-- KPIs -->
        <div class="kpi-grid">
          <mat-card>
            <mat-card-content>
              <div class="kpi-label">Ingresos alquiler (mes)</div>
              <div class="kpi-value">{{ financiero()?.ingresosAlquilerMesActual | currency:'EUR':'symbol':'1.2-2':'es' }}</div>
            </mat-card-content>
          </mat-card>
          <mat-card>
            <mat-card-content>
              <div class="kpi-label">Cuotas recaudadas (mes)</div>
              <div class="kpi-value">{{ financiero()?.cuotasRecaudadasMesActual | currency:'EUR':'symbol':'1.2-2':'es' }}</div>
            </mat-card-content>
          </mat-card>
          <mat-card>
            <mat-card-content>
              <div class="kpi-label">Morosos</div>
              <div class="kpi-value kpi-alert">{{ financiero()?.totalMorosos }}</div>
              <div class="kpi-sub">{{ financiero()?.importeMorosos | currency:'EUR':'symbol':'1.2-2':'es' }} adeudados</div>
            </mat-card-content>
          </mat-card>
          <mat-card>
            <mat-card-content>
              <div class="kpi-label">Ocupación</div>
              <div class="kpi-value">{{ ocupacion()?.porcentajeOcupacion }}%</div>
              <div class="kpi-sub">{{ ocupacion()?.alquiladas }}/{{ ocupacion()?.total }} plazas</div>
            </mat-card-content>
          </mat-card>
          <mat-card>
            <mat-card-content>
              <div class="kpi-label">Gastos del mes</div>
              <div class="kpi-value">{{ financiero()?.totalGastosMesActual | currency:'EUR':'symbol':'1.2-2':'es' }}</div>
            </mat-card-content>
          </mat-card>
          <mat-card [class.kpi-saldo-negativo]="(financiero()?.saldoFondoMesActual ?? 0) < 0">
            <mat-card-content>
              <div class="kpi-label">Saldo del fondo (mes)</div>
              <div class="kpi-value" [class.kpi-alert]="(financiero()?.saldoFondoMesActual ?? 0) < 0">
                {{ financiero()?.saldoFondoMesActual | currency:'EUR':'symbol':'1.2-2':'es' }}
              </div>
              <div class="kpi-sub">Cuotas − gastos</div>
            </mat-card-content>
          </mat-card>
        </div>

        <!-- Gráficas -->
        <div class="charts-grid">
          <mat-card>
            <mat-card-header><mat-card-title>Ingresos alquiler (últimos 6 meses)</mat-card-title></mat-card-header>
            <mat-card-content>
              <canvas baseChart
                [data]="ingresosChartData"
                [options]="barChartOptions"
                type="bar"
                aria-label="Gráfica de barras de ingresos por alquiler de los últimos 6 meses">
              </canvas>
            </mat-card-content>
          </mat-card>

          <mat-card>
            <mat-card-header><mat-card-title>Estado pagos comunidad</mat-card-title></mat-card-header>
            <mat-card-content>
              <canvas baseChart
                [data]="pagosChartData"
                [options]="doughnutOptions"
                type="doughnut"
                aria-label="Gráfica de distribución de estados de pagos de comunidad">
              </canvas>
            </mat-card-content>
          </mat-card>

          <mat-card>
            <mat-card-header><mat-card-title>Ocupación de plazas</mat-card-title></mat-card-header>
            <mat-card-content>
              <canvas baseChart
                [data]="ocupacionChartData"
                [options]="doughnutOptions"
                type="doughnut"
                aria-label="Gráfica de ocupación de plazas por estado">
              </canvas>
            </mat-card-content>
          </mat-card>

          <mat-card>
            <mat-card-header><mat-card-title>Gastos por categoría (mes)</mat-card-title></mat-card-header>
            <mat-card-content>
              @if (resumenGastos()?.porCategoria?.length) {
                <canvas baseChart
                  [data]="gastosChartData"
                  [options]="doughnutOptions"
                  type="doughnut"
                  aria-label="Gráfica de distribución de gastos por categoría del mes actual">
                </canvas>
              } @else {
                <p class="empty-turnos">Sin gastos registrados este mes.</p>
              }
            </mat-card-content>
          </mat-card>
        </div>

        <!-- Últimos turnos -->
        <mat-card class="turnos-card">
          <mat-card-header><mat-card-title>Últimos turnos cerrados</mat-card-title></mat-card-header>
          <mat-card-content>
            @if (turnos().length === 0) {
              <p class="empty-turnos">No hay turnos cerrados registrados.</p>
            } @else {
              <table mat-table [dataSource]="turnos()" class="turnos-table">
                <ng-container matColumnDef="gestor">
                  <th mat-header-cell *matHeaderCellDef>Gestor</th>
                  <td mat-cell *matCellDef="let t">{{ t.gestorNombre }}</td>
                </ng-container>
                <ng-container matColumnDef="apertura">
                  <th mat-header-cell *matHeaderCellDef>Apertura</th>
                  <td mat-cell *matCellDef="let t">{{ t.fechaInicio | date:'dd/MM/yy HH:mm' }}</td>
                </ng-container>
                <ng-container matColumnDef="cierre">
                  <th mat-header-cell *matHeaderCellDef>Cierre</th>
                  <td mat-cell *matCellDef="let t">{{ t.fechaFin | date:'dd/MM/yy HH:mm' }}</td>
                </ng-container>
                <ng-container matColumnDef="cobrado">
                  <th mat-header-cell *matHeaderCellDef>Cobrado</th>
                  <td mat-cell *matCellDef="let t">{{ t.efectivoCobrado | currency:'EUR':'symbol':'1.2-2':'es' }}</td>
                </ng-container>
                <ng-container matColumnDef="entregado">
                  <th mat-header-cell *matHeaderCellDef>Entregado</th>
                  <td mat-cell *matCellDef="let t">{{ t.efectivoEntregadoPropietarios | currency:'EUR':'symbol':'1.2-2':'es' }}</td>
                </ng-container>
                <ng-container matColumnDef="caja">
                  <th mat-header-cell *matHeaderCellDef>En caja</th>
                  <td mat-cell *matCellDef="let t">{{ t.efectivoEnCajaCierre | currency:'EUR':'symbol':'1.2-2':'es' }}</td>
                </ng-container>
                <tr mat-header-row *matHeaderRowDef="turnoColumns"></tr>
                <tr mat-row *matRowDef="let row; columns: turnoColumns;"></tr>
              </table>
            }
          </mat-card-content>
        </mat-card>

        <!-- Exportaciones -->
        <mat-card class="exports-card">
          <mat-card-header><mat-card-title>Exportar a Excel</mat-card-title></mat-card-header>
          <mat-card-content class="exports-grid">
            <button mat-stroked-button (click)="descargar('morosos/export', 'morosos.xlsx')">
              <mat-icon>download</mat-icon> Morosos
            </button>
            <button mat-stroked-button (click)="descargar('pagos-alquiler/export', 'pagos-alquiler.xlsx')">
              <mat-icon>download</mat-icon> Pagos alquiler
            </button>
            <button mat-stroked-button (click)="descargar('cuotas/export', 'cuotas.xlsx')">
              <mat-icon>download</mat-icon> Cuotas comunidad
            </button>
            <button mat-stroked-button (click)="descargar('turnos/export', 'turnos.xlsx')">
              <mat-icon>download</mat-icon> Turnos gestor
            </button>
            <button mat-stroked-button (click)="exportarGastos()">
              <mat-icon>download</mat-icon> Gastos comunidad
            </button>
          </mat-card-content>
        </mat-card>

      }
    </div>
  `,
  styles: [`
    .dashboard-container { padding: 24px; max-width: 1200px; margin: 0 auto; }
    h1 { margin-bottom: 24px; }
    .loading-center { display: flex; justify-content: center; padding: 64px; }
    .kpi-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 16px; margin-bottom: 24px; }
    .kpi-label { font-size: 13px; color: var(--mat-sys-on-surface-variant, #666); margin-bottom: 8px; }
    .kpi-value { font-size: 28px; font-weight: 600; }
    .kpi-alert { color: var(--mat-sys-error, #c62828); }
    .kpi-sub { font-size: 12px; color: var(--mat-sys-on-surface-variant, #666); margin-top: 4px; }
    .charts-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(300px, 1fr)); gap: 16px; margin-bottom: 24px; }
    .turnos-card { margin-bottom: 24px; }
    .turnos-table { width: 100%; }
    .empty-turnos { color: var(--mat-sys-on-surface-variant, #666); padding: 16px 0; margin: 0; }
    .exports-card { margin-bottom: 24px; }
    .exports-grid { display: flex; gap: 12px; flex-wrap: wrap; padding-top: 8px; }
    .kpi-saldo-negativo { border-left: 3px solid var(--mat-sys-error, #c62828); }
    canvas { max-height: 250px; }
    @media (max-width: 768px) {
      .dashboard-container { padding: 16px; }
      .kpi-value { font-size: 22px; }
    }
  `],
})
export class DashboardComponent implements OnInit {
  private readonly reporting = inject(ReportingService);
  private readonly adminService = inject(AdminService);

  cargando = signal(true);
  financiero = signal<ResumenFinanciero | null>(null);
  ocupacion = signal<OcupacionPlazas | null>(null);
  turnos = signal<TurnoResumen[]>([]);
  resumenGastos = signal<ResumenGastos | null>(null);

  readonly turnoColumns = ['gestor', 'apertura', 'cierre', 'cobrado', 'entregado', 'caja'];

  ingresosChartData: ChartData<'bar'> = { labels: [], datasets: [] };
  pagosChartData: ChartData<'doughnut'> = { labels: ['Pendiente', 'Pagada', 'Moroso'], datasets: [] };
  ocupacionChartData: ChartData<'doughnut'> = { labels: ['Disponible', 'Alquilada', 'En venta', 'Uso propio', 'Mantenimiento'], datasets: [] };
  gastosChartData: ChartData<'doughnut'> = { labels: [], datasets: [] };

  barChartOptions: ChartOptions<'bar'> = {
    responsive: true,
    plugins: { legend: { display: false } },
    scales: { y: { beginAtZero: true } },
  };

  doughnutOptions: ChartOptions<'doughnut'> = {
    responsive: true,
    plugins: { legend: { position: 'bottom' } },
  };

  async ngOnInit() {
    try {
      const [fin, ocup, series, ultimosTurnos, gastosResumen] = await Promise.all([
        this.reporting.getResumenFinanciero(),
        this.reporting.getOcupacion(),
        this.reporting.getSeries('INGRESOS_ALQUILER', 6),
        this.reporting.getUltimosTurnos(),
        this.reporting.getResumenGastos().catch(() => null),
      ]);

      this.financiero.set(fin);
      this.ocupacion.set(ocup);
      this.turnos.set(ultimosTurnos);
      if (gastosResumen) {
        this.resumenGastos.set(gastosResumen);
        const gastoColors = ['#FF6384', '#36A2EB', '#FFCE56', '#4BC0C0', '#9966FF', '#FF9F40'];
        this.gastosChartData = {
          labels: gastosResumen.porCategoria.map(g => `${g.nombre} (${g.porcentaje}%)`),
          datasets: [{
            data: gastosResumen.porCategoria.map(g => g.total),
            backgroundColor: gastoColors.slice(0, gastosResumen.porCategoria.length),
          }],
        };
      }

      this.ingresosChartData = {
        labels: series.puntos.map(p => p.periodo),
        datasets: [{
          data: series.puntos.map(p => p.importe),
          backgroundColor: '#4CAF50',
          label: 'Ingresos (€)',
        }],
      };

      this.pagosChartData = {
        labels: ['Pendiente', 'Pagada', 'Moroso'],
        datasets: [{
          data: [fin.pagosComunidadPendientes, fin.pagosComunidadPagados, fin.pagosComunidadMorosos],
          backgroundColor: ['#FFC107', '#4CAF50', '#F44336'],
        }],
      };

      this.ocupacionChartData = {
        labels: ['Disponible', 'Alquilada', 'En venta', 'Uso propio', 'Mantenimiento'],
        datasets: [{
          data: [ocup.disponibles, ocup.alquiladas, ocup.enVenta, ocup.usoPropio, ocup.mantenimiento],
          backgroundColor: ['#4CAF50', '#2196F3', '#FF9800', '#9C27B0', '#F44336'],
        }],
      };
    } finally {
      this.cargando.set(false);
    }
  }

  descargar(endpoint: string, filename: string) {
    this.reporting.downloadExcel(endpoint, filename);
  }

  exportarGastos() {
    this.adminService.exportarGastos().subscribe(blob => {
      const url = URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = `gastos-${new Date().toISOString().split('T')[0]}.xlsx`;
      a.click();
      URL.revokeObjectURL(url);
    });
  }
}
