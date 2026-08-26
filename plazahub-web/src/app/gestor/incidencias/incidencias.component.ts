import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { IncidenciasPortalService, IncidenciaListItem } from '../../propietario/services/incidencias-portal.service';

const URGENCIA_ORDER: Record<string, number> = { ALTA: 0, MEDIA: 1, BAJA: 2 };

@Component({
  selector: 'app-incidencias-gestor',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    MatCardModule,
    MatButtonModule,
    MatChipsModule,
    MatIconModule,
    MatProgressSpinnerModule,
  ],
  template: `
    <div class="page-header">
      <h1 class="page-title">Incidencias</h1>
      <a mat-raised-button color="primary" routerLink="/gestor/incidencias/nueva">
        <mat-icon>add</mat-icon> Nueva incidencia
      </a>
    </div>

    @if (cargando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else if (incidencias().length === 0) {
      <p class="empty-state">No hay incidencias registradas.</p>
    } @else {
      <div class="incidencias-list">
        @for (inc of incidencias(); track inc.id) {
          <mat-card class="inc-card">
            <mat-card-content>
              <div class="inc-header">
                <div class="inc-info">
                  <span class="inc-titulo">{{ inc.titulo }}</span>
                  <span class="inc-meta">{{ inc.categoria }} · {{ inc.creadaEn | date:'dd/MM/yyyy' }}</span>
                </div>
                <div class="inc-chips">
                  <mat-chip [class]="'urgencia-' + inc.urgencia.toLowerCase()">
                    {{ inc.urgencia }}
                  </mat-chip>
                  <mat-chip class="estado-chip">{{ inc.estado }}</mat-chip>
                </div>
              </div>
            </mat-card-content>
          </mat-card>
        }
      </div>
    }
  `,
  styles: [`
    .page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: var(--ph-space-6); }
    .page-title { font-size: 1.5rem; font-weight: 700; margin: 0; }
    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-8); }
    .empty-state { color: var(--ph-gray-500); }

    .incidencias-list { display: flex; flex-direction: column; gap: var(--ph-space-3); }

    .inc-card mat-card-content { padding: var(--ph-space-4); }

    .inc-header { display: flex; justify-content: space-between; align-items: flex-start; gap: var(--ph-space-3); }
    .inc-info { display: flex; flex-direction: column; gap: 4px; }
    .inc-titulo { font-weight: 600; font-size: 1rem; }
    .inc-meta { font-size: 0.8rem; color: var(--ph-gray-500); }
    .inc-chips { display: flex; gap: var(--ph-space-2); flex-wrap: wrap; }

    .urgencia-alta { --mdc-chip-label-text-color: #dc2626; background: #fee2e2 !important; }
    .urgencia-media { --mdc-chip-label-text-color: #b45309; background: #fef3c7 !important; }
    .urgencia-baja { --mdc-chip-label-text-color: #16a34a; background: #dcfce7 !important; }
    .estado-chip { --mdc-chip-label-text-color: var(--ph-gray-600); background: var(--ph-gray-100) !important; }
  `],
})
export class IncidenciasGestorComponent implements OnInit {
  private readonly incidenciasService = inject(IncidenciasPortalService);
  readonly cargando = signal(true);
  readonly incidencias = signal<IncidenciaListItem[]>([]);

  ngOnInit(): void {
    this.incidenciasService.getMisIncidencias().subscribe({
      next: data => {
        const sorted = [...data].sort((a, b) =>
          (URGENCIA_ORDER[a.urgencia] ?? 9) - (URGENCIA_ORDER[b.urgencia] ?? 9)
        );
        this.incidencias.set(sorted);
        this.cargando.set(false);
      },
      error: () => this.cargando.set(false),
    });
  }
}
