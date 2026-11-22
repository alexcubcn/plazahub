import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { IncidenciasPortalService, IncidenciaListItem } from '../../propietario/services/incidencias-portal.service';

interface CierreActivo { incId: string; nuevoEstado: string; }

const URGENCIA_ORDER: Record<string, number> = { ALTA: 0, MEDIA: 1, BAJA: 2 };
const ESTADOS_INC = ['ABIERTA', 'EN_PROGRESO', 'RESUELTA', 'CERRADA'];
const ESTADOS_CIERRE = new Set(['RESUELTA', 'CERRADA']);

@Component({
  selector: 'app-incidencias-gestor',
  standalone: true,
  imports: [
    CommonModule, DatePipe, RouterLink, FormsModule,
    MatCardModule, MatButtonModule, MatChipsModule, MatIconModule,
    MatProgressSpinnerModule, MatSelectModule, MatFormFieldModule,
    MatInputModule, MatSnackBarModule,
  ],
  template: `
    <div class="page-header">
      <h1 class="page-title">Incidencias</h1>
      <a mat-raised-button color="primary" routerLink="/gestor/incidencias/nueva">
        <mat-icon>add</mat-icon> Nueva incidencia
      </a>
    </div>

    @if (cargando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else if (incidencias().length === 0) {
      <p class="empty-state">No hay incidencias registradas.</p>
    } @else {
      <div class="incidencias-list ph-list-animated">
        @for (inc of incidencias(); track inc.id) {
          <mat-card class="inc-card ph-card-interactive">
            <mat-card-content>
              <div class="inc-header">
                <div class="inc-info">
                  <div class="inc-titulo-row">
                    <mat-chip [class]="'urgencia-' + inc.urgencia.toLowerCase()" [class.urgente-pulse]="inc.urgencia === 'URGENTE'">{{ inc.urgencia }}</mat-chip>
                    <span class="inc-titulo">{{ inc.titulo }}</span>
                  </div>
                  <span class="inc-meta">
                    {{ inc.categoria }} ·
                    @if (inc.reportadaPor) { <span>{{ inc.reportadaPor }} · </span> }
                    {{ inc.creadaEn | date:'dd/MM/yyyy' }}
                  </span>
                  @if (inc.categoria === 'SEGURIDAD' && inc.zona) {
                    <div class="zona-info"><mat-icon>place</mat-icon> {{ inc.zona }}</div>
                  }
                  @if (inc.motivoResolucion) {
                    <div class="resolucion-info">
                      <mat-icon class="res-icon">check_circle</mat-icon>
                      <span>{{ inc.motivoResolucion }}</span>
                      @if (inc.cerradoPorNombre) { <span class="res-por">— {{ inc.cerradoPorNombre }}</span> }
                      @if (inc.fechaResolucion) { <span class="res-fecha">{{ inc.fechaResolucion | date:'dd/MM/yyyy' }}</span> }
                    </div>
                  }
                </div>
                <div class="inc-right">
                  @if (!esCierreActivo(inc.id)) {
                    <mat-form-field appearance="outline" class="estado-select">
                      <mat-label>Estado</mat-label>
                      <mat-select [ngModel]="inc.estado"
                                  [disabled]="procesando()[inc.id] || !!inc.motivoResolucion"
                                  (ngModelChange)="onEstadoChange(inc, $event)">
                        @for (e of estadosInc; track e) { <mat-option [value]="e">{{ e }}</mat-option> }
                      </mat-select>
                    </mat-form-field>
                  }
                </div>
              </div>

              @if (esCierreActivo(inc.id)) {
                <div class="cierre-panel">
                  <p class="cierre-hint">
                    <mat-icon>info</mat-icon>
                    Para {{ cierreActivo()!.nuevoEstado === 'RESUELTA' ? 'resolver' : 'cerrar' }} la incidencia
                    debes indicar un resumen de la resolución.
                  </p>
                  <mat-form-field appearance="outline" class="full-width">
                    <mat-label>Motivo / resumen de resolución</mat-label>
                    <textarea matInput [(ngModel)]="motivoText" rows="3"
                      placeholder="Describe qué se hizo para resolver el problema"></textarea>
                  </mat-form-field>
                  <div class="cierre-actions">
                    <button mat-button type="button" (click)="cancelarCierre()">Cancelar</button>
                    <button mat-raised-button color="primary" type="button"
                            [disabled]="!motivoText.trim() || procesando()[inc.id]"
                            (click)="confirmarCierre(inc)">
                      @if (procesando()[inc.id]) { <mat-spinner diameter="18" /> }
                      @else { Confirmar cierre }
                    </button>
                  </div>
                </div>
              }
            </mat-card-content>
          </mat-card>
        }
      </div>
    }
  `,
  styles: [`
    .page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: var(--ph-space-6); }
    .page-title { font-size: 1.5rem; font-weight: 700; margin: 0; }
    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-8); }
    .empty-state { color: var(--ph-gray-500); }

    .incidencias-list { display: flex; flex-direction: column; gap: var(--ph-space-3); }
    .inc-card mat-card-content { padding: var(--ph-space-4); }

    .inc-header { display: flex; justify-content: space-between; align-items: flex-start; gap: var(--ph-space-3); }
    .inc-info { flex: 1; display: flex; flex-direction: column; gap: 4px; }
    .inc-titulo-row { display: flex; align-items: center; gap: var(--ph-space-2); }
    .inc-titulo { font-weight: 600; font-size: 1rem; }
    .inc-meta { font-size: 0.8rem; color: var(--ph-gray-500); }
    .zona-info { display: flex; align-items: center; gap: 3px; font-size: 0.8rem; color: var(--ph-gray-600); mat-icon { font-size: 14px; width: 14px; height: 14px; } }
    .inc-right { flex-shrink: 0; }
    .estado-select { min-width: 160px; }

    .resolucion-info { display: flex; align-items: center; gap: var(--ph-space-1); font-size: 0.8rem; color: var(--ph-gray-600); flex-wrap: wrap; margin-top: 2px; }
    .res-icon { font-size: 0.9rem; width: 0.9rem; height: 0.9rem; color: #10b981; }
    .res-por { font-style: italic; }
    .res-fecha { color: var(--ph-gray-400); }

    .cierre-panel { margin-top: var(--ph-space-3); padding: var(--ph-space-3); background: #fef9c3; border: 1px solid #fde047; border-radius: var(--ph-radius-md); display: flex; flex-direction: column; gap: var(--ph-space-2); }
    .cierre-hint { display: flex; align-items: center; gap: var(--ph-space-1); margin: 0; font-size: 0.875rem; color: #92400e; mat-icon { font-size: 1rem; width: 1rem; height: 1rem; } }
    .cierre-actions { display: flex; justify-content: flex-end; gap: var(--ph-space-2); }
    .full-width { width: 100%; }

    .urgencia-alta { --mdc-chip-label-text-color: #dc2626; background: #fee2e2 !important; }
    .urgencia-media { --mdc-chip-label-text-color: #b45309; background: #fef3c7 !important; }
    .urgencia-baja { --mdc-chip-label-text-color: #16a34a; background: #dcfce7 !important; }
    .urgencia-urgente { --mdc-chip-label-text-color: #6d28d9; background: #ede9fe !important; }
  `],
})
export class IncidenciasGestorComponent implements OnInit {
  private readonly incidenciasService = inject(IncidenciasPortalService);
  private readonly snackBar = inject(MatSnackBar);

