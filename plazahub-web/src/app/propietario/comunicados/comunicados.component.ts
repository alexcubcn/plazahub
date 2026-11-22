import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatBadgeModule } from '@angular/material/badge';
import { ComunidadService, Comunicado } from '../services/comunidad.service';

@Component({
  selector: 'app-comunicados',
  standalone: true,
  imports: [CommonModule, RouterLink, DatePipe, MatListModule, MatIconModule, MatProgressSpinnerModule, MatBadgeModule],
  template: `
    <div class="section">
      <h1 class="page-title">Comunicados</h1>

      @if (cargando()) {
        <div class="loading"><mat-spinner diameter="40" /></div>
      } @else if (comunicados().length === 0) {
        <div class="empty-state">
          <mat-icon>campaign</mat-icon>
          <p>No hay comunicados publicados.</p>
        </div>
      } @else {
        <mat-list class="comunicados-list">
          @for (c of comunicados(); track c.id) {
            <a mat-list-item [routerLink]="c.id" class="comunicado-item ph-card-interactive" [class.no-leido]="!c.leido">
              <mat-icon matListItemIcon [class.unread-icon]="!c.leido">
                {{ c.leido ? 'mark_email_read' : 'mark_email_unread' }}
              </mat-icon>
              <span matListItemTitle [class.unread-title]="!c.leido">{{ c.titulo }}</span>
              <span matListItemLine>{{ c.tipo }} · {{ c.publicadoEn | date:'dd/MM/yyyy' }}</span>
              @if (!c.leido) {
                <span class="unread-dot"></span>
              }
            </a>
          }
        </mat-list>
      }
    </div>
  `,
  styles: [`
    .page-title { margin: 0 0 var(--ph-space-6); font-size: 1.5rem; font-weight: 700; }
    .loading { display: flex; justify-content: center; padding: var(--ph-space-10); }
    .empty-state { display: flex; flex-direction: column; align-items: center; gap: var(--ph-space-3); padding: var(--ph-space-10); color: var(--ph-gray-500); mat-icon { font-size: 3rem; width: 3rem; height: 3rem; } }
    .comunicados-list { border: 1px solid var(--ph-gray-200); border-radius: var(--ph-radius-md); }
    .comunicado-item { position: relative; border-bottom: 1px solid var(--ph-gray-100); text-decoration: none; &:last-child { border-bottom: none; } }
    .no-leido { background: color-mix(in srgb, var(--ph-primary) 4%, white); }
    .unread-icon { color: var(--ph-primary) !important; }
    .unread-title { font-weight: 700 !important; }
    .unread-dot { position: absolute; right: 16px; top: 50%; transform: translateY(-50%); width: 8px; height: 8px; border-radius: 50%; background: var(--ph-primary); }
  `],
})
export class ComunicadosComponent implements OnInit {
  private readonly service = inject(ComunidadService);
  readonly cargando = signal(true);
  readonly comunicados = signal<Comunicado[]>([]);

  ngOnInit() {
    this.service.getComunicados().subscribe({
      next: c => { this.comunicados.set(c); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }
}
