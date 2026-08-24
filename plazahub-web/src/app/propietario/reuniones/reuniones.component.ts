import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule, formatDate } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar } from '@angular/material/snack-bar';
import { ComunidadService, Reunion } from '../services/comunidad.service';

const ASISTENCIA_CONFIG: Record<string, { label: string; color: string }> = {
  PENDIENTE:   { label: 'Pendiente',  color: '#f59e0b' },
  CONFIRMADA:  { label: 'Confirmada', color: '#10b981' },
  RECHAZADA:   { label: 'Rechazada',  color: '#ef4444' },
};

@Component({
  selector: 'app-reuniones',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatButtonModule, MatIconModule, MatProgressSpinnerModule],
  template: `
    <div class="section">
      <h1 class="page-title">Reuniones</h1>

      @if (cargando()) {
        <div class="loading"><mat-spinner diameter="40" /></div>
      } @else if (reuniones().length === 0) {
        <div class="empty-state">
          <mat-icon>groups</mat-icon>
          <p>No hay reuniones convocadas.</p>
        </div>
      } @else {
        <div class="reuniones-list">
          @for (r of reuniones(); track r.id) {
            <mat-card class="reunion-card">
              <mat-card-content>
                <div class="reunion-header">
                  <div>
                    <div class="reunion-titulo">{{ r.titulo }}</div>
                    <div class="reunion-fecha">
                      <mat-icon class="meta-icon">calendar_today</mat-icon>
                      {{ formatFecha(r.fechaHora) }}
                    </div>
                    <div class="reunion-lugar">
                      <mat-icon class="meta-icon">location_on</mat-icon>
                      {{ r.lugar }} · {{ r.modalidad }}
                    </div>
                  </div>
                  <span class="asistencia-badge"
                    [style.color]="asistenciaConfig(r.miAsistencia).color"
                    [style.background]="asistenciaConfig(r.miAsistencia).color + '22'">
                    {{ asistenciaConfig(r.miAsistencia).label }}
                  </span>
                </div>

                @if (r.estado === 'CONVOCADA') {
                  <div class="rsvp-actions">
                    <button mat-stroked-button color="primary"
                      [disabled]="r.miAsistencia === 'CONFIRMADA'"
                      (click)="confirmar(r, 'CONFIRMADA')">
                      <mat-icon>check</mat-icon> Confirmar
                    </button>
                    <button mat-stroked-button color="warn"
                      [disabled]="r.miAsistencia === 'RECHAZADA'"
                      (click)="confirmar(r, 'RECHAZADA')">
                      <mat-icon>close</mat-icon> No asistiré
                    </button>
                  </div>
                }

                @if (r.acta) {
                  <div class="acta">
                    <strong>Acta:</strong> {{ r.acta }}
                  </div>
                }
              </mat-card-content>
            </mat-card>
          }
        </div>
      }
    </div>
  `,
  styles: [`
    .page-title { margin: 0 0 var(--ph-space-6); font-size: 1.5rem; font-weight: 700; }
    .loading { display: flex; justify-content: center; padding: var(--ph-space-10); }
    .empty-state { display: flex; flex-direction: column; align-items: center; gap: var(--ph-space-3); padding: var(--ph-space-10); color: var(--ph-gray-500); mat-icon { font-size: 3rem; width: 3rem; height: 3rem; } }
    .reuniones-list { display: flex; flex-direction: column; gap: var(--ph-space-4); }
    .reunion-card mat-card-content { padding: var(--ph-space-4) !important; }
    .reunion-header { display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: var(--ph-space-3); }
    .reunion-titulo { font-weight: 700; font-size: 1rem; margin-bottom: var(--ph-space-1); }
    .reunion-fecha, .reunion-lugar { display: flex; align-items: center; gap: 4px; font-size: 0.85rem; color: var(--ph-gray-600); margin-top: 4px; }
    .meta-icon { font-size: 0.9rem; width: 0.9rem; height: 0.9rem; }
    .asistencia-badge { padding: 4px 12px; border-radius: 999px; font-size: 0.8rem; font-weight: 600; white-space: nowrap; }
    .rsvp-actions { display: flex; gap: var(--ph-space-2); margin-top: var(--ph-space-3); }
    .acta { margin-top: var(--ph-space-3); padding: var(--ph-space-3); background: var(--ph-gray-50); border-radius: var(--ph-radius-sm); font-size: 0.9rem; }
  `],
})
export class ReunionesComponent implements OnInit {
  private readonly service = inject(ComunidadService);
  private readonly snack = inject(MatSnackBar);
  readonly cargando = signal(true);
  readonly reuniones = signal<Reunion[]>([]);

  ngOnInit() {
    this.service.getReuniones().subscribe({
      next: r => { this.reuniones.set(r); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }

  formatFecha(fecha: string) {
    return formatDate(fecha, "EEEE dd/MM/yyyy 'a las' HH:mm", 'es');
  }

  asistenciaConfig(estado: string) {
    return ASISTENCIA_CONFIG[estado] ?? { label: estado, color: '#6b7280' };
  }

  confirmar(reunion: Reunion, estado: string) {
    this.service.confirmarAsistencia(reunion.id, estado).subscribe({
      next: () => {
        this.reuniones.update(list =>
          list.map(r => r.id === reunion.id ? { ...r, miAsistencia: estado } : r)
        );
        this.snack.open(estado === 'CONFIRMADA' ? 'Asistencia confirmada' : 'Asistencia rechazada', 'OK', { duration: 3000 });
      },
      error: () => this.snack.open('Error al actualizar asistencia', 'OK', { duration: 3000 }),
    });
  }
}
