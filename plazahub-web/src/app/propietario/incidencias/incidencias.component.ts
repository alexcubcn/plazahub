import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { IncidenciasPortalService, IncidenciaListItem } from '../services/incidencias-portal.service';
import { SkeletonCardComponent } from '../../shared/skeleton-card.component';

const URGENCIA_COLOR: Record<string, string> = {
  BAJA:    '#10b981',
  MEDIA:   '#f59e0b',
  ALTA:    '#ef4444',
  URGENTE: '#7c3aed',
};

const ESTADO_LABEL: Record<string, string> = {
  ABIERTA:     'Abierta',
  EN_PROGRESO: 'En progreso',
  RESUELTA:    'Resuelta',
  CERRADA:     'Cerrada',
};

@Component({
  selector: 'app-incidencias',
  standalone: true,
  imports: [CommonModule, RouterLink, DatePipe, MatButtonModule, MatIconModule, MatCardModule, SkeletonCardComponent],
  template: `
    <div class="section">
      <div class="header-row">
        <h1 class="page-title">Mis incidencias</h1>
        <a mat-flat-button color="primary" routerLink="nueva">
          <mat-icon>add</mat-icon> Nueva incidencia
        </a>
      </div>

      @if (cargando()) {
        <app-skeleton-card [count]="3" />
      } @else if (incidencias().length === 0) {
        <div class="empty-state">
          <mat-icon>report_problem</mat-icon>
          <p>No has registrado ninguna incidencia.</p>
          <a mat-stroked-button color="primary" routerLink="nueva">Crear primera incidencia</a>
        </div>
      } @else {
        <div class="list ph-list-animated">
          @for (inc of incidencias(); track inc.id) {
            <div class="incidencia-row ph-card-interactive">
              <div class="urgencia-bar" [style.background]="urgenciaColor(inc.urgencia)"></div>
              <div class="inc-content">
                <div class="inc-titulo">{{ inc.titulo }}</div>
                <div class="inc-meta">
                  <span class="categoria-chip">{{ inc.categoria }}</span>
                  <span class="urgencia-label" [style.color]="urgenciaColor(inc.urgencia)">{{ inc.urgencia }}</span>
                  <span>·</span>
                  <span>{{ inc.creadaEn | date:'dd/MM/yyyy' }}</span>
                  @if (inc.totalAdjuntos > 0) {
                    <span class="adjuntos"><mat-icon class="adj-icon">attach_file</mat-icon>{{ inc.totalAdjuntos }}</span>
                  }
                </div>
                @if (inc.motivoResolucion) {
                  <div class="resolucion-info">
                    <mat-icon class="res-icon">check_circle</mat-icon>
                    <span>{{ inc.motivoResolucion }}</span>
                    @if (inc.cerradoPorNombre) { <span class="res-por">— {{ inc.cerradoPorNombre }}</span> }
                    @if (inc.fechaResolucion) { <span class="res-fecha">{{ inc.fechaResolucion | date:'dd/MM/yyyy' }}</span> }
                  </div>
                }
              </div>
              <span class="estado-badge"
                [class.estado-abierta]="inc.estado === 'ABIERTA'"
                [class.estado-progreso]="inc.estado === 'EN_PROGRESO'"
                [class.estado-resuelta]="inc.estado === 'RESUELTA'"
                [class.estado-cerrada]="inc.estado === 'CERRADA'">
                {{ estadoLabel(inc.estado) }}
              </span>
            </div>
          }
        </div>
      }
    </div>
  `,
  styles: [`
    .header-row { display: flex; justify-content: space-between; align-items: center; margin-bottom: var(--ph-space-6); }
    .page-title { margin: 0; font-size: 1.5rem; font-weight: 700; }
    .loading { display: flex; justify-content: center; padding: var(--ph-space-10); }
    .empty-state { display: flex; flex-direction: column; align-items: center; gap: var(--ph-space-3); padding: var(--ph-space-10); color: var(--ph-gray-500); mat-icon { font-size: 3rem; width: 3rem; height: 3rem; } }
    .list { display: flex; flex-direction: column; border: 1px solid var(--ph-gray-200); border-radius: var(--ph-radius-md); overflow: hidden; }
    .incidencia-row { display: flex; align-items: center; border-bottom: 1px solid var(--ph-gray-100); background: white; &:last-child { border-bottom: none; } }
    .urgencia-bar { width: 4px; align-self: stretch; flex-shrink: 0; }
    .inc-content { flex: 1; padding: var(--ph-space-3) var(--ph-space-4); }
    .inc-titulo { font-weight: 600; font-size: 0.95rem; margin-bottom: 4px; }
    .inc-meta { display: flex; align-items: center; gap: var(--ph-space-2); font-size: 0.82rem; color: var(--ph-gray-600); flex-wrap: wrap; }
    .categoria-chip { background: var(--ph-gray-100); padding: 2px 8px; border-radius: 4px; }
    .urgencia-label { font-weight: 700; font-size: 0.78rem; }
    .adjuntos { display: flex; align-items: center; gap: 2px; }
    .adj-icon { font-size: 0.85rem; width: 0.85rem; height: 0.85rem; }
    .estado-badge { margin-right: var(--ph-space-4); padding: 3px 10px; border-radius: 999px; font-size: 0.78rem; font-weight: 700; white-space: nowrap; }
    .estado-abierta { background: #fef3c7; color: #92400e; }
    .estado-progreso { background: #dbeafe; color: #1e40af; }
    .estado-resuelta { background: #d1fae5; color: #065f46; }
    .estado-cerrada { background: var(--ph-gray-100); color: var(--ph-gray-600); }
    .resolucion-info { display: flex; align-items: center; gap: var(--ph-space-1); font-size: 0.8rem; color: var(--ph-gray-600); margin-top: 4px; flex-wrap: wrap; }
    .res-icon { font-size: 0.9rem; width: 0.9rem; height: 0.9rem; color: #10b981; }
    .res-por { font-style: italic; }
    .res-fecha { color: var(--ph-gray-400); margin-left: var(--ph-space-1); }
  `],
})
export class IncidenciasComponent implements OnInit {
  private readonly service = inject(IncidenciasPortalService);
  readonly cargando = signal(true);
  readonly incidencias = signal<IncidenciaListItem[]>([]);

  ngOnInit() {
    this.service.getMisIncidencias().subscribe({
      next: i => { this.incidencias.set(i); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }

  urgenciaColor(u: string) { return URGENCIA_COLOR[u] ?? '#6b7280'; }
  estadoLabel(e: string) { return ESTADO_LABEL[e] ?? e; }
}
