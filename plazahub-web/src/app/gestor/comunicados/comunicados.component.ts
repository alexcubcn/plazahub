import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { AppSpinnerComponent } from '../../shared/app-spinner.component';
import { ComunidadService, Comunicado, ComunicadoDetalle } from '../../propietario/services/comunidad.service';

@Component({
  selector: 'app-comunicados-gestor',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatChipsModule, MatIconModule, MatButtonModule, AppSpinnerComponent],
  template: `
    <h1 class="page-title">Comunicados</h1>

    @if (cargando()) {
      <div class="spinner-wrap"><app-spinner diameter="40" /></div>
    } @else if (comunicados().length === 0) {
      <p class="empty-state">No hay comunicados publicados.</p>
    } @else {
      <div class="comunicados-list">
        @for (com of comunicados(); track com.id) {
          <mat-card class="com-card" [class.expanded]="expandido() === com.id">
            <mat-card-content>
              <div class="com-header" (click)="toggleDetalle(com)">
                <mat-icon class="com-icon">campaign</mat-icon>
                <div class="com-info">
                  <span class="com-titulo">{{ com.titulo }}</span>
                  <span class="com-meta">
                    {{ com.tipo }} · {{ com.publicadoEn | date:'dd/MM/yyyy' }}
                  </span>
                </div>
                <mat-chip class="tipo-chip">{{ com.destinatarios }}</mat-chip>
                <mat-icon class="expand-icon">
                  {{ expandido() === com.id ? 'expand_less' : 'expand_more' }}
                </mat-icon>
              </div>

              @if (expandido() === com.id) {
                <div class="com-body">
                  @if (cargandoDetalle()) {
                    <div class="spinner-sm"><app-spinner diameter="24" /></div>
                  } @else if (detalle()) {
                    <div class="com-cuerpo">{{ detalle()!.cuerpo }}</div>
                  }
                </div>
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

    .comunicados-list { display: flex; flex-direction: column; gap: var(--ph-space-3); }

    .com-card mat-card-content { padding: var(--ph-space-4); }

    .com-header {
      display: flex; align-items: center; gap: var(--ph-space-3);
      cursor: pointer; user-select: none;
    }
    .com-header:hover .expand-icon { color: var(--ph-primary); }
    .com-icon { color: var(--ph-primary); }
    .com-info { display: flex; flex-direction: column; flex: 1; gap: 2px; }
    .com-titulo { font-weight: 600; font-size: 1rem; }
    .com-meta { font-size: 0.8rem; color: var(--ph-gray-500); }
    .expand-icon { color: var(--ph-gray-400); transition: color 150ms; }

    .tipo-chip { --mdc-chip-label-text-color: var(--ph-primary); background: color-mix(in srgb, var(--ph-primary) 10%, white) !important; }

    .com-body {
      margin-top: var(--ph-space-3);
      padding-top: var(--ph-space-3);
      border-top: 1px solid var(--ph-gray-100);
    }
    .spinner-sm { display: flex; padding: var(--ph-space-2); }
    .com-cuerpo {
      white-space: pre-wrap;
      font-size: 0.9rem;
      color: var(--ph-text-primary);
      line-height: 1.6;
    }
  `],
})
export class ComunicadosGestorComponent implements OnInit {
  private readonly comunidadService = inject(ComunidadService);
  readonly cargando = signal(true);
  readonly comunicados = signal<Comunicado[]>([]);
  readonly expandido = signal<string | null>(null);
  readonly cargandoDetalle = signal(false);
  readonly detalle = signal<ComunicadoDetalle | null>(null);

  ngOnInit(): void {
    this.comunidadService.getComunicados().subscribe({
      next: data => { this.comunicados.set(data); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }

  toggleDetalle(com: Comunicado): void {
    if (this.expandido() === com.id) {
      this.expandido.set(null);
      this.detalle.set(null);
      return;
    }
    this.expandido.set(com.id);
    this.detalle.set(null);
    this.cargandoDetalle.set(true);
    this.comunidadService.getComunicado(com.id).subscribe({
      next: d => { this.detalle.set(d); this.cargandoDetalle.set(false); },
      error: () => this.cargandoDetalle.set(false),
    });
  }
}
