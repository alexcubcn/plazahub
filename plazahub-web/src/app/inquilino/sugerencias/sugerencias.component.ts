import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { IncidenciasPortalService, SugerenciaListItem } from '../../propietario/services/incidencias-portal.service';

const ESTADO_CONFIG: Record<string, { label: string; color: string }> = {
  RECIBIDA:    { label: 'Recibida',    color: '#3b82f6' },
  EN_REVISION: { label: 'En revisión', color: '#f59e0b' },
  RESUELTA:    { label: 'Resuelta',    color: '#10b981' },
  ARCHIVADA:   { label: 'Archivada',   color: '#6b7280' },
};

@Component({
  selector: 'app-sugerencias-inquilino',
  standalone: true,
  imports: [CommonModule, RouterLink, DatePipe, MatButtonModule, MatIconModule, MatProgressSpinnerModule],
  template: `
    <div class="section">
      <div class="header-row">
        <h1 class="page-title">Mis sugerencias y quejas</h1>
        <a mat-flat-button color="primary" routerLink="nueva">
          <mat-icon>add</mat-icon> Nueva sugerencia
        </a>
      </div>

      @if (cargando()) {
        <div class="loading"><mat-spinner diameter="40" /></div>
      } @else if (items().length === 0) {
        <div class="empty-state">
          <mat-icon>feedback</mat-icon>
          <p>Aún no has enviado ninguna sugerencia ni queja.</p>
          <a mat-stroked-button color="primary" routerLink="nueva">Enviar primera sugerencia</a>
        </div>
      } @else {
        <div class="list">
          @for (item of items(); track item.id) {
            <div class="item-row">
              <div class="tipo-icon-wrap" [class.es-queja]="item.tipo === 'QUEJA'">
                <mat-icon>{{ item.tipo === 'QUEJA' ? 'thumb_down' : 'lightbulb' }}</mat-icon>
              </div>
              <div class="item-content">
                <div class="item-tipo">{{ item.tipo === 'QUEJA' ? 'Queja' : 'Sugerencia' }}</div>
                <div class="item-fecha">{{ item.creadaEn | date:'dd/MM/yyyy' }}
                  @if (item.anonima) { <span class="anonimo-badge">Anónima</span> }
                </div>
              </div>
              <span class="estado-badge"
                [style.background]="estadoConfig(item.estado).color + '22'"
                [style.color]="estadoConfig(item.estado).color">
                {{ estadoConfig(item.estado).label }}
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
    .item-row { display: flex; align-items: center; gap: var(--ph-space-3); padding: var(--ph-space-3) var(--ph-space-4); border-bottom: 1px solid var(--ph-gray-100); background: white; &:last-child { border-bottom: none; } }
    .tipo-icon-wrap { width: 40px; height: 40px; border-radius: 50%; background: #dbeafe; display: flex; align-items: center; justify-content: center; color: #1e40af; flex-shrink: 0; &.es-queja { background: #fee2e2; color: #991b1b; } }
    .item-content { flex: 1; }
    .item-tipo { font-weight: 600; font-size: 0.9rem; }
    .item-fecha { font-size: 0.82rem; color: var(--ph-gray-500); display: flex; align-items: center; gap: var(--ph-space-2); margin-top: 2px; }
    .anonimo-badge { background: var(--ph-gray-100); color: var(--ph-gray-600); padding: 1px 6px; border-radius: 4px; font-size: 0.75rem; }
    .estado-badge { padding: 3px 10px; border-radius: 999px; font-size: 0.78rem; font-weight: 700; white-space: nowrap; }
  `],
})
export class SugerenciasInquilinoComponent implements OnInit {
  private readonly service = inject(IncidenciasPortalService);
  readonly cargando = signal(true);
  readonly items = signal<SugerenciaListItem[]>([]);

  ngOnInit() {
    this.service.getMisSugerencias().subscribe({
      next: s => { this.items.set(s); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }

  estadoConfig(estado: string) { return ESTADO_CONFIG[estado] ?? { label: estado, color: '#6b7280' }; }
}
