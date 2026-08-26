import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { GestorService, PlazaDelegada } from '../services/gestor.service';

const ESTADO_LABELS: Record<string, string> = {
  DISPONIBLE: 'Disponible',
  EN_VENTA: 'En venta',
  ALQUILADA: 'Alquilada',
  USO_PROPIO: 'Uso propio',
  OCUPADA_FLEX: 'Flex activa',
  MANTENIMIENTO: 'Mantenimiento',
};

@Component({
  selector: 'app-plazas-delegadas',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatChipsModule, MatIconModule, MatProgressSpinnerModule],
  template: `
    <h1 class="page-title">Plazas delegadas</h1>

    @if (cargando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else if (plazas().length === 0) {
      <p class="empty-state">No tienes plazas delegadas asignadas.</p>
    } @else {
      <div class="plazas-grid">
        @for (plaza of plazas(); track plaza.id) {
          <mat-card class="plaza-card">
            <mat-card-content>
              <div class="plaza-header">
                <span class="plaza-numero">{{ plaza.numeroPlaza }}</span>
                <mat-chip [class]="'estado-' + plaza.estado.toLowerCase()">
                  {{ estadoLabel(plaza.estado) }}
                </mat-chip>
              </div>
              <div class="plaza-info">
                <div class="info-row">
                  <mat-icon>person</mat-icon>
                  <span>{{ plaza.nombrePropietario }}</span>
                </div>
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

    .plazas-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(240px, 1fr));
      gap: var(--ph-space-4);
    }

    .plaza-card mat-card-content { padding: var(--ph-space-4); }

    .plaza-header {
      display: flex; justify-content: space-between; align-items: center;
      margin-bottom: var(--ph-space-3);
    }
    .plaza-numero { font-size: 1.25rem; font-weight: 700; color: var(--ph-text-primary); }

    .plaza-info { display: flex; flex-direction: column; gap: var(--ph-space-2); }
    .info-row { display: flex; align-items: center; gap: var(--ph-space-2); font-size: 0.875rem; color: var(--ph-gray-600); }
    .info-row mat-icon { font-size: 1rem; }

    .estado-disponible { --mdc-chip-label-text-color: #16a34a; background: #dcfce7 !important; }
    .estado-alquilada { --mdc-chip-label-text-color: #1d4ed8; background: #dbeafe !important; }
    .estado-en_venta { --mdc-chip-label-text-color: #b45309; background: #fef3c7 !important; }
    .estado-mantenimiento { --mdc-chip-label-text-color: #dc2626; background: #fee2e2 !important; }
    .estado-uso_propio, .estado-ocupada_flex { --mdc-chip-label-text-color: #6b21a8; background: #f3e8ff !important; }
  `],
})
export class PlazasDelegadasComponent implements OnInit {
  private readonly gestorService = inject(GestorService);
  readonly cargando = signal(true);
  readonly plazas = signal<PlazaDelegada[]>([]);

  ngOnInit(): void {
    this.gestorService.getPlazasDelegadas().subscribe({
      next: data => { this.plazas.set(data); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }

  estadoLabel(estado: string): string {
    return ESTADO_LABELS[estado] ?? estado;
  }
}
