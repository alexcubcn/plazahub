import { Component, DestroyRef, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { GestorService } from '../services/gestor.service';

@Component({
  selector: 'app-turno-gestor',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterLink,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSnackBarModule,
    MatProgressSpinnerModule,
  ],
  template: `
    <h1 class="page-title">Turno</h1>

    @if (procesando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else if (!turnoActivo()) {
      <mat-card class="sin-turno-card">
        <mat-card-content>
          <mat-icon class="sin-turno-icon">schedule</mat-icon>
          <p class="sin-turno-titulo">No hay turno activo</p>
          <p class="sin-turno-sub">Abre un turno para empezar a operar la garita.</p>
          <button mat-raised-button color="primary" (click)="abrirTurno()">
            <mat-icon>play_arrow</mat-icon> Abrir turno
          </button>
        </mat-card-content>
      </mat-card>
    } @else {
      @if (turnoActivo()!.sinDisponibilidadProximos7Dias) {
        <div class="alerta-garita">
          <mat-icon>warning_amber</mat-icon>
          <span>No hay disponibilidad configurada en garita para los próximos 7 días. Los inquilinos no pueden marcar visitas.</span>
          <a mat-button color="primary" routerLink="/gestor/garita">Configurar ahora</a>
        </div>
      }
      <mat-card class="turno-card">
        <mat-card-header>
          <mat-card-title>Turno en curso</mat-card-title>
          <mat-card-subtitle>Iniciado: {{ turnoActivo()!.fechaInicio | date:'dd/MM/yyyy HH:mm' }}</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content>
          <div class="timer-display">
            <mat-icon>timer</mat-icon>
            <span class="timer-value">{{ tiempoTranscurrido() }}</span>
          </div>
          <p class="gestor-nombre">Gestor: {{ turnoActivo()!.nombreGestor }}</p>
        </mat-card-content>
      </mat-card>

      @if (!mostrarFormCierre()) {
        <div class="cierre-actions">
          <button mat-raised-button color="warn" (click)="mostrarFormCierre.set(true)">
            <mat-icon>stop_circle</mat-icon> Cerrar turno
          </button>
        </div>
      } @else {
        <mat-card class="cierre-card">
          <mat-card-header>
            <mat-card-title>Cuadre de caja</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <div class="form-fields">
              <mat-form-field appearance="outline">
                <mat-label>Efectivo cobrado (€)</mat-label>
                <input matInput type="number" min="0" step="0.01"
                       [(ngModel)]="efectivoCobrado" (ngModelChange)="recalcular()" />
              </mat-form-field>

              <mat-form-field appearance="outline">
                <mat-label>Efectivo entregado a propietarios (€)</mat-label>
                <input matInput type="number" min="0" step="0.01"
                       [(ngModel)]="efectivoEntregado" (ngModelChange)="recalcular()" />
              </mat-form-field>

              <div class="saldo-display">
                <span class="saldo-label">Saldo en caja:</span>
                <span class="saldo-valor" [class.negativo]="saldoCaja() < 0">
                  {{ saldoCaja() | currency:'EUR':'symbol':'1.2-2' }}
                </span>
              </div>

              <mat-form-field appearance="outline" class="notas-field">
                <mat-label>Notas de cierre (opcional)</mat-label>
                <textarea matInput [(ngModel)]="notasCierre" rows="3"></textarea>
              </mat-form-field>
            </div>
          </mat-card-content>
          <mat-card-actions>
            <button mat-button (click)="mostrarFormCierre.set(false)">Cancelar</button>
            <button mat-raised-button color="warn"
                    (click)="solicitarConfirmacion()"
                    [disabled]="efectivoCobrado < 0 || efectivoEntregado < 0">
              Confirmar cierre
            </button>
          </mat-card-actions>
        </mat-card>

        @if (mostrarConfirmacion()) {
          <mat-card class="confirmacion-card">
            <mat-card-content>
              <mat-icon class="warn-icon">warning</mat-icon>
              <p><strong>¿Confirmar cierre del turno?</strong></p>
              <p class="confirm-sub">Esta acción es irreversible. Revisa los importes antes de confirmar.</p>
              <ul class="resumen-lista">
                <li>Efectivo cobrado: <strong>{{ efectivoCobrado | currency:'EUR':'symbol':'1.2-2' }}</strong></li>
                <li>Entregado a propietarios: <strong>{{ efectivoEntregado | currency:'EUR':'symbol':'1.2-2' }}</strong></li>
                <li>Saldo en caja: <strong>{{ saldoCaja() | currency:'EUR':'symbol':'1.2-2' }}</strong></li>
              </ul>
            </mat-card-content>
            <mat-card-actions>
              <button mat-button (click)="mostrarConfirmacion.set(false)">Volver</button>
              <button mat-raised-button color="warn" (click)="cerrarTurno()">
                Sí, cerrar turno
              </button>
            </mat-card-actions>
          </mat-card>
        }
      }
    }
  `,
  styles: [`
    .page-title { font-size: 1.5rem; font-weight: 700; margin-bottom: var(--ph-space-6); }
    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-8); }

    .sin-turno-card mat-card-content {
      display: flex; flex-direction: column; align-items: center;
      gap: var(--ph-space-3); padding: var(--ph-space-8); text-align: center;
    }
    .sin-turno-icon { font-size: 3rem; color: var(--ph-gray-400); }
    .sin-turno-titulo { font-size: 1.25rem; font-weight: 700; margin: 0; }
    .sin-turno-sub { color: var(--ph-gray-600); margin: 0; }

    .alerta-garita { display: flex; align-items: center; gap: var(--ph-space-2); padding: var(--ph-space-3) var(--ph-space-4); background: #fef9c3; border: 1px solid #fde047; border-radius: var(--ph-radius-md); margin-bottom: var(--ph-space-4); font-size: 0.875rem; color: #92400e; mat-icon { color: #d97706; flex-shrink: 0; } span { flex: 1; } }

    .turno-card { margin-bottom: var(--ph-space-4); }

    .timer-display {
      display: flex; align-items: center; gap: var(--ph-space-2);
      margin: var(--ph-space-4) 0;
    }
    .timer-value { font-size: 2rem; font-weight: 700; font-variant-numeric: tabular-nums; }
    .gestor-nombre { color: var(--ph-gray-600); margin: 0; }

    .cierre-actions { margin-bottom: var(--ph-space-4); }

    .cierre-card { margin-bottom: var(--ph-space-4); }

    .form-fields {
      display: flex; flex-direction: column; gap: var(--ph-space-4);
      max-width: 480px; padding: var(--ph-space-4) 0;
    }
    .notas-field { width: 100%; }

    .saldo-display {
      display: flex; align-items: center; gap: var(--ph-space-2);
      padding: var(--ph-space-3) var(--ph-space-4);
      background: var(--ph-gray-50, #f9fafb);
      border-radius: 8px;
    }
    .saldo-label { font-weight: 600; }
    .saldo-valor { font-size: 1.25rem; font-weight: 700; color: var(--ph-success, #22c55e); }
    .saldo-valor.negativo { color: var(--ph-danger, #ef4444); }

    .confirmacion-card {
      border: 2px solid var(--ph-danger, #ef4444);
      background: #fff5f5;
    }
    .confirmacion-card mat-card-content {
      display: flex; flex-direction: column; align-items: flex-start;
      gap: var(--ph-space-2); padding: var(--ph-space-4);
    }
    .warn-icon { color: var(--ph-danger, #ef4444); font-size: 2rem; }
    .confirm-sub { color: var(--ph-gray-600); margin: 0; font-size: 0.875rem; }
    .resumen-lista { margin: 0; padding-left: var(--ph-space-5); }
    .resumen-lista li { margin-bottom: var(--ph-space-1); }
  `],
})
export class TurnoGestorComponent implements OnInit {
  private readonly gestorService = inject(GestorService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly destroyRef = inject(DestroyRef);

  readonly turnoActivo = this.gestorService.turnoActivo;
  readonly procesando = signal(false);
  readonly mostrarFormCierre = signal(false);
  readonly mostrarConfirmacion = signal(false);

  readonly tiempoTranscurrido = signal('00:00:00');

  efectivoCobrado = 0;
  efectivoEntregado = 0;
  notasCierre = '';

  readonly saldoCaja = computed(() => this.efectivoCobrado - this.efectivoEntregado);

  ngOnInit(): void {
    const interval = setInterval(() => this.actualizarTimer(), 1000);
    this.destroyRef.onDestroy(() => clearInterval(interval));
    this.actualizarTimer();
  }

  recalcular(): void {}

  private actualizarTimer(): void {
    const turno = this.turnoActivo();
    if (!turno) { this.tiempoTranscurrido.set('00:00:00'); return; }
    const diff = Math.floor((Date.now() - new Date(turno.fechaInicio).getTime()) / 1000);
    const h = Math.floor(diff / 3600).toString().padStart(2, '0');
    const m = Math.floor((diff % 3600) / 60).toString().padStart(2, '0');
    const s = (diff % 60).toString().padStart(2, '0');
    this.tiempoTranscurrido.set(`${h}:${m}:${s}`);
  }

  abrirTurno(): void {
    this.procesando.set(true);
    this.gestorService.abrirTurno().subscribe({
      next: () => {
        this.procesando.set(false);
        this.snackBar.open('Turno abierto correctamente', 'OK', { duration: 3000 });
      },
      error: () => {
        this.procesando.set(false);
        this.snackBar.open('Error al abrir el turno', 'OK', { duration: 4000 });
      },
    });
  }

  solicitarConfirmacion(): void {
    this.mostrarConfirmacion.set(true);
  }

  cerrarTurno(): void {
    const turno = this.turnoActivo();
    if (!turno) return;
    this.procesando.set(true);
    this.mostrarConfirmacion.set(false);
    this.gestorService.cerrarTurno(turno.id, {
      efectivoCobrado: this.efectivoCobrado,
      efectivoEntregadoPropietarios: this.efectivoEntregado,
      notasCierre: this.notasCierre || undefined,
    }).subscribe({
      next: () => {
        this.procesando.set(false);
        this.mostrarFormCierre.set(false);
        this.efectivoCobrado = 0;
        this.efectivoEntregado = 0;
        this.notasCierre = '';
        this.snackBar.open('Turno cerrado correctamente', 'OK', { duration: 3000 });
      },
      error: () => {
        this.procesando.set(false);
        this.snackBar.open('Error al cerrar el turno', 'OK', { duration: 4000 });
      },
    });
  }
}
