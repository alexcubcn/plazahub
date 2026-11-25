import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { AppSpinnerComponent } from '../../shared/app-spinner.component';
import { map } from 'rxjs/operators';
import { finalize } from 'rxjs';

interface SugerenciaItem {
  id: string;
  tipo: string;
  estado: string;
  autorId: string | null;
  anonima: boolean;
  creadaEn: string;
}

interface SugerenciaDetalle extends SugerenciaItem {
  contenido: string;
  notaRespuesta: string | null;
}

const ESTADOS = ['RECIBIDA', 'EN_REVISION', 'RESUELTA', 'ARCHIVADA'];
const ESTADO_LABELS: Record<string, string> = {
  RECIBIDA: 'Recibida', EN_REVISION: 'En revisión', RESUELTA: 'Resuelta', ARCHIVADA: 'Archivada',
};

@Component({
  selector: 'app-sugerencias-admin',
  standalone: true,
  imports: [
    CommonModule, FormsModule, MatCardModule, MatButtonModule, MatChipsModule,
    MatIconModule, MatSelectModule, MatFormFieldModule, MatInputModule,
    MatSnackBarModule, AppSpinnerComponent,
  ],
  template: `
    <div class="page-header">
      <h1 class="page-title">Sugerencias y quejas</h1>
      <div class="filtros">
        <mat-form-field appearance="outline" class="filtro-select">
          <mat-label>Tipo</mat-label>
          <mat-select [(ngModel)]="filtroTipo" (ngModelChange)="cargar()">
            <mat-option value="">Todos</mat-option>
            <mat-option value="SUGERENCIA">Sugerencias</mat-option>
            <mat-option value="QUEJA">Quejas</mat-option>
          </mat-select>
        </mat-form-field>
        <mat-form-field appearance="outline" class="filtro-select">
          <mat-label>Estado</mat-label>
          <mat-select [(ngModel)]="filtroEstado" (ngModelChange)="cargar()">
            <mat-option value="">Todos</mat-option>
            @for (e of estados; track e) { <mat-option [value]="e">{{ estadoLabel(e) }}</mat-option> }
          </mat-select>
        </mat-form-field>
      </div>
    </div>

    @if (cargando()) {
      <div class="spinner-wrap"><app-spinner diameter="40" /></div>
    } @else if (items().length === 0) {
      <mat-card>
        <mat-card-content class="empty-state">
          <mat-icon>inbox</mat-icon>
          <p>No hay sugerencias o quejas con los filtros seleccionados.</p>
        </mat-card-content>
      </mat-card>
    } @else {
      <div class="items-list">
        @for (item of items(); track item.id) {
          <mat-card class="item-card" [class.expanded]="expandido() === item.id">
            <mat-card-content>
              <div class="item-header" (click)="toggleDetalle(item)">
                <mat-icon class="tipo-icon" [class.queja]="item.tipo === 'QUEJA'">
                  {{ item.tipo === 'QUEJA' ? 'report_problem' : 'lightbulb' }}
                </mat-icon>
                <div class="item-info">
                  <span class="item-tipo">{{ item.tipo === 'QUEJA' ? 'Queja' : 'Sugerencia' }}</span>
                  <span class="item-meta">
                    {{ item.anonima ? 'Anónima' : (item.autorId ? 'Usuario registrado' : 'Anónima') }}
                    · {{ item.creadaEn | date:'dd/MM/yyyy HH:mm' }}
                  </span>
                </div>
                <mat-chip [class]="'estado-' + item.estado.toLowerCase()">{{ estadoLabel(item.estado) }}</mat-chip>
                <mat-icon class="expand-icon">{{ expandido() === item.id ? 'expand_less' : 'expand_more' }}</mat-icon>
              </div>

              @if (expandido() === item.id) {
                <div class="item-body">
                  @if (cargandoDetalle()) {
                    <div class="spinner-sm"><app-spinner diameter="24" /></div>
                  } @else if (detalle()) {
                    <div class="detalle-contenido">{{ detalle()!.contenido }}</div>

                    @if (detalle()!.notaRespuesta) {
                      <div class="nota-existente">
                        <mat-icon>reply</mat-icon>
                        <span>{{ detalle()!.notaRespuesta }}</span>
                      </div>
                    }

                    <div class="respuesta-form">
                      <mat-form-field appearance="outline" class="nota-field">
                        <mat-label>Nota de respuesta (opcional)</mat-label>
                        <textarea matInput rows="2" [(ngModel)]="notaRespuestaEdit"></textarea>
                      </mat-form-field>
                      <div class="estado-actions">
                        @for (estado of estados; track estado) {
                          @if (estado !== item.estado) {
                            <button mat-stroked-button [class]="'btn-estado-' + estado.toLowerCase()"
                                    [disabled]="guardando()[item.id]"
                                    (click)="actualizarEstado(item, estado)">
                              {{ estadoLabel(estado) }}
                            </button>
                          }
                        }
                        @if (guardando()[item.id]) {
                          <app-spinner diameter="20" />
                        }
                      </div>
                    </div>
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
    .page-header { display: flex; justify-content: space-between; align-items: flex-start; flex-wrap: wrap; gap: var(--ph-space-3); margin-bottom: var(--ph-space-4); }
    .page-title { font-size: 1.5rem; font-weight: 700; margin: 0; }
    .filtros { display: flex; gap: var(--ph-space-2); flex-wrap: wrap; }
    .filtro-select { min-width: 140px; }

    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-8); }
    .empty-state { display: flex; flex-direction: column; align-items: center; gap: var(--ph-space-2); padding: var(--ph-space-8); color: var(--ph-gray-400); }
    .empty-state mat-icon { font-size: 3rem; width: 3rem; height: 3rem; }

    .items-list { display: flex; flex-direction: column; gap: var(--ph-space-3); }
    .item-card mat-card-content { padding: var(--ph-space-4); }

    .item-header { display: flex; align-items: center; gap: var(--ph-space-3); cursor: pointer; user-select: none; }
    .item-header:hover .expand-icon { color: var(--ph-primary); }
    .tipo-icon { color: var(--ph-primary); }
    .tipo-icon.queja { color: #ef4444; }
    .item-info { display: flex; flex-direction: column; flex: 1; gap: 2px; }
    .item-tipo { font-weight: 600; }
    .item-meta { font-size: 0.8rem; color: var(--ph-gray-500); }
    .expand-icon { color: var(--ph-gray-400); transition: color 150ms; }

    .estado-recibida { background: #f1f5f9 !important; --mdc-chip-label-text-color: #475569; }
    .estado-en_revision { background: #fef3c7 !important; --mdc-chip-label-text-color: #b45309; }
    .estado-resuelta { background: #dcfce7 !important; --mdc-chip-label-text-color: #16a34a; }
    .estado-archivada { background: #f1f5f9 !important; --mdc-chip-label-text-color: #9ca3af; }

    .item-body { margin-top: var(--ph-space-3); padding-top: var(--ph-space-3); border-top: 1px solid var(--ph-gray-100); }
    .spinner-sm { display: flex; padding: var(--ph-space-2); }
    .detalle-contenido { white-space: pre-wrap; font-size: 0.95rem; line-height: 1.6; margin-bottom: var(--ph-space-3); }
    .nota-existente { display: flex; align-items: flex-start; gap: var(--ph-space-2); font-size: 0.85rem; color: var(--ph-gray-600); font-style: italic; margin-bottom: var(--ph-space-3); padding: var(--ph-space-2) var(--ph-space-3); background: var(--ph-gray-50); border-radius: 6px; }

    .respuesta-form { display: flex; flex-direction: column; gap: var(--ph-space-2); }
    .nota-field { width: 100%; }
    .estado-actions { display: flex; gap: var(--ph-space-2); align-items: center; flex-wrap: wrap; }
    .btn-estado-en_revision { color: #b45309 !important; border-color: #fcd34d !important; }
    .btn-estado-resuelta { color: #16a34a !important; border-color: #86efac !important; }
    .btn-estado-archivada { color: #6b7280 !important; border-color: #d1d5db !important; }
  `],
})
export class SugerenciasAdminComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly snackBar = inject(MatSnackBar);

  readonly cargando = signal(true);
  readonly items = signal<SugerenciaItem[]>([]);
  readonly expandido = signal<string | null>(null);
  readonly cargandoDetalle = signal(false);
  readonly detalle = signal<SugerenciaDetalle | null>(null);
  readonly guardando = signal<Record<string, boolean>>({});

  filtroTipo = '';
  filtroEstado = '';
  notaRespuestaEdit = '';
  readonly estados = ESTADOS;

  ngOnInit(): void { this.cargar(); }

  estadoLabel(e: string): string { return ESTADO_LABELS[e] ?? e; }

  cargar(): void {
    this.cargando.set(true);
    this.expandido.set(null);
    this.detalle.set(null);

    let url = '/api/v1/sugerencias';
    const params: string[] = [];
    if (this.filtroTipo) params.push(`tipo=${this.filtroTipo}`);
    if (this.filtroEstado) params.push(`estado=${this.filtroEstado}`);
    if (params.length) url += '?' + params.join('&');

    this.http.get<{ data: SugerenciaItem[] }>(url)
      .pipe(map(r => r.data ?? []))
      .subscribe({
        next: data => { this.items.set(data); this.cargando.set(false); },
        error: () => this.cargando.set(false),
      });
  }

  toggleDetalle(item: SugerenciaItem): void {
    if (this.expandido() === item.id) {
      this.expandido.set(null);
      this.detalle.set(null);
      this.notaRespuestaEdit = '';
      return;
    }
    this.expandido.set(item.id);
    this.detalle.set(null);
    this.notaRespuestaEdit = '';
    this.cargandoDetalle.set(true);

    this.http.get<{ data: SugerenciaDetalle }>(`/api/v1/sugerencias/${item.id}`)
      .pipe(map(r => r.data))
      .subscribe({
        next: d => {
          this.detalle.set(d);
          this.notaRespuestaEdit = d.notaRespuesta ?? '';
          this.cargandoDetalle.set(false);
        },
        error: () => this.cargandoDetalle.set(false),
      });
  }

  actualizarEstado(item: SugerenciaItem, nuevoEstado: string): void {
    this.guardando.update(m => ({ ...m, [item.id]: true }));
    const body: Record<string, string> = { estado: nuevoEstado };
    if (this.notaRespuestaEdit.trim()) body['notaRespuesta'] = this.notaRespuestaEdit.trim();

    this.http.patch<{ data: SugerenciaItem }>(`/api/v1/sugerencias/${item.id}`, body)
      .pipe(finalize(() => this.guardando.update(m => ({ ...m, [item.id]: false }))))
      .subscribe({
        next: () => {
          this.snackBar.open(`Estado actualizado a "${ESTADO_LABELS[nuevoEstado]}"`, 'OK', { duration: 2000 });
          this.cargar();
        },
        error: () => this.snackBar.open('Error al actualizar el estado', 'OK', { duration: 4000 }),
      });
  }
}
