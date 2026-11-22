import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { HttpClient } from '@angular/common/http';
import { map, tap } from 'rxjs/operators';

interface TurnoVigilante {
  id: string;
  fechaInicio: string;
  estado: string;
  tipoTurno: string;
  notasCierre?: string;
}

@Component({
  selector: 'app-vigilante-turno',
  standalone: true,
  imports: [
    CommonModule, FormsModule,
    MatCardModule, MatButtonModule, MatIconModule,
    MatFormFieldModule, MatInputModule, MatSnackBarModule, MatProgressSpinnerModule,
  ],
  template: `
    <h1 class="page-title">Turno de vigilancia</h1>

    @if (procesando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else if (!turnoActivo()) {
      <mat-card class="sin-turno-card">
        <mat-card-content>
          <mat-icon class="sin-turno-icon">security</mat-icon>
          <p class="sin-turno-titulo">Sin turno activo</p>
          <p class="sin-turno-sub">Inicia tu turno de vigilancia para registrar incidencias.</p>
          <button mat-raised-button color="primary" (click)="abrirTurno()">
            <mat-icon>play_arrow</mat-icon> Iniciar turno de vigilancia
          </button>
        </mat-card-content>
      </mat-card>
    } @else {
      <mat-card class="turno-card">
        <mat-card-header>
          <mat-icon mat-card-avatar>security</mat-icon>
          <mat-card-title>Turno en curso</mat-card-title>
          <mat-card-subtitle>Iniciado: {{ turnoActivo()!.fechaInicio | date:'dd/MM/yyyy HH:mm' }}</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content>
          <div class="timer-display">
            <mat-icon>timer</mat-icon>
            <span class="timer-value">{{ tiempoTranscurrido() }}</span>
          </div>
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
            <mat-card-title>Cerrar turno</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <mat-form-field appearance="outline" class="notas-field">
              <mat-label>Nota de cierre (opcional)</mat-label>
              <textarea matInput [(ngModel)]="notasCierre" rows="3"
                        placeholder="Ej: Ronda completada sin incidencias"></textarea>
            </mat-form-field>
          </mat-card-content>
          <mat-card-actions>
            <button mat-button (click)="mostrarFormCierre.set(false)">Cancelar</button>
            <button mat-raised-button color="warn" (click)="cerrarTurno()">
              Confirmar cierre
            </button>
          </mat-card-actions>
        </mat-card>
      }
    }
  `,
  styles: [`
    .page-title { font-size: 1.5rem; font-weight: 700; margin-bottom: var(--ph-space-6); }
    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-8); }
    .sin-turno-card mat-card-content { display: flex; flex-direction: column; align-items: center; gap: var(--ph-space-3); padding: var(--ph-space-8); text-align: center; }
    .sin-turno-icon { font-size: 3rem; color: var(--ph-gray-400); width: 3rem; height: 3rem; }
    .sin-turno-titulo { font-size: 1.25rem; font-weight: 700; margin: 0; }
    .sin-turno-sub { color: var(--ph-gray-600); margin: 0; }
    .turno-card { margin-bottom: var(--ph-space-4); }
    .timer-display { display: flex; align-items: center; gap: var(--ph-space-2); margin: var(--ph-space-4) 0; }
    .timer-value { font-size: 2rem; font-weight: 700; font-variant-numeric: tabular-nums; }
    .cierre-actions { margin-bottom: var(--ph-space-4); }
    .cierre-card { margin-bottom: var(--ph-space-4); }
    .notas-field { width: 100%; max-width: 480px; display: block; padding-top: var(--ph-space-4); }
  `],
})
export class VigilanteTurnoComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly snackBar = inject(MatSnackBar);
  private readonly destroyRef = inject(DestroyRef);

  readonly turnoActivo = signal<TurnoVigilante | null>(null);
  readonly procesando = signal(true);
  readonly mostrarFormCierre = signal(false);
  readonly tiempoTranscurrido = signal('00:00:00');

  notasCierre = '';

  ngOnInit(): void {
    this.cargarTurnoActivo();
    const interval = setInterval(() => this.actualizarTimer(), 1000);
    this.destroyRef.onDestroy(() => clearInterval(interval));
  }

  private cargarTurnoActivo(): void {
    this.procesando.set(true);
    this.http.get<{ data: TurnoVigilante }>('/api/v1/turnos/activo')
      .pipe(map(r => r.data))
      .subscribe({
        next: t => { this.turnoActivo.set(t); this.procesando.set(false); },
        error: () => { this.turnoActivo.set(null); this.procesando.set(false); },
      });
  }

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
    this.http.post<{ data: TurnoVigilante }>('/api/v1/turnos', {})
      .pipe(map(r => r.data))
      .subscribe({
        next: t => {
          this.turnoActivo.set(t);
          this.procesando.set(false);
          this.snackBar.open('Turno de vigilancia iniciado', 'OK', { duration: 3000 });
        },
        error: (err) => {
          this.procesando.set(false);
          const msg = err?.error?.error ?? 'Error al abrir el turno';
          this.snackBar.open(msg, 'OK', { duration: 4000 });
        },
      });
  }

  cerrarTurno(): void {
    const turno = this.turnoActivo();
    if (!turno) return;
    this.procesando.set(true);
    this.mostrarFormCierre.set(false);
    this.http.patch<{ data: TurnoVigilante }>(`/api/v1/turnos/${turno.id}/cierre`, {
      notasCierre: this.notasCierre || null,
    }).subscribe({
      next: () => {
        this.turnoActivo.set(null);
        this.notasCierre = '';
        this.procesando.set(false);
        this.snackBar.open('Turno cerrado correctamente', 'OK', { duration: 3000 });
      },
      error: () => {
        this.procesando.set(false);
        this.snackBar.open('Error al cerrar el turno', 'OK', { duration: 4000 });
      },
    });
  }
}
