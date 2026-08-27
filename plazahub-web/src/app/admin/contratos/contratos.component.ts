import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { AdminService, ContratoAdmin } from '../services/admin.service';

const ESTADO_LABELS: Record<string, string> = {
  ACTIVO: 'Activo', FINALIZADO: 'Finalizado', CANCELADO: 'Cancelado',
};

@Component({
  selector: 'app-contratos-admin',
  standalone: true,
  imports: [
    CommonModule, FormsModule, MatCardModule, MatButtonModule, MatChipsModule,
    MatIconModule, MatSelectModule, MatFormFieldModule, MatSnackBarModule, MatProgressSpinnerModule,
  ],
  template: `
    <div class="page-header">
      <h1 class="page-title">Contratos</h1>
      <mat-form-field appearance="outline" class="filtro-select">
        <mat-label>Estado</mat-label>
        <mat-select [(ngModel)]="filtroEstado" (ngModelChange)="cargar()">
          <mat-option value="">Todos</mat-option>
          <mat-option value="ACTIVO">Activo</mat-option>
          <mat-option value="FINALIZADO">Finalizado</mat-option>
          <mat-option value="CANCELADO">Cancelado</mat-option>
        </mat-select>
      </mat-form-field>
    </div>

    @if (cargando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else if (contratos().length === 0) {
      <p class="empty-state">No hay contratos con ese filtro.</p>
    } @else {
      <div class="contratos-list">
        @for (c of contratos(); track c.id) {
          <mat-card class="contrato-card">
            <mat-card-content>
              <div class="contrato-header">
                <div class="contrato-info">
                  <span class="contrato-plaza">Plaza {{ c.numeroPlaza }}</span>
                  <span class="contrato-inquilino">{{ c.nombreInquilino }}</span>
                  <span class="contrato-precio">{{ c.precioMensual | currency:'EUR':'symbol':'1.2-2' }}/mes</span>
                  <span class="contrato-fechas">
                    {{ c.fechaInicio | date:'dd/MM/yyyy' }}
                    @if (c.fechaFin) { → {{ c.fechaFin | date:'dd/MM/yyyy' }} }
                  </span>
                </div>
                <div class="contrato-meta">
                  <mat-chip [class]="'estado-' + c.estado.toLowerCase()">{{ estadoLabel(c.estado) }}</mat-chip>
                  <span class="metodo-pago">{{ c.metodoPagoConfigurado }}</span>
                </div>
              </div>
              @if (c.estado === 'ACTIVO') {
                <div class="contrato-actions">
                  <button mat-stroked-button color="warn"
                          [disabled]="procesando()[c.id]"
                          (click)="finalizarContrato(c)">
                    <mat-icon>stop_circle</mat-icon> Finalizar contrato
                  </button>
                </div>
              }
            </mat-card-content>
          </mat-card>
        }
      </div>
    }
  `,
  styles: [`
    .page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: var(--ph-space-6); flex-wrap: wrap; gap: var(--ph-space-3); }
    .page-title { font-size: 1.5rem; font-weight: 700; margin: 0; }
    .filtro-select { min-width: 160px; }
    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-8); }
    .empty-state { color: var(--ph-gray-500); }

    .contratos-list { display: flex; flex-direction: column; gap: var(--ph-space-3); }
    .contrato-card mat-card-content { padding: var(--ph-space-4); }
    .contrato-header { display: flex; justify-content: space-between; align-items: flex-start; gap: var(--ph-space-3); margin-bottom: var(--ph-space-3); }
    .contrato-info { display: flex; flex-direction: column; gap: 3px; }
    .contrato-plaza { font-weight: 700; font-size: 1rem; }
    .contrato-inquilino { font-weight: 600; color: var(--ph-primary); }
    .contrato-precio { font-size: 1.1rem; font-weight: 700; color: var(--ph-text-primary); }
    .contrato-fechas { font-size: 0.8rem; color: var(--ph-gray-500); }
    .contrato-meta { display: flex; flex-direction: column; align-items: flex-end; gap: var(--ph-space-1); }
    .metodo-pago { font-size: 0.75rem; color: var(--ph-gray-400); }
    .contrato-actions { display: flex; gap: var(--ph-space-2); }

    .estado-activo { --mdc-chip-label-text-color: #16a34a; background: #dcfce7 !important; }
    .estado-finalizado { --mdc-chip-label-text-color: var(--ph-gray-600); background: var(--ph-gray-100) !important; }
    .estado-cancelado { --mdc-chip-label-text-color: #dc2626; background: #fee2e2 !important; }
  `],
})
export class ContratosAdminComponent implements OnInit {
  private readonly adminService = inject(AdminService);
  private readonly snackBar = inject(MatSnackBar);

  readonly cargando = signal(true);
  readonly contratos = signal<ContratoAdmin[]>([]);
  readonly procesando = signal<Record<string, boolean>>({});
  filtroEstado = 'ACTIVO';

  ngOnInit(): void { this.cargar(); }

  cargar(): void {
    this.cargando.set(true);
    this.adminService.getContratos(this.filtroEstado || undefined).subscribe({
      next: data => { this.contratos.set(data); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }

  estadoLabel(e: string): string { return ESTADO_LABELS[e] ?? e; }

  finalizarContrato(c: ContratoAdmin): void {
    this.procesando.update(m => ({ ...m, [c.id]: true }));
    this.adminService.actualizarEstadoContrato(c.id, 'FINALIZADO').subscribe({
      next: () => {
        this.snackBar.open('Contrato finalizado', 'OK', { duration: 3000 });
        this.cargar();
      },
      error: () => {
        this.procesando.update(m => ({ ...m, [c.id]: false }));
        this.snackBar.open('Error al finalizar el contrato', 'OK', { duration: 4000 });
      },
    });
  }
}
