import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { GestorService, PagoGarita } from '../services/gestor.service';

const ESTADO_LABELS: Record<string, string> = {
  PENDIENTE: 'Pendiente',
  EN_GARITA: 'Cobrado en garita',
  NOTIFICADO_POR_INQUILINO: 'Bizum notificado',
  CONFIRMADO: 'Confirmado',
  ENTREGADO_PROPIETARIO: 'Entregado',
};

@Component({
  selector: 'app-cobros-garita',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatChipsModule,
    MatIconModule,
    MatSnackBarModule,
    MatProgressSpinnerModule,
  ],
  template: `
    <h1 class="page-title">Cobros en garita</h1>

    @if (cargando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else if (pagos().length === 0) {
      <p class="empty-state">No hay pagos pendientes en plazas delegadas.</p>
    } @else {
      <div class="pagos-list">
        @for (pago of pagos(); track pago.id) {
          <mat-card class="pago-card">
            <mat-card-content>
              <div class="pago-header">
                <div class="pago-info">
                  <span class="pago-plaza">Plaza {{ pago.numeroPlaza }}</span>
                  <span class="pago-inquilino">{{ pago.nombreInquilino }}</span>
                  <span class="pago-periodo">{{ pago.periodo }}</span>
                </div>
                <div class="pago-monto-wrap">
                  <span class="pago-monto">{{ pago.monto | currency:'EUR':'symbol':'1.2-2' }}</span>
                  <mat-chip [class]="'estado-' + pago.estado.toLowerCase()">
                    {{ estadoLabel(pago.estado) }}
                  </mat-chip>
                </div>
              </div>
              <div class="pago-actions">
                @if (pago.estado === 'PENDIENTE' && pago.metodo === 'EFECTIVO') {
                  <button mat-stroked-button color="primary"
                          [disabled]="procesando()[pago.id]"
                          (click)="cobrarEfectivo(pago)">
                    <mat-icon>payments</mat-icon> Cobrado en garita
                  </button>
                }
                @if (pago.estado === 'NOTIFICADO_POR_INQUILINO') {
                  <button mat-stroked-button color="accent"
                          [disabled]="procesando()[pago.id]"
                          (click)="confirmarBizum(pago)">
                    <mat-icon>check_circle</mat-icon> Confirmar Bizum
                  </button>
                }
                @if (pago.estado === 'EN_GARITA' || pago.estado === 'CONFIRMADO') {
                  <button mat-icon-button
                          title="Descargar recibo"
                          (click)="descargarRecibo(pago)">
                    <mat-icon>download</mat-icon>
                  </button>
                }
              </div>
            </mat-card-content>
          </mat-card>
        }
      </div>
    }
  `,
  styles: [`
    .page-title { font-size: 1.5rem; font-weight: 700; margin-bottom: var(--ph-space-6); }
    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-8); }
    .empty-state { color: var(--ph-gray-500); }

    .pagos-list { display: flex; flex-direction: column; gap: var(--ph-space-3); }

    .pago-card mat-card-content { padding: var(--ph-space-4); }

    .pago-header {
      display: flex; justify-content: space-between; align-items: flex-start;
      margin-bottom: var(--ph-space-3);
    }
    .pago-info { display: flex; flex-direction: column; gap: 2px; }
    .pago-plaza { font-weight: 700; font-size: 1rem; }
    .pago-inquilino { color: var(--ph-gray-600); font-size: 0.875rem; }
    .pago-periodo { font-size: 0.8rem; color: var(--ph-gray-400); }

    .pago-monto-wrap { display: flex; flex-direction: column; align-items: flex-end; gap: var(--ph-space-1); }
    .pago-monto { font-size: 1.25rem; font-weight: 700; color: var(--ph-text-primary); }

    .pago-actions { display: flex; gap: var(--ph-space-2); flex-wrap: wrap; }

    .estado-pendiente { --mdc-chip-label-text-color: #b45309; background: #fef3c7 !important; }
    .estado-en_garita { --mdc-chip-label-text-color: #1d4ed8; background: #dbeafe !important; }
    .estado-notificado_por_inquilino { --mdc-chip-label-text-color: #6b21a8; background: #f3e8ff !important; }
    .estado-confirmado { --mdc-chip-label-text-color: #16a34a; background: #dcfce7 !important; }
    .estado-entregado_propietario { --mdc-chip-label-text-color: var(--ph-gray-600); background: var(--ph-gray-100) !important; }
  `],
})
export class CobrosGaritaComponent implements OnInit {
  private readonly gestorService = inject(GestorService);
  private readonly snackBar = inject(MatSnackBar);

  readonly cargando = signal(true);
  readonly pagos = signal<PagoGarita[]>([]);
  readonly procesando = signal<Record<string, boolean>>({});

  ngOnInit(): void {
    this.cargarPagos();
  }

  private cargarPagos(): void {
    this.cargando.set(true);
    this.gestorService.getPagosPendientes().subscribe({
      next: data => { this.pagos.set(data); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }

  cobrarEfectivo(pago: PagoGarita): void {
    this.setProcessing(pago.id, true);
    this.gestorService.actualizarEstadoPago(pago.id, 'EN_GARITA').subscribe({
      next: () => {
        this.setProcessing(pago.id, false);
        this.snackBar.open('Pago registrado en garita', 'OK', { duration: 3000 });
        this.cargarPagos();
      },
      error: () => {
        this.setProcessing(pago.id, false);
        this.snackBar.open('Error al actualizar el pago', 'OK', { duration: 4000 });
      },
    });
  }

  confirmarBizum(pago: PagoGarita): void {
    this.setProcessing(pago.id, true);
    this.gestorService.actualizarEstadoPago(pago.id, 'CONFIRMADO').subscribe({
      next: () => {
        this.setProcessing(pago.id, false);
        this.snackBar.open('Bizum confirmado', 'OK', { duration: 3000 });
        this.cargarPagos();
      },
      error: () => {
        this.setProcessing(pago.id, false);
        this.snackBar.open('Error al confirmar el Bizum', 'OK', { duration: 4000 });
      },
    });
  }

  descargarRecibo(pago: PagoGarita): void {
    this.gestorService.descargarRecibo(pago.id, pago.periodo);
  }

  estadoLabel(estado: string): string {
    return ESTADO_LABELS[estado] ?? estado;
  }

  private setProcessing(id: string, value: boolean): void {
    this.procesando.update(m => ({ ...m, [id]: value }));
  }
}
