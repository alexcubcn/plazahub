import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { HttpClient } from '@angular/common/http';
import { map } from 'rxjs/operators';

interface PlazaAdmin {
  id: string;
  numeroPlaza: string;
  estado: string;
  flexHabilitada: boolean;
  delegadaAGestor: boolean;
  propietarioId: string;
  nombrePropietario: string;
  createdAt: string;
}

const ESTADOS = ['DISPONIBLE', 'EN_VENTA', 'ALQUILADA', 'USO_PROPIO', 'MANTENIMIENTO'];
const ESTADO_LABELS: Record<string, string> = {
  DISPONIBLE: 'Disponible', EN_VENTA: 'En venta', ALQUILADA: 'Alquilada',
  USO_PROPIO: 'Uso propio', OCUPADA_FLEX: 'Flex', MANTENIMIENTO: 'Mantenimiento',
};

@Component({
  selector: 'app-plazas-admin',
  standalone: true,
  imports: [
    CommonModule, FormsModule, MatCardModule, MatButtonModule, MatChipsModule,
    MatIconModule, MatSelectModule, MatFormFieldModule, MatSlideToggleModule,
    MatSnackBarModule, MatProgressSpinnerModule,
  ],
  template: `
    <div class="page-header">
      <h1 class="page-title">Plazas</h1>
      <div class="filtros">
        <mat-form-field appearance="outline" class="filtro-select">
          <mat-label>Filtrar por estado</mat-label>
          <mat-select [(ngModel)]="filtroEstado" (ngModelChange)="aplicarFiltro()">
            <mat-option value="">Todos</mat-option>
            @for (e of estados; track e) {
              <mat-option [value]="e">{{ estadoLabel(e) }}</mat-option>
            }
          </mat-select>
        </mat-form-field>
      </div>
    </div>

    @if (cargando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else if (plazasFiltradas().length === 0) {
      <p class="empty-state">No hay plazas con ese filtro.</p>
    } @else {
      <div class="plazas-grid">
        @for (plaza of plazasFiltradas(); track plaza.id) {
          <mat-card class="plaza-card">
            <mat-card-content>
              <div class="plaza-header">
                <span class="plaza-numero">{{ plaza.numeroPlaza }}</span>
                <mat-chip [class]="'estado-chip estado-' + plaza.estado.toLowerCase()">
                  {{ estadoLabel(plaza.estado) }}
                </mat-chip>
              </div>
              <p class="plaza-propietario">
                <mat-icon class="inline-icon">person</mat-icon>
                {{ plaza.nombrePropietario }}
              </p>
              <div class="plaza-actions">
                <mat-form-field appearance="outline" class="estado-select">
                  <mat-label>Estado</mat-label>
                  <mat-select [ngModel]="plaza.estado"
                              (ngModelChange)="cambiarEstado(plaza, $event)">
                    @for (e of estados; track e) {
                      <mat-option [value]="e">{{ estadoLabel(e) }}</mat-option>
                    }
                  </mat-select>
                </mat-form-field>
                <div class="toggle-row">
                  <span class="toggle-label">Delegada al gestor</span>
                  <mat-slide-toggle
                    [checked]="plaza.delegadaAGestor"
                    (change)="toggleDelegacion(plaza, $event.checked)" />
                </div>
              </div>
            </mat-card-content>
          </mat-card>
        }
      </div>
    }
  `,
  styles: [`
    .page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: var(--ph-space-6); flex-wrap: wrap; gap: var(--ph-space-3); }
    .page-title { font-size: 1.5rem; font-weight: 700; margin: 0; }
    .filtro-select { min-width: 200px; }
    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-8); }
    .empty-state { color: var(--ph-gray-500); }

    .plazas-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(260px, 1fr)); gap: var(--ph-space-4); }

    .plaza-card mat-card-content { padding: var(--ph-space-4); }
    .plaza-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: var(--ph-space-2); }
    .plaza-numero { font-size: 1.25rem; font-weight: 700; }
    .plaza-propietario { display: flex; align-items: center; gap: 4px; color: var(--ph-gray-600); font-size: 0.875rem; margin: var(--ph-space-2) 0 var(--ph-space-3); }
    .inline-icon { font-size: 1rem; }

    .plaza-actions { display: flex; flex-direction: column; gap: var(--ph-space-2); }
    .estado-select { width: 100%; }
    .toggle-row { display: flex; justify-content: space-between; align-items: center; }
    .toggle-label { font-size: 0.875rem; color: var(--ph-gray-600); }

    .estado-chip { font-size: 0.75rem; }
    .estado-disponible { --mdc-chip-label-text-color: #16a34a; background: #dcfce7 !important; }
    .estado-alquilada { --mdc-chip-label-text-color: #1d4ed8; background: #dbeafe !important; }
    .estado-en_venta { --mdc-chip-label-text-color: #b45309; background: #fef3c7 !important; }
    .estado-mantenimiento { --mdc-chip-label-text-color: #dc2626; background: #fee2e2 !important; }
    .estado-uso_propio, .estado-ocupada_flex { --mdc-chip-label-text-color: #6b21a8; background: #f3e8ff !important; }
  `],
})
export class PlazasAdminComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly snackBar = inject(MatSnackBar);

  readonly cargando = signal(true);
  readonly plazas = signal<PlazaAdmin[]>([]);
  readonly plazasFiltradas = signal<PlazaAdmin[]>([]);
  readonly estados = ESTADOS;
  filtroEstado = '';

  ngOnInit(): void {
    this.http.get<{ data: PlazaAdmin[] }>('/api/v1/spots')
      .pipe(map(r => r.data ?? []))
      .subscribe({
        next: data => { this.plazas.set(data); this.aplicarFiltro(); this.cargando.set(false); },
        error: () => this.cargando.set(false),
      });
  }

  aplicarFiltro(): void {
    const f = this.filtroEstado;
    this.plazasFiltradas.set(f ? this.plazas().filter(p => p.estado === f) : this.plazas());
  }

  estadoLabel(e: string): string { return ESTADO_LABELS[e] ?? e; }

  cambiarEstado(plaza: PlazaAdmin, nuevoEstado: string): void {
    this.http.patch(`/api/v1/spots/${plaza.id}/estado`, { estado: nuevoEstado }).subscribe({
      next: () => {
        plaza.estado = nuevoEstado;
        this.plazas.update(list => list.map(p => p.id === plaza.id ? { ...p, estado: nuevoEstado } : p));
        this.aplicarFiltro();
        this.snackBar.open('Estado actualizado', 'OK', { duration: 2000 });
      },
      error: () => this.snackBar.open('Error al actualizar estado', 'OK', { duration: 4000 }),
    });
  }

  toggleDelegacion(plaza: PlazaAdmin, delegada: boolean): void {
    this.http.patch(`/api/v1/spots/${plaza.id}/delegacion`, { delegadaAGestor: delegada }).subscribe({
      next: () => {
        this.plazas.update(list => list.map(p => p.id === plaza.id ? { ...p, delegadaAGestor: delegada } : p));
        this.snackBar.open(delegada ? 'Plaza delegada al gestor' : 'Delegación revocada', 'OK', { duration: 2000 });
      },
      error: () => this.snackBar.open('Error al actualizar delegación', 'OK', { duration: 4000 }),
    });
  }
}
