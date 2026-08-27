import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { map } from 'rxjs/operators';

interface PagoAdminItem {
  id: string;
  numeroPlaza: string;
  nombreInquilino: string;
  periodo: string;
  monto: number;
  metodo: string;
  estado: string;
  fechaPago?: string;
  createdAt: string;
}

const ESTADOS_PAGO = ['PENDIENTE', 'EN_GARITA', 'NOTIFICADO_POR_INQUILINO', 'CONFIRMADO', 'ENTREGADO_PROPIETARIO'];
const ESTADO_LABELS: Record<string, string> = {
  PENDIENTE: 'Pendiente', EN_GARITA: 'En garita', NOTIFICADO_POR_INQUILINO: 'Bizum notif.',
  CONFIRMADO: 'Confirmado', ENTREGADO_PROPIETARIO: 'Entregado',
};

@Component({
  selector: 'app-pagos-admin',
  standalone: true,
  imports: [
    CommonModule, FormsModule, MatCardModule, MatButtonModule, MatChipsModule,
    MatIconModule, MatSelectModule, MatFormFieldModule, MatSnackBarModule, MatProgressSpinnerModule,
  ],
  template: `
    <div class="page-header">
      <h1 class="page-title">Pagos de alquiler</h1>
      <div class="filtros">
        <mat-form-field appearance="outline" class="filtro-select">
          <mat-label>Estado</mat-label>
          <mat-select [(ngModel)]="filtroEstado" (ngModelChange)="cargar()">
            <mat-option value="">Todos</mat-option>
            @for (e of estadosPago; track e) {
              <mat-option [value]="e">{{ estadoLabel(e) }}</mat-option>
            }
          </mat-select>
        </mat-form-field>
      </div>
    </div>

    @if (cargando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else if (pagos().length === 0) {
      <p class="empty-state">No hay pagos con ese filtro.</p>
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
                  <span class="pago-metodo">{{ pago.metodo }}</span>
                </div>
                <div class="pago-right">
                  <span class="pago-monto">{{ pago.monto | currency:'EUR':'symbol':'1.2-2' }}</span>
                  <mat-chip [class]="'estado-' + pago.estado.toLowerCase()">
                    {{ estadoLabel(pago.estado) }}
                  </mat-chip>
                </div>
              </div>
              <div class="pago-actions">
                <mat-form-field appearance="outline" class="estado-select">
                  <mat-label>Cambiar estado</mat-label>
                  <mat-select [ngModel]="pago.estado"
                              [disabled]="procesando()[pago.id]"
                              (ngModelChange)="cambiarEstado(pago, $event)">
                    @for (e of estadosPago; track e) {
                      <mat-option [value]="e">{{ estadoLabel(e) }}</mat-option>
                    }
                  </mat-select>
                </mat-form-field>
                @if (pago.estado === 'EN_GARITA' || pago.estado === 'CONFIRMADO') {
                  <button mat-icon-button title="Descargar recibo" (click)="descargarRecibo(pago)">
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
    .page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: var(--ph-space-6); flex-wrap: wrap; gap: var(--ph-space-3); }
    .page-title { font-size: 1.5rem; font-weight: 700; margin: 0; }
    .filtro-select { min-width: 200px; }
    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-8); }
    .empty-state { color: var(--ph-gray-500); }

    .pagos-list { display: flex; flex-direction: column; gap: var(--ph-space-3); }
    .pago-card mat-card-content { padding: var(--ph-space-4); }
    .pago-header { display: flex; justify-content: space-between; align-items: flex-start; gap: var(--ph-space-3); margin-bottom: var(--ph-space-3); }
    .pago-info { display: flex; flex-direction: column; gap: 3px; }
    .pago-plaza { font-weight: 700; }
    .pago-inquilino { color: var(--ph-primary); font-size: 0.9rem; }
    .pago-periodo, .pago-metodo { font-size: 0.8rem; color: var(--ph-gray-500); }
    .pago-right { display: flex; flex-direction: column; align-items: flex-end; gap: var(--ph-space-1); }
    .pago-monto { font-size: 1.25rem; font-weight: 700; }
    .pago-actions { display: flex; align-items: center; gap: var(--ph-space-2); }
    .estado-select { min-width: 200px; }

    .estado-pendiente { --mdc-chip-label-text-color: #b45309; background: #fef3c7 !important; }
    .estado-en_garita { --mdc-chip-label-text-color: #1d4ed8; background: #dbeafe !important; }
    .estado-notificado_por_inquilino { --mdc-chip-label-text-color: #6b21a8; background: #f3e8ff !important; }
    .estado-confirmado { --mdc-chip-label-text-color: #16a34a; background: #dcfce7 !important; }
    .estado-entregado_propietario { --mdc-chip-label-text-color: var(--ph-gray-600); background: var(--ph-gray-100) !important; }
  `],
})
export class PagosAdminComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly snackBar = inject(MatSnackBar);

  readonly cargando = signal(true);
  readonly pagos = signal<PagoAdminItem[]>([]);
  readonly procesando = signal<Record<string, boolean>>({});
  readonly estadosPago = ESTADOS_PAGO;
  filtroEstado = '';

  ngOnInit(): void { this.cargar(); }

  cargar(): void {
    this.cargando.set(true);
    let params = new HttpParams();
    if (this.filtroEstado) params = params.set('estado', this.filtroEstado);
    this.http.get<{ data: PagoAdminItem[] }>('/api/v1/pagos', { params })
      .pipe(map(r => r.data ?? []))
      .subscribe({
        next: data => { this.pagos.set(data); this.cargando.set(false); },
        error: () => this.cargando.set(false),
      });
  }

  estadoLabel(e: string): string { return ESTADO_LABELS[e] ?? e; }

  cambiarEstado(pago: PagoAdminItem, nuevoEstado: string): void {
    if (nuevoEstado === pago.estado) return;
    this.procesando.update(m => ({ ...m, [pago.id]: true }));
    this.http.patch(`/api/v1/pagos/${pago.id}/estado`, { estado: nuevoEstado }).subscribe({
      next: () => {
        this.snackBar.open('Estado actualizado', 'OK', { duration: 2000 });
        this.cargar();
      },
      error: () => {
        this.procesando.update(m => ({ ...m, [pago.id]: false }));
        this.snackBar.open('Error al actualizar estado', 'OK', { duration: 4000 });
      },
    });
  }

  descargarRecibo(pago: PagoAdminItem): void {
    this.http.get(`/api/v1/pagos/${pago.id}/recibo`, { responseType: 'blob' }).subscribe(blob => {
      const url = URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url; a.download = `recibo-${pago.periodo}.pdf`; a.click();
      URL.revokeObjectURL(url);
    });
  }
}
