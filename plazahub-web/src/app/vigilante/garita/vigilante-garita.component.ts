import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { GaritaService, VisitaGaritaDto } from '../../admin/services/garita.service';

@Component({
  selector: 'app-vigilante-garita',
  standalone: true,
  imports: [CommonModule, MatIconModule, MatButtonModule, MatProgressSpinnerModule],
  template: `
    <div class="page-header">
      <h1 class="page-title">Visitas de hoy</h1>
      <span class="fecha-hoy">{{ fechaHoy | date:'EEEE dd/MM/yyyy':'':'es' }}</span>
      <button mat-icon-button (click)="cargar()" [disabled]="cargando()" title="Actualizar">
        @if (cargando()) { <mat-spinner diameter="20" /> }
        @else { <mat-icon>refresh</mat-icon> }
      </button>
    </div>

    @if (cargando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else if (visitas().length === 0) {
      <div class="empty-state">
        <mat-icon>event_available</mat-icon>
        <p>No hay visitas programadas para hoy.</p>
      </div>
    } @else {
      <div class="visitas-lista">
        @for (v of visitas(); track v.id) {
          <div class="visita-row">
            <div class="visita-hora">
              <mat-icon>schedule</mat-icon>
              <span>{{ v.horaInicio }} – {{ v.horaFin }}</span>
            </div>
            <div class="visita-info">
              <span class="visita-inquilino">{{ v.inquilinoNombre ?? 'Inquilino' }}</span>
              @if (v.nota) { <span class="visita-nota">{{ v.nota }}</span> }
            </div>
            <span class="badge-estado">{{ v.estado }}</span>
          </div>
        }
      </div>
    }
  `,
  styles: [`
    .page-header { display: flex; align-items: center; gap: var(--ph-space-3); margin-bottom: var(--ph-space-5); }
    .page-title { font-size: 1.5rem; font-weight: 700; margin: 0; flex: 1; }
    .fecha-hoy { font-size: 0.85rem; color: var(--ph-gray-500); text-transform: capitalize; }
    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-10); }
    .empty-state { display: flex; flex-direction: column; align-items: center; gap: var(--ph-space-3); padding: var(--ph-space-10); color: var(--ph-gray-500); mat-icon { font-size: 3rem; width: 3rem; height: 3rem; } }
    .visitas-lista { display: flex; flex-direction: column; gap: var(--ph-space-2); }
    .visita-row { display: flex; align-items: center; gap: var(--ph-space-4); background: white; border: 1px solid var(--ph-gray-200); border-radius: var(--ph-radius-md); padding: var(--ph-space-3) var(--ph-space-4); }
    .visita-hora { display: flex; align-items: center; gap: var(--ph-space-1); font-weight: 600; font-size: 0.9rem; color: var(--ph-primary); min-width: 130px; mat-icon { font-size: 18px; width: 18px; height: 18px; } }
    .visita-info { flex: 1; display: flex; flex-direction: column; gap: 2px; }
    .visita-inquilino { font-weight: 600; font-size: 0.9rem; }
    .visita-nota { font-size: 0.8rem; color: var(--ph-gray-500); font-style: italic; }
    .badge-estado { font-size: 0.7rem; padding: 2px 8px; border-radius: 12px; background: var(--ph-gray-100); color: var(--ph-gray-700); font-weight: 600; }
  `],
})
export class VigilanteGaritaComponent implements OnInit {
  private readonly garitaService = inject(GaritaService);

  readonly cargando = signal(true);
  readonly visitas = signal<VisitaGaritaDto[]>([]);
  readonly fechaHoy = new Date();

  ngOnInit() { this.cargar(); }

  cargar(): void {
    this.cargando.set(true);
    const hoy = new Date().toISOString().slice(0, 10);
    this.garitaService.getVisitas(hoy).subscribe({
      next: v => { this.visitas.set(v); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }
}
