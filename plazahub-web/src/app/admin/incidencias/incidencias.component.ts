import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { HttpClient } from '@angular/common/http';
import { map } from 'rxjs/operators';
import { finalize } from 'rxjs';

interface IncidenciaAdmin {
  id: string;
  titulo: string;
  descripcion: string;
  categoria: string;
  urgencia: string;
  estado: string;
  creadaEn: string;
  totalAdjuntos: number;
  reportadaPor: string;
  motivoResolucion?: string;
  fechaResolucion?: string;
  cerradoPorNombre?: string;
  zona?: string;
}

interface CierreActivo { incId: string; nuevoEstado: string; }

const URGENCIA_ORDER: Record<string, number> = { ALTA: 0, MEDIA: 1, BAJA: 2 };
const ESTADOS_INC = ['ABIERTA', 'EN_PROGRESO', 'RESUELTA', 'CERRADA'];
const CATEGORIAS = ['AVERIA', 'SEGURIDAD', 'LIMPIEZA', 'ACCESO', 'OTRA'];
const URGENCIAS_FORM = ['BAJA', 'MEDIA', 'ALTA', 'URGENTE'];
const ESTADOS_CIERRE = new Set(['RESUELTA', 'CERRADA']);

@Component({
  selector: 'app-incidencias-admin',
  standalone: true,
  imports: [
    CommonModule, DatePipe, FormsModule, ReactiveFormsModule, MatCardModule, MatButtonModule, MatChipsModule,
    MatIconModule, MatSelectModule, MatFormFieldModule, MatInputModule, MatSnackBarModule, MatProgressSpinnerModule,
  ],
  template: `
    <div class="page-header">
      <h1 class="page-title">Incidencias</h1>
      <div class="header-right">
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
        <button mat-raised-button color="primary" (click)="mostrarForm.set(!mostrarForm())">
          <mat-icon>add</mat-icon> Nueva incidencia
        </button>
      </div>
    </div>

    @if (mostrarForm()) {
      <mat-card class="form-card">
        <mat-card-header><mat-card-title>Nueva incidencia</mat-card-title></mat-card-header>
        <mat-card-content>
          <form [formGroup]="form" (ngSubmit)="crearIncidencia()" class="form-fields">
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Título</mat-label>
              <input matInput formControlName="titulo" placeholder="Describe brevemente el problema" />
              @if (form.get('titulo')?.errors?.['required'] && form.get('titulo')?.touched) {
                <mat-error>El título es obligatorio</mat-error>
              }
            </mat-form-field>
            <div class="form-row-2">
              <mat-form-field appearance="outline">
                <mat-label>Categoría</mat-label>
                <mat-select formControlName="categoria">
                  @for (c of categorias; track c) { <mat-option [value]="c">{{ c }}</mat-option> }
                </mat-select>
              </mat-form-field>
              <mat-form-field appearance="outline">
                <mat-label>Urgencia</mat-label>
                <mat-select formControlName="urgencia">
                  @for (u of urgenciasForm; track u) { <mat-option [value]="u">{{ u }}</mat-option> }
                </mat-select>
              </mat-form-field>
            </div>
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Descripción</mat-label>
              <textarea matInput formControlName="descripcion" rows="4"
                placeholder="Explica el problema con el mayor detalle posible"></textarea>
              @if (form.get('descripcion')?.errors?.['required'] && form.get('descripcion')?.touched) {
                <mat-error>La descripción es obligatoria</mat-error>
              }
            </mat-form-field>
            @if (form.get('categoria')?.value === 'SEGURIDAD') {
              <mat-form-field appearance="outline" class="full-width">
                <mat-label>Zona (opcional)</mat-label>
                <input matInput formControlName="zona" placeholder="Ej: Planta -2, acceso norte" maxlength="200" />
              </mat-form-field>
            }
            <div class="form-actions">
              <button mat-button type="button" (click)="cancelarForm()">Cancelar</button>
              <button mat-raised-button color="primary" type="submit" [disabled]="enviando()">
                @if (enviando()) { <mat-spinner diameter="18" /> } @else { Registrar incidencia }
              </button>
            </div>
          </form>
        </mat-card-content>
      </mat-card>
    }

    @if (cargando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else if (filtradas().length === 0) {
      <p class="empty-state">No hay incidencias con ese filtro.</p>
    } @else {
      <div class="incidencias-list ph-list-animated">
        @for (inc of filtradas(); track inc.id) {
          <mat-card class="inc-card ph-card-interactive" [class.urgente]="inc.urgencia === 'ALTA'">
            <mat-card-content>
              <div class="inc-header">
                <div class="inc-info">
                  <div class="inc-titulo-row">
                    <mat-chip [class]="'urgencia-' + inc.urgencia.toLowerCase()" [class.urgente-pulse]="inc.urgencia === 'URGENTE'">{{ inc.urgencia }}</mat-chip>
                    <span class="inc-titulo">{{ inc.titulo }}</span>
                  </div>
                  <span class="inc-cat">{{ inc.categoria }}</span>
                  @if (inc.categoria === 'SEGURIDAD' && inc.zona) {
                    <div class="zona-info"><mat-icon>place</mat-icon> {{ inc.zona }}</div>
                  }
                  <p class="inc-desc">{{ inc.descripcion }}</p>
                  <span class="inc-meta">Reportada por: {{ inc.reportadaPor }} · {{ inc.creadaEn | date:'dd/MM/yyyy' }}</span>
                  @if (inc.motivoResolucion) {
                    <div class="resolucion-info">
                      <mat-icon class="res-icon">check_circle</mat-icon>
                      <span>{{ inc.motivoResolucion }}</span>
                      @if (inc.cerradoPorNombre) { <span class="res-por">— {{ inc.cerradoPorNombre }}</span> }
                      @if (inc.fechaResolucion) { <span class="res-fecha">{{ inc.fechaResolucion | date:'dd/MM/yyyy' }}</span> }
                    </div>
                  }
                </div>
                <div class="inc-estado-wrap">
                  @if (esCierreActivo(inc.id)) {
                    <!-- motivo form inline -->
                  } @else {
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
    .page-header { display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: var(--ph-space-6); flex-wrap: wrap; gap: var(--ph-space-3); }
    .page-title { font-size: 1.5rem; font-weight: 700; margin: 0; }
    .header-right { display: flex; align-items: center; gap: var(--ph-space-3); flex-wrap: wrap; }
    .filtros { display: flex; gap: var(--ph-space-2); flex-wrap: wrap; }
    .filtro-select { min-width: 150px; }
    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-8); }
    .empty-state { color: var(--ph-gray-500); }

    .form-card { margin-bottom: var(--ph-space-4); }
    .form-fields { display: flex; flex-direction: column; gap: var(--ph-space-3); padding-top: var(--ph-space-2); }
    .full-width { width: 100%; }
    .form-row-2 { display: grid; grid-template-columns: 1fr 1fr; gap: var(--ph-space-3); }
    .form-actions { display: flex; justify-content: flex-end; gap: var(--ph-space-2); }

    .incidencias-list { display: flex; flex-direction: column; gap: var(--ph-space-3); }
    .inc-card mat-card-content { padding: var(--ph-space-4); }
    .inc-card.urgente { border-left: 4px solid #dc2626; }
    .inc-header { display: flex; justify-content: space-between; align-items: flex-start; gap: var(--ph-space-3); }
    .inc-info { flex: 1; display: flex; flex-direction: column; gap: var(--ph-space-1); }
    .inc-titulo-row { display: flex; align-items: center; gap: var(--ph-space-2); }
    .inc-titulo { font-weight: 700; font-size: 1rem; }
    .inc-cat { font-size: 0.8rem; color: var(--ph-gray-500); }
    .zona-info { display: flex; align-items: center; gap: 3px; font-size: 0.8rem; color: var(--ph-gray-600); mat-icon { font-size: 14px; width: 14px; height: 14px; } }
    .inc-desc { margin: 0; font-size: 0.875rem; color: var(--ph-gray-700); }
    .inc-meta { font-size: 0.75rem; color: var(--ph-gray-400); }
    .inc-estado-wrap { flex-shrink: 0; }
    .estado-select { min-width: 160px; }

    .resolucion-info { display: flex; align-items: center; gap: var(--ph-space-1); font-size: 0.8rem; color: var(--ph-gray-600); flex-wrap: wrap; margin-top: 4px; }
    .res-icon { font-size: 0.9rem; width: 0.9rem; height: 0.9rem; color: #10b981; }
    .res-por { font-style: italic; }
    .res-fecha { color: var(--ph-gray-400); }

    .cierre-panel { margin-top: var(--ph-space-3); padding: var(--ph-space-3); background: #fef9c3; border: 1px solid #fde047; border-radius: var(--ph-radius-md); display: flex; flex-direction: column; gap: var(--ph-space-2); }
    .cierre-hint { display: flex; align-items: center; gap: var(--ph-space-1); margin: 0; font-size: 0.875rem; color: #92400e; mat-icon { font-size: 1rem; width: 1rem; height: 1rem; } }
    .cierre-actions { display: flex; justify-content: flex-end; gap: var(--ph-space-2); }

    .urgencia-alta { --mdc-chip-label-text-color: #dc2626; background: #fee2e2 !important; }
    .urgencia-media { --mdc-chip-label-text-color: #b45309; background: #fef3c7 !important; }
    .urgencia-baja { --mdc-chip-label-text-color: #16a34a; background: #dcfce7 !important; }
    .urgencia-urgente { --mdc-chip-label-text-color: #6d28d9; background: #ede9fe !important; }
  `],
})
export class IncidenciasAdminComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly snackBar = inject(MatSnackBar);
  private readonly fb = inject(FormBuilder);

  readonly cargando = signal(true);
  readonly incidencias = signal<IncidenciaAdmin[]>([]);
  readonly filtradas = signal<IncidenciaAdmin[]>([]);
  readonly procesando = signal<Record<string, boolean>>({});
  readonly mostrarForm = signal(false);
  readonly enviando = signal(false);
  readonly cierreActivo = signal<CierreActivo | null>(null);
  readonly estadosInc = ESTADOS_INC;
  readonly categorias = CATEGORIAS;
  readonly urgenciasForm = URGENCIAS_FORM;
  filtroEstado = '';
  filtroUrgencia = '';
  motivoText = '';

  readonly form = this.fb.group({
    titulo:      ['', Validators.required],
    descripcion: ['', Validators.required],
    categoria:   ['AVERIA', Validators.required],
    urgencia:    ['MEDIA', Validators.required],
    zona:        [''],
  });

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

  crearIncidencia(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.enviando.set(true);
    const raw = this.form.getRawValue();
    const body: Record<string, unknown> = {
      titulo: raw.titulo,
      descripcion: raw.descripcion,
      categoria: raw.categoria,
      urgencia: raw.urgencia,
    };
    if (raw.categoria === 'SEGURIDAD' && raw.zona?.trim()) {
      body['zona'] = raw.zona.trim();
    }
    this.http.post('/api/v1/incidencias', body).pipe(
      finalize(() => this.enviando.set(false))
    ).subscribe({
      next: () => {
        this.snackBar.open('Incidencia registrada correctamente', 'OK', { duration: 3000 });
        this.cancelarForm();
        this.cargar();
      },
      error: () => this.snackBar.open('Error al crear la incidencia', 'OK', { duration: 4000 }),
    });
  }

  cancelarForm(): void {
    this.mostrarForm.set(false);
    this.form.reset({ titulo: '', descripcion: '', categoria: 'AVERIA', urgencia: 'MEDIA', zona: '' });
  }

  onEstadoChange(inc: IncidenciaAdmin, nuevoEstado: string): void {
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

  confirmarCierre(inc: IncidenciaAdmin): void {
    const cierre = this.cierreActivo();
    if (!cierre || !this.motivoText.trim()) return;
    this.cierreActivo.set(null);
    this.actualizarEstado(inc, cierre.nuevoEstado, this.motivoText.trim());
    this.motivoText = '';
  }

  private actualizarEstado(inc: IncidenciaAdmin, nuevoEstado: string, motivoResolucion: string | undefined): void {
    this.procesando.update(m => ({ ...m, [inc.id]: true }));
    const body: Record<string, string> = { estado: nuevoEstado };
    if (motivoResolucion) body['motivoResolucion'] = motivoResolucion;
    this.http.patch(`/api/v1/incidencias/${inc.id}`, body).subscribe({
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
