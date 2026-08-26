import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { GestorService, TurnoGestor } from '../services/gestor.service';

function duracionTurno(inicio: string, fin?: string): string {
  const ms = new Date(fin ?? Date.now()).getTime() - new Date(inicio).getTime();
  const h = Math.floor(ms / 3600000);
  const m = Math.floor((ms % 3600000) / 60000);
  return `${h}h ${m}m`;
}

@Component({
  selector: 'app-historial-turnos',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatIconModule, MatProgressSpinnerModule],
  template: `
    <h1 class="page-title">Historial de turnos</h1>

    @if (cargando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else if (turnos().length === 0) {
      <p class="empty-state">No hay turnos cerrados aún.</p>
    } @else {
      <div class="turnos-list">
        @for (turno of turnos(); track turno.id) {
          <mat-card class="turno-item">
            <mat-card-content>
              <div class="turno-header">
                <mat-icon class="turno-icon">history</mat-icon>
                <div class="turno-fechas">
                  <span class="turno-fecha">{{ turno.fechaInicio | date:'dd/MM/yyyy HH:mm' }}</span>
                  <span class="turno-duracion">{{ duracion(turno) }}</span>
                </div>
              </div>
              <div class="turno-economia">
                <div class="eco-item">
                  <span class="eco-label">Efectivo cobrado</span>
                  <span class="eco-valor">{{ (turno.efectivoCobrado ?? 0) | currency:'EUR':'symbol':'1.2-2' }}</span>
                </div>
                <div class="eco-item">
                  <span class="eco-label">Entregado a propietarios</span>
                  <span class="eco-valor">{{ (turno.efectivoEntregadoPropietarios ?? 0) | currency:'EUR':'symbol':'1.2-2' }}</span>
                </div>
                <div class="eco-item highlight">
                  <span class="eco-label">Saldo en caja</span>
                  <span class="eco-valor">{{ (turno.efectivoEnCajaCierre ?? 0) | currency:'EUR':'symbol':'1.2-2' }}</span>
                </div>
              </div>
              @if (turno.notasCierre) {
                <p class="turno-notas">{{ turno.notasCierre }}</p>
              }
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

    .turnos-list { display: flex; flex-direction: column; gap: var(--ph-space-3); }

    .turno-item mat-card-content { padding: var(--ph-space-4); }

    .turno-header {
      display: flex; align-items: center; gap: var(--ph-space-3);
      margin-bottom: var(--ph-space-3);
    }
    .turno-icon { color: var(--ph-primary); }
    .turno-fechas { display: flex; flex-direction: column; }
    .turno-fecha { font-weight: 600; }
    .turno-duracion { font-size: 0.8rem; color: var(--ph-gray-500); }

    .turno-economia {
      display: grid; grid-template-columns: repeat(auto-fill, minmax(180px, 1fr));
      gap: var(--ph-space-3);
    }
    .eco-item { display: flex; flex-direction: column; gap: 2px; }
    .eco-label { font-size: 0.75rem; color: var(--ph-gray-500); text-transform: uppercase; }
    .eco-valor { font-size: 1rem; font-weight: 600; }
    .eco-item.highlight .eco-valor { color: var(--ph-primary); font-size: 1.1rem; }

    .turno-notas {
      margin-top: var(--ph-space-3); font-size: 0.875rem;
      color: var(--ph-gray-600); font-style: italic;
      border-top: 1px solid var(--ph-gray-200); padding-top: var(--ph-space-2);
    }
  `],
})
export class HistorialTurnosComponent implements OnInit {
  private readonly gestorService = inject(GestorService);
  readonly cargando = signal(true);
  readonly turnos = signal<TurnoGestor[]>([]);

  ngOnInit(): void {
    this.gestorService.getHistorialTurnos().subscribe({
      next: data => { this.turnos.set(data); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }

  duracion(turno: TurnoGestor): string {
    return duracionTurno(turno.fechaInicio, turno.fechaFin);
  }
}
