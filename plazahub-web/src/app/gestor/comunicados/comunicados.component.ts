import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ComunidadService, Comunicado } from '../../propietario/services/comunidad.service';

@Component({
  selector: 'app-comunicados-gestor',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatChipsModule, MatIconModule, MatProgressSpinnerModule],
  template: `
    <h1 class="page-title">Comunicados</h1>

    @if (cargando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else if (comunicados().length === 0) {
      <p class="empty-state">No hay comunicados publicados.</p>
    } @else {
      <div class="comunicados-list">
        @for (com of comunicados(); track com.id) {
          <mat-card class="com-card">
            <mat-card-content>
              <div class="com-header">
                <mat-icon class="com-icon">campaign</mat-icon>
                <div class="com-info">
                  <span class="com-titulo">{{ com.titulo }}</span>
                  <span class="com-meta">
                    {{ com.tipo }} · {{ com.publicadoEn | date:'dd/MM/yyyy' }}
                  </span>
                </div>
                <mat-chip class="tipo-chip">{{ com.destinatarios }}</mat-chip>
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

    .comunicados-list { display: flex; flex-direction: column; gap: var(--ph-space-3); }

    .com-card mat-card-content { padding: var(--ph-space-4); }

    .com-header {
      display: flex; align-items: center; gap: var(--ph-space-3);
    }
    .com-icon { color: var(--ph-primary); }
    .com-info { display: flex; flex-direction: column; flex: 1; gap: 2px; }
    .com-titulo { font-weight: 600; font-size: 1rem; }
    .com-meta { font-size: 0.8rem; color: var(--ph-gray-500); }

    .tipo-chip { --mdc-chip-label-text-color: var(--ph-primary); background: color-mix(in srgb, var(--ph-primary) 10%, white) !important; }
  `],
})
export class ComunicadosGestorComponent implements OnInit {
  private readonly comunidadService = inject(ComunidadService);
  readonly cargando = signal(true);
  readonly comunicados = signal<Comunicado[]>([]);

  ngOnInit(): void {
    this.comunidadService.getComunicados().subscribe({
      next: data => { this.comunicados.set(data); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }
}