  readonly cargando = signal(true);
  readonly incidencias = signal<IncidenciaListItem[]>([]);
  readonly procesando = signal<Record<string, boolean>>({});
  readonly cierreActivo = signal<CierreActivo | null>(null);
  readonly estadosInc = ESTADOS_INC;
  motivoText = '';

  ngOnInit(): void { this.cargar(); }

  cargar(): void {
    this.cargando.set(true);
    this.incidenciasService.getMisIncidencias().subscribe({
      next: data => {
        const sorted = [...data].sort((a, b) =>
          (URGENCIA_ORDER[a.urgencia] ?? 9) - (URGENCIA_ORDER[b.urgencia] ?? 9)
        );
        this.incidencias.set(sorted);
        this.cargando.set(false);
      },
      error: () => this.cargando.set(false),
    });
  }

  onEstadoChange(inc: IncidenciaListItem, nuevoEstado: string): void {
    if (nuevoEstado === inc.estado) return;
    if (ESTADOS_CIERRE.has(nuevoEstado)) {
      this.motivoText = '';
      this.cierreActivo.set({ incId: inc.id, nuevoEstado });
    } else {
      this.actualizarEstado(inc, nuevoEstado, undefined);
    }
  }

  esCierreActivo(incId: string): boolean {
    return this.cierreActivo()?.incId === incId;
  }

  cancelarCierre(): void {
    this.cierreActivo.set(null);
    this.motivoText = '';
  }

  confirmarCierre(inc: IncidenciaListItem): void {
    const cierre = this.cierreActivo();
    if (!cierre || !this.motivoText.trim()) return;
    this.cierreActivo.set(null);
    this.actualizarEstado(inc, cierre.nuevoEstado, this.motivoText.trim());
    this.motivoText = '';
  }

  private actualizarEstado(inc: IncidenciaListItem, nuevoEstado: string, motivo: string | undefined): void {
    this.procesando.update(m => ({ ...m, [inc.id]: true }));
    this.incidenciasService.actualizarEstado(inc.id, nuevoEstado, motivo).subscribe({
      next: () => {
        this.snackBar.open('Estado actualizado', 'OK', { duration: 2000 });
        this.cargar();
      },
      error: () => {
        this.procesando.update(m => ({ ...m, [inc.id]: false }));
        this.snackBar.open('Error al actualizar estado', 'OK', { duration: 4000 });
      },
    });
  }
}
