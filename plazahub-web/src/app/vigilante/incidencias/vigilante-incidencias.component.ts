import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatChipsModule } from '@angular/material/chips';
import { IncidenciasPortalService, IncidenciaListItem } from '../../propietario/services/incidencias-portal.service';
import { HttpClient } from '@angular/common/http';
import { map } from 'rxjs/operators';

const URGENCIA_COLOR: Record<string, string> = {
  BAJA: '#6b7280', MEDIA: '#f59e0b', ALTA: '#ef4444', URGENTE: '#7c3aed',
};
const CATEGORIA_LABEL: Record<string, string> = {
  AVERIA: 'Avería', SEGURIDAD: 'Seguridad', LIMPIEZA: 'Limpieza', ACCESO: 'Acceso', OTRA: 'Otra',
};

@Component({
  selector: 'app-vigilante-incidencias',
  standalone: true,
  imports: [
    CommonModule, FormsModule,
    MatButtonModule, MatIconModule, MatFormFieldModule, MatInputModule,
    MatSelectModule, MatProgressSpinnerModule, MatSnackBarModule, MatChipsModule,
  ],
  template: `
    <div class="page-header">
      <h1 class="page-title">Incidencias</h1>
      <button mat-raised-button color="primary" (click)="mostrarForm.set(!mostrarForm())">
        <mat-icon>add</mat-icon> Nueva incidencia
      </button>
    </div>

    @if (mostrarForm()) {
      <div class="form-card">
        <h3 class="form-title">Nueva incidencia</h3>
        <mat-form-field appearance="outline" class="field-full">
          <mat-label>Título</mat-label>
          <input matInput [(ngModel)]="formTitulo" placeholder="Describe brevemente la incidencia" />
        </mat-form-field>
        <mat-form-field appearance="outline" class="field-full">
          <mat-label>Descripción</mat-label>
          <textarea matInput [(ngModel)]="formDescripcion" rows="3"></textarea>
        </mat-form-field>
        <div class="form-row">
          <mat-form-field appearance="outline">
            <mat-label>Categoría</mat-label>
            <mat-select [(ngModel)]="formCategoria">
              <mat-option value="SEGURIDAD">Seguridad</mat-option>
              <mat-option value="AVERIA">Avería</mat-option>
              <mat-option value="LIMPIEZA">Limpieza</mat-option>
              <mat-option value="ACCESO">Acceso</mat-option>
              <mat-option value="OTRA">Otra</mat-option>
            </mat-select>
          </mat-form-field>
          <mat-form-field appearance="outline">
            <mat-label>Urgencia</mat-label>
            <mat-select [(ngModel)]="formUrgencia">
              <mat-option value="BAJA">Baja</mat-option>
              <mat-option value="MEDIA">Media</mat-option>
              <mat-option value="ALTA">Alta</mat-option>
              <mat-option value="URGENTE">Urgente</mat-option>
            </mat-select>
          </mat-form-field>
        </div>
        @if (formCategoria === 'SEGURIDAD') {
          <mat-form-field appearance="outline" class="field-full">
            <mat-label>Zona (opcional)</mat-label>
            <input matInput [(ngModel)]="formZona" placeholder="Ej: Planta -2, acceso norte" maxlength="200" />
          </mat-form-field>
        }
        <div class="form-actions">
          <button mat-button (click)="cancelarForm()">Cancelar</button>
          <button mat-raised-button color="primary"
                  [disabled]="enviando() || !formTitulo.trim()"
                  (click)="crearIncidencia()">
            @if (enviando()) { <mat-spinner diameter="18" /> } @else { Crear }
          </button>
        </div>
      </div>
    }

    @if (cargando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else if (incidencias().length === 0) {
      <div class="empty-state">
        <mat-icon>check_circle</mat-icon>
        <p>No hay incidencias registradas.</p>
      </div>
    } @else {
      <div class="lista">
        @for (inc of incidencias(); track inc.id) {
          <div class="inc-row ph-card-interactive">
            <div class="inc-info">
              <span class="inc-titulo">{{ inc.titulo }}</span>
              <div class="inc-meta">
                <span class="badge categoria">{{ categoriaLabel(inc.categoria) }}</span>
                <span class="badge urgencia" [style.background]="urgenciaColor(inc.urgencia)" [class.urgente-pulse]="inc.urgencia === 'URGENTE'">{{ inc.urgencia }}</span>
                <span class="badge estado">{{ inc.estado }}</span>
                @if (inc.zona) { <span class="zona-tag"><mat-icon>place</mat-icon>{{ inc.zona }}</span> }
              </div>
              <span class="inc-fecha">{{ inc.creadaEn | date:'dd/MM/yyyy HH:mm' }}</span>
            </div>
          </div>
        }
      </div>
    }
  `,
  styles: [`
    .page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: var(--ph-space-5); }
    .page-title { font-size: 1.5rem; font-weight: 700; margin: 0; }
    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-10); }
    .empty-state { display: flex; flex-direction: column; align-items: center; gap: var(--ph-space-3); padding: var(--ph-space-10); color: var(--ph-gray-500); mat-icon { font-size: 3rem; width: 3rem; height: 3rem; } }
    .form-card { background: var(--ph-gray-50); border: 1px solid var(--ph-gray-200); border-radius: var(--ph-radius-md); padding: var(--ph-space-4); margin-bottom: var(--ph-space-5); }
    .form-title { font-size: 1rem; font-weight: 600; margin: 0 0 var(--ph-space-3); }
    .field-full { width: 100%; }
    .form-row { display: flex; gap: var(--ph-space-3); mat-form-field { flex: 1; } }
    .form-actions { display: flex; justify-content: flex-end; gap: var(--ph-space-2); margin-top: var(--ph-space-2); }
    .lista { display: flex; flex-direction: column; gap: var(--ph-space-2); }
    .inc-row { background: white; border: 1px solid var(--ph-gray-200); border-radius: var(--ph-radius-md); padding: var(--ph-space-3) var(--ph-space-4); }
    .inc-titulo { font-weight: 600; font-size: 0.9rem; display: block; margin-bottom: 4px; }
    .inc-meta { display: flex; align-items: center; gap: var(--ph-space-2); flex-wrap: wrap; margin-bottom: 4px; }
    .badge { font-size: 0.7rem; padding: 2px 8px; border-radius: 12px; font-weight: 600; text-transform: uppercase; }
    .badge.categoria { background: var(--ph-gray-100); color: var(--ph-gray-700); }
    .badge.urgencia { color: white; }
    .badge.estado { background: var(--ph-gray-200); color: var(--ph-gray-700); }
    .zona-tag { display: flex; align-items: center; gap: 2px; font-size: 0.75rem; color: var(--ph-gray-600); mat-icon { font-size: 14px; width: 14px; height: 14px; } }
    .inc-fecha { font-size: 0.75rem; color: var(--ph-gray-500); }
  `],
})
export class VigilanteIncidenciasComponent implements OnInit {
  private readonly service = inject(IncidenciasPortalService);
  private readonly http = inject(HttpClient);
  private readonly snackBar = inject(MatSnackBar);

