import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink, Router, ActivatedRoute } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { AppSpinnerComponent } from '../../shared/app-spinner.component';
import { SpotFotosComponent } from '../../shared/spot-fotos.component';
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
  inquilinoId?: string;
  nombreInquilino?: string;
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
    CommonModule, FormsModule, RouterLink, MatCardModule, MatButtonModule, MatChipsModule,
    MatIconModule, MatSelectModule, MatFormFieldModule, MatInputModule, MatSlideToggleModule,
    MatSnackBarModule, AppSpinnerComponent, SpotFotosComponent,
  ],
  template: `
    <div class="page-header">
      <h1 class="page-title">Plazas</h1>
      <div class="filtros">
        <mat-form-field appearance="outline" class="filtro-busqueda">
          <mat-label>Buscar por número</mat-label>
          <mat-icon matPrefix>search</mat-icon>
          <input matInput [(ngModel)]="filtroTexto" (ngModelChange)="aplicarFiltro()" placeholder="Ej: A-123" />
          @if (filtroTexto) {
            <button matSuffix mat-icon-button (click)="filtroTexto = ''; aplicarFiltro()">
              <mat-icon>close</mat-icon>
            </button>
          }
        </mat-form-field>
        <mat-form-field appearance="outline" class="filtro-select">
          <mat-label>Estado</mat-label>
          <mat-select [(ngModel)]="filtroEstado" (ngModelChange)="aplicarFiltro()">
            <mat-option value="">Todos</mat-option>
            @for (e of estados; track e) {
              <mat-option [value]="e">{{ estadoLabel(e) }}</mat-option>
            }
          </mat-select>
        </mat-form-field>
      </div>
    </div>

    @if (filtroPropietarioNombre()) {
      <div class="filtro-activo-banner">
        <mat-icon>filter_alt</mat-icon>
        <span>Mostrando plazas de <strong>{{ filtroPropietarioNombre() }}</strong></span>
        <button mat-stroked-button (click)="limpiarFiltroPropietario()">
          <mat-icon>close</mat-icon> Ver todas
        </button>
      </div>
    }

    @if (cargando()) {
      <div class="spinner-wrap"><app-spinner diameter="40" /></div>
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
                @if (plaza.propietarioId && plaza.nombrePropietario) {
                  <a [routerLink]="['/admin/propietarios', plaza.propietarioId]" class="link-propietario">
                    {{ plaza.nombrePropietario }}
                  </a>
                } @else {
                  <span class="sin-propietario">Sin propietario</span>
                }
              </p>
              @if (plaza.estado === 'ALQUILADA' && plaza.nombreInquilino) {
                <p class="plaza-inquilino">
                  <mat-icon class="inline-icon">key</mat-icon>
                  <a [routerLink]="['/admin/contratos']" [queryParams]="{ plazaId: plaza.id }" class="link-inquilino">
                    {{ plaza.nombreInquilino }}
                  </a>
                </p>
              }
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
                <button mat-stroked-button class="btn-fotos"
                        (click)="toggleFotos(plaza.id)">
                  <mat-icon>photo_library</mat-icon>
                  {{ fotosExpandida() === plaza.id ? 'Ocultar fotos' : 'Gestionar fotos' }}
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
  `,
  styles: [`
    .page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: var(--ph-space-6); flex-wrap: wrap; gap: var(--ph-space-3); }
    .page-title { font-size: 1.5rem; font-weight: 700; margin: 0; }
    .filtros { display: flex; gap: var(--ph-space-3); flex-wrap: wrap; align-items: flex-start; }
    .filtro-busqueda { min-width: 220px; }
    .filtro-select { min-width: 180px; }
    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-8); }
    .empty-state { color: var(--ph-gray-500); }

    .filtro-activo-banner {
      display: flex; align-items: center; gap: var(--ph-space-2);
      background: #eff6ff; border: 1px solid #bfdbfe; border-radius: 8px;
      padding: var(--ph-space-2) var(--ph-space-4); margin-bottom: var(--ph-space-4);
      color: #1e40af; font-size: 0.875rem;
    }
    .filtro-activo-banner mat-icon { font-size: 1rem; }
    .filtro-activo-banner button { margin-left: auto; height: 32px; font-size: 0.8rem; }

    .plazas-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(260px, 1fr)); gap: var(--ph-space-4); }

    .plaza-card mat-card-content { padding: var(--ph-space-4); }
    .plaza-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: var(--ph-space-2); }
    .plaza-numero { font-size: 1.25rem; font-weight: 700; }
    .plaza-propietario, .plaza-inquilino { display: flex; align-items: center; gap: 4px; font-size: 0.875rem; margin: var(--ph-space-1) 0; }
    .plaza-propietario { color: var(--ph-gray-600); }
    .plaza-inquilino { color: var(--ph-gray-500); }
    .inline-icon { font-size: 1rem; }

    .link-propietario { color: var(--ph-gray-700); text-decoration: none; cursor: pointer; }
    .link-propietario:hover { color: var(--ph-primary); text-decoration: underline; }
    .sin-propietario { color: var(--ph-gray-400); font-style: italic; }
    .link-inquilino { color: var(--ph-gray-500); text-decoration: none; cursor: pointer; }
    .link-inquilino:hover { color: var(--ph-primary); text-decoration: underline; }

    .plaza-actions { display: flex; flex-direction: column; gap: var(--ph-space-2); margin-top: var(--ph-space-2); }
    .estado-select { width: 100%; }
    .toggle-row { display: flex; justify-content: space-between; align-items: center; }
    .toggle-label { font-size: 0.875rem; color: var(--ph-gray-600); }
    .btn-fotos { width: 100%; justify-content: flex-start; gap: var(--ph-space-1); font-size: 0.82rem; }
    .fotos-panel { margin-top: var(--ph-space-4); padding-top: var(--ph-space-4); border-top: 1px solid var(--ph-gray-100); }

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
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  readonly cargando = signal(true);
  readonly plazas = signal<PlazaAdmin[]>([]);
  readonly plazasFiltradas = signal<PlazaAdmin[]>([]);
  readonly estados = ESTADOS;
  readonly fotosExpandida = signal<string | null>(null);
  filtroEstado = '';
  filtroTexto = '';

  private filtroPropietarioId = signal<string | null>(null);
  readonly filtroPropietarioNombre = computed(() => {
    const id = this.filtroPropietarioId();
    if (!id) return null;
    const p = this.plazas().find(pl => pl.propietarioId === id);
    return p?.nombrePropietario ?? null;
  });

  ngOnInit(): void {
    const propietarioId = this.route.snapshot.queryParams['propietarioId'] ?? null;
    this.filtroPropietarioId.set(propietarioId);

    this.http.get<{ data: PlazaAdmin[] }>('/api/v1/spots')
      .pipe(map(r => r.data ?? []))
      .subscribe({
        next: data => { this.plazas.set(data); this.aplicarFiltro(); this.cargando.set(false); },
        error: () => this.cargando.set(false),
      });
  }

  aplicarFiltro(): void {
    let lista = this.plazas();
    const pid = this.filtroPropietarioId();
    const texto = this.filtroTexto.toLowerCase().trim();
    if (pid) lista = lista.filter(p => p.propietarioId === pid);
    if (this.filtroEstado) lista = lista.filter(p => p.estado === this.filtroEstado);
    if (texto) lista = lista.filter(p => p.numeroPlaza.toLowerCase().includes(texto));
    this.plazasFiltradas.set(lista);
  }

  limpiarFiltroPropietario(): void {
    this.filtroPropietarioId.set(null);
    this.router.navigate([], { queryParams: {}, replaceUrl: true });
    this.aplicarFiltro();
  }

  estadoLabel(e: string): string { return ESTADO_LABELS[e] ?? e; }

  cambiarEstado(plaza: PlazaAdmin, nuevoEstado: string): void {
    this.http.patch(`/api/v1/spots/${plaza.id}/estado`, { estado: nuevoEstado }).subscribe({
      next: () => {
        this.plazas.update(list => list.map(p => p.id === plaza.id ? { ...p, estado: nuevoEstado } : p));
        this.aplicarFiltro();
        this.snackBar.open('Estado actualizado', 'OK', { duration: 2000 });
      },
      error: () => this.snackBar.open('Error al actualizar estado', 'OK', { duration: 4000 }),
    });
  }

  toggleFotos(plazaId: string): void {
    this.fotosExpandida.update(id => id === plazaId ? null : plazaId);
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
