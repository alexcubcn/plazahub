import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { HttpClient } from '@angular/common/http';
import { map } from 'rxjs/operators';

interface IncidenciaAdmin {
  id: string;
  titulo: string;
  descripcion: string;
  categoria: string;
  urgencia: string;
  estado: string;
  reportadaPor: string;
  asignadaAId?: string;
  createdAt: string;
  updatedAt: string;
}

const URGENCIA_ORDER: Record<string, number> = { ALTA: 0, MEDIA: 1, BAJA: 2 };
const ESTADOS_INC = ['ABIERTA', 'EN_REVISION', 'RESUELTA', 'CERRADA'];
const URGENCIAS = ['', 'ALTA', 'MEDIA', 'BAJA'];

@Component({
  selector: 'app-incidencias-admin',
  standalone: true,
  imports: [
    CommonModule, FormsModule, MatCardModule, MatButtonModule, MatChipsModule,
    MatIconModule, MatSelectModule, MatFormFieldModule, MatSnackBarModule, MatProgressSpinnerModule,
  ],
  template: `
    <div class="page-header">
      <h1 class="page-title">Incidencias</h1>
      <div class="filtros">
        <mat-form-field appearance="outline" class="filtro-select">
          <mat-label>Estado</mat-label>
          <mat-select [(ngModel)]="filtroEstado" (ngModelChange)="aplicarFiltros()">
            <mat-option value="">Todos</mat-option>
            @for (e of estadosInc; track e) { <mat-option [value]="e">{{ e }}</mat-option> }
          </mat-select>
        </mat-form-field>
        <mat-form-field appearance="outline" class="filtro-select">
          <mat-label>Urgencia</mat-label>
          <mat-select [(ngModel)]="filtroUrgencia" (ngModelChange)="aplicarFiltros()">
            <mat-option value="">Todas</mat-option>
            <mat-option value="ALTA">Alta</mat-option>
            <mat-option value="MEDIA">Media</mat-option>
            <mat-option value="BAJA">Baja</mat-option>
          </mat-select>
        </mat-form-field>
      </div>
    </div>

    @if (cargando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else if (filtradas().length === 0) {
      <p class="empty-state">No hay incidencias con ese filtro.</p>
    } @else {
      <div class="incidencias-list">
        @for (inc of filtradas(); track inc.id) {
          <mat-card class="inc-card" [class.urgente]="inc.urgencia === 'ALTA'">
            <mat-card-content>
              <div class="inc-header">
                <div class="inc-info">
                  <div class="inc-titulo-row">
                    <mat-chip [class]="'urgencia-' + inc.urgencia.toLowerCase()">{{ inc.urgencia }}</mat-chip>
                    <span class="inc-titulo">{{ inc.titulo }}</span>
                  </div>
                  <span class="inc-cat">{{ inc.categoria }}</span>
                  <p class="inc-desc">{{ inc.descripcion }}</p>
                  <span class="inc-meta">Reportada por: {{ inc.reportadaPor }} · {{ inc.createdAt | date:'dd/MM/yyyy' }}</span>
                </div>
                <div class="inc-estado-wrap">
                  <mat-form-field appearance="outline" class="estado-select">
                    <mat-label>Estado</mat-label>
                    <mat-select [ngModel]="inc.estado"
                                [disabled]="procesando()[inc.id]"
                                (ngModelChange)="cambiarEstado(inc, $event)">
                      @for (e of estadosInc; track e) { <mat-option [value]="e">{{ e }}</mat-option> }
                    </mat-select>
                  </mat-form-field>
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
    .filtros { display: flex; gap: var(--ph-space-2); flex-wrap: wrap; }
    .filtro-select { min-width: 150px; }
    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-8); }
    .empty-state { color: var(--ph-gray-500); }

    .incidencias-list { display: flex; flex-direction: column; gap: var(--ph-space-3); }
    .inc-card mat-card-content { padding: var(--ph-space-4); }
    .inc-card.urgente { border-left: 4px solid #dc2626; }
    .inc-header { display: flex; justify-content: space-between; align-items: flex-start; gap: var(--ph-space-3); }
    .inc-info { flex: 1; display: flex; flex-direction: column; gap: var(--ph-space-1); }
    .inc-titulo-row { display: flex; align-items: center; gap: var(--ph-space-2); }
    .inc-titulo { font-weight: 700; font-size: 1rem; }
    .inc-cat { font-size: 0.8rem; color: var(--ph-gray-500); }
    .inc-desc { margin: 0; font-size: 0.875rem; color: var(--ph-gray-700); }
    .inc-meta { font-size: 0.75rem; color: var(--ph-gray-400); }
    .inc-estado-wrap { flex-shrink: 0; }
    .estado-select { min-width: 160px; }

    .urgencia-alta { --mdc-chip-label-text-color: #dc2626; background: #fee2e2 !important; }
    .urgencia-media { --mdc-chip-label-text-color: #b45309; background: #fef3c7 !important; }
    .urgencia-baja { --mdc-chip-label-text-color: #16a34a; background: #dcfce7 !important; }
  `],
})
export class IncidenciasAdminComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly snackBar = inject(MatSnackBar);

  readonly cargando = signal(true);
  readonly incidencias = signal<IncidenciaAdmin[]>([]);
  readonly filtradas = signal<IncidenciaAdmin[]>([]);
  readonly procesando = signal<Record<string, boolean>>({});
  readonly estadosInc = ESTADOS_INC;
  filtroEstado = '';
  filtroUrgencia = '';

  ngOnInit(): void { this.cargar(); }

  cargar(): void {
    this.cargando.set(true);
    this.http.get<{ data: IncidenciaAdmin[] }>('/api/v1/incidencias')
      .pipe(map(r => r.data ?? []))
      .subscribe({
        next: data => {
          const sorted = data.sort((a, b) => (URGENCIA_ORDER[a.urgencia] ?? 9) - (URGENCIA_ORDER[b.urgencia] ?? 9));
          this.incidencias.set(sorted);
          this.aplicarFiltros();
          this.cargando.set(false);
        },
        error: () => this.cargando.set(false),
      });
  }

  aplicarFiltros(): void {
    let result = this.incidencias();
    if (this.filtroEstado) result = result.filter(i => i.estado === this.filtroEstado);
    if (this.filtroUrgencia) result = result.filter(i => i.urgencia === this.filtroUrgencia);
    this.filtradas.set(result);
  }

  cambiarEstado(inc: IncidenciaAdmin, nuevoEstado: string): void {
    if (nuevoEstado === inc.estado) return;
    this.procesando.update(m => ({ ...m, [inc.id]: true }));
    this.http.patch(`/api/v1/incidencias/${inc.id}`, { estado: nuevoEstado }).subscribe({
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