  readonly cargando = signal(true);
  readonly enviando = signal(false);
  readonly mostrarForm = signal(false);
  readonly incidencias = signal<(IncidenciaListItem & { zona?: string })[]>([]);

  formTitulo = '';
  formDescripcion = '';
  formCategoria = 'SEGURIDAD';
  formUrgencia = 'ALTA';
  formZona = '';

  ngOnInit() { this.cargar(); }

  private cargar(): void {
    this.cargando.set(true);
    this.http.get<{ data: (IncidenciaListItem & { zona?: string })[] }>('/api/v1/incidencias')
      .pipe(map(r => r.data ?? []))
      .subscribe({
        next: d => { this.incidencias.set(d); this.cargando.set(false); },
        error: () => this.cargando.set(false),
      });
  }

  crearIncidencia(): void {
    if (!this.formTitulo.trim()) return;
    this.enviando.set(true);
    const body: Record<string, string> = {
      titulo: this.formTitulo,
      descripcion: this.formDescripcion,
      categoria: this.formCategoria,
      urgencia: this.formUrgencia,
    };
    if (this.formCategoria === 'SEGURIDAD' && this.formZona.trim()) body['zona'] = this.formZona.trim();

    this.http.post<{ data: IncidenciaListItem }>('/api/v1/incidencias', body).subscribe({
      next: () => {
        this.enviando.set(false);
        this.cancelarForm();
        this.cargar();
        this.snackBar.open('Incidencia creada correctamente', 'OK', { duration: 2500 });
      },
      error: () => { this.enviando.set(false); this.snackBar.open('Error al crear la incidencia', 'OK', { duration: 4000 }); },
    });
  }

  cancelarForm(): void {
    this.mostrarForm.set(false);
    this.formTitulo = ''; this.formDescripcion = '';
    this.formCategoria = 'SEGURIDAD'; this.formUrgencia = 'ALTA'; this.formZona = '';
  }

  categoriaLabel(c: string) { return CATEGORIA_LABEL[c] ?? c; }
  urgenciaColor(u: string) { return URGENCIA_COLOR[u] ?? '#6b7280'; }
}
