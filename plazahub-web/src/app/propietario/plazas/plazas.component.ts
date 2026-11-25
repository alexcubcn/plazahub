import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { AppSpinnerComponent } from '../../shared/app-spinner.component';
import { MatSnackBar } from '@angular/material/snack-bar';
import { StatusBadgeComponent } from '../../shared/status-badge.component';
import { SpotFotosComponent } from '../../shared/spot-fotos.component';
import { PropietarioApiService, PlazaPropia } from '../services/propietario-api.service';

@Component({
  selector: 'app-plazas-propietario',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatIconModule, MatButtonModule, MatSlideToggleModule, AppSpinnerComponent, StatusBadgeComponent, SpotFotosComponent],
  template: `
    <div class="section">
      <h1 class="page-title">Mis plazas</h1>

      @if (cargando()) {
        <div class="loading"><app-spinner diameter="40" /></div>
      } @else if (plazas().length === 0) {
        <div class="empty-state">
          <mat-icon>local_parking</mat-icon>
          <p>No tienes plazas asignadas aún.</p>
        </div>
      } @else {
        <div class="plazas-grid">
          @for (plaza of plazas(); track plaza.id) {
            <mat-card class="plaza-card">
              <mat-card-header>
                <mat-card-title>Plaza {{ plaza.numeroPlaza }}</mat-card-title>
                @if (plaza.planta != null) {
                  <mat-card-subtitle>Planta {{ plaza.planta }}</mat-card-subtitle>
                }
              </mat-card-header>
              <mat-card-content>
                <div class="plaza-row">
                  <span class="plaza-label">Estado</span>
                  <app-status-badge [estado]="plaza.estado" />
                </div>
                @if (plaza.largoCm && plaza.anchoCm) {
                  <div class="plaza-row">
                    <span class="plaza-label">Dimensiones</span>
                    <span>{{ plaza.largoCm / 100 | number:'1.1-1' }}m × {{ plaza.anchoCm / 100 | number:'1.1-1' }}m</span>
                  </div>
                }
                @if (plaza.tiposVehiculo?.length) {
                  <div class="plaza-row">
                    <span class="plaza-label">Vehículos</span>
                    <span>{{ plaza.tiposVehiculo.join(', ') }}</span>
                  </div>
                }
                <div class="plaza-row delegacion-row">
                  <span class="plaza-label">Delegada a gestor</span>
                  <mat-slide-toggle
                    [checked]="plaza.delegadaAGestor"
                    (change)="toggleDelegacion(plaza, $event.checked)"
                    color="primary" />
                </div>
                <div class="fotos-toggle-row">
                  <button mat-stroked-button class="btn-fotos"
                          (click)="toggleFotos(plaza.id)">
                    <mat-icon>photo_library</mat-icon>
                    {{ fotosExpandida() === plaza.id ? 'Ocultar fotos' : 'Fotos de la plaza' }}
                  </button>
                </div>
                @if (fotosExpandida() === plaza.id) {
                  <div class="fotos-panel">
                    <app-spot-fotos [spotId]="plaza.id" />
                  </div>
                }
              </mat-card-content>
            </mat-card>
          }
        </div>
      }
    </div>
  `,
  styles: [`
    .page-title { margin: 0 0 var(--ph-space-6); font-size: 1.5rem; font-weight: 700; }
    .loading { display: flex; justify-content: center; padding: var(--ph-space-10); }

    .empty-state {
      display: flex; flex-direction: column; align-items: center;
      gap: var(--ph-space-3); padding: var(--ph-space-10);
      color: var(--ph-gray-500);
      mat-icon { font-size: 3rem; width: 3rem; height: 3rem; }
    }

    .plazas-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
      gap: var(--ph-space-4);
    }

    .plaza-card mat-card-content { padding-top: var(--ph-space-3) !important; }

    .plaza-row {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: var(--ph-space-2) 0;
      border-bottom: 1px solid var(--ph-gray-100);
      font-size: 0.9rem;
      &:last-child { border-bottom: none; }
    }

    .plaza-label { color: var(--ph-gray-600); }
    .delegacion-row { margin-top: var(--ph-space-2); }
    .fotos-toggle-row { padding-top: var(--ph-space-3); }
    .btn-fotos { width: 100%; justify-content: flex-start; gap: var(--ph-space-1); font-size: 0.82rem; }
    .fotos-panel { margin-top: var(--ph-space-4); padding-top: var(--ph-space-4); border-top: 1px solid var(--ph-gray-100); }
  `],
})
export class PlazasPropietarioComponent implements OnInit {
  private readonly service = inject(PropietarioApiService);
  private readonly snack = inject(MatSnackBar);

  readonly cargando = signal(true);
  readonly plazas = signal<PlazaPropia[]>([]);
  readonly fotosExpandida = signal<string | null>(null);

  ngOnInit() {
    this.service.getMisPlazas().subscribe({
      next: p => { this.plazas.set(p); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }

  toggleFotos(plazaId: string): void {
    this.fotosExpandida.update(id => id === plazaId ? null : plazaId);
  }

  toggleDelegacion(plaza: PlazaPropia, delegada: boolean) {
    this.service.setDelegacion(plaza.id, delegada).subscribe({
      next: () => {
        this.plazas.update(list =>
          list.map(p => p.id === plaza.id ? { ...p, delegadaAGestor: delegada } : p)
        );
        this.snack.open(delegada ? 'Delegación activada' : 'Delegación desactivada', 'OK', { duration: 3000 });
      },
      error: () => this.snack.open('Error al actualizar la delegación', 'OK', { duration: 3000 }),
    });
  }
}
