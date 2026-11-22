import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ComunidadService, Comunicado } from '../../propietario/services/comunidad.service';

@Component({
  selector: 'app-vigilante-comunicados',
  standalone: true,
  imports: [CommonModule, DatePipe, MatListModule, MatIconModule, MatProgressSpinnerModule],
  template: `
    <h1 class="page-title">Comunicados</h1>

    @if (cargando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else if (comunicados().length === 0) {
      <div class="empty-state">
        <mat-icon>campaign</mat-icon>
        <p>No hay comunicados publicados.</p>
      </div>
    } @else {
      <mat-list class="comunicados-list">
        @for (c of comunicados(); track c.id) {
          <mat-list-item class="comunicado-item">
            <mat-icon matListItemIcon>campaign</mat-icon>
            <span matListItemTitle>{{ c.titulo }}</span>
            <span matListItemLine>{{ c.tipo }} · {{ c.publicadoEn | date:'dd/MM/yyyy' }}</span>
          </mat-list-item>
        }
      </mat-list>
    }
  `,
  styles: [`
    .page-title { margin: 0 0 var(--ph-space-6); font-size: 1.5rem; font-weight: 700; }
    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-10); }
    .empty-state { display: flex; flex-direction: column; align-items: center; gap: var(--ph-space-3); padding: var(--ph-space-10); color: var(--ph-gray-500); mat-icon { font-size: 3rem; width: 3rem; height: 3rem; } }
    .comunicados-list { border: 1px solid var(--ph-gray-200); border-radius: var(--ph-radius-md); }
    .comunicado-item { border-bottom: 1px solid var(--ph-gray-100); &:last-child { border-bottom: none; } }
  `],
})
export class VigilanteComunicadosComponent implements OnInit {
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
