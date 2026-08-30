import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatButtonModule } from '@angular/material/button';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { AdminService, ParkingActual, CategoriaGasto } from '../services/admin.service';
import { finalize } from 'rxjs';

const MODULO_LABELS: Record<string, string> = {
  FLEX: 'Parking Flex', BARRERAS: 'Control de barreras', REPORTING_AVANZADO: 'Reporting avanzado',
};
const TODOS_MODULOS = ['FLEX', 'BARRERAS', 'REPORTING_AVANZADO'];

@Component({
  selector: 'app-configuracion-admin',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, FormsModule, MatCardModule, MatChipsModule, MatIconModule,
            MatProgressSpinnerModule, MatButtonModule, MatInputModule, MatFormFieldModule, MatSelectModule],
  template: `
    <h1 class="page-title">Configuración del parking</h1>

    @if (cargando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else if (parking()) {
      <div class="config-grid">

        <!-- Datos del parking + edición de plantas -->
        <mat-card>
          <mat-card-header>
            <mat-icon mat-card-avatar>info</mat-icon>
            <mat-card-title>Datos del parking</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <dl class="data-list">
              <dt>ID interno</dt>
              <dd class="mono">{{ parking()!.id }}</dd>
              <dt>Subdominio</dt>
              <dd>{{ parking()!.slug }}.parkinghub.com</dd>
            </dl>

            @if (!editandoPlantas()) {
              <dl class="data-list" style="margin-top: var(--ph-space-2)">
                <dt>Plantas</dt>
                <dd>
                  @if (parking()!.plantas.length > 0) {
                    {{ parking()!.plantas.join(', ') }}
                  } @else {
                    <span class="sin-plantas">Sin plantas configuradas</span>
                  }
                </dd>
              </dl>
              <button mat-stroked-button (click)="abrirPlantas()" class="edit-btn">
                <mat-icon>edit</mat-icon> Editar plantas
              </button>
            } @else {
              <div class="plantas-form">
                <p class="plantas-hint">
                  <mat-icon class="nota-icon">info</mat-icon>
                  Usa enteros: -1 = sótano, 0 = planta baja, 1, 2…
                </p>
                <div class="plantas-chips">
                  @for (planta of plantasEdit(); track planta) {
                    <mat-chip (removed)="quitarPlanta(planta)">
                      Planta {{ planta }}
                      <button matChipRemove><mat-icon>cancel</mat-icon></button>
                    </mat-chip>
                  }
                  @if (plantasEdit().length === 0) {
                    <span class="sin-plantas">Sin plantas</span>
                  }
                </div>
                <div class="plantas-add">
                  <mat-form-field appearance="outline" class="planta-input">
                    <mat-label>Número de planta</mat-label>
                    <input matInput type="number" [(ngModel)]="nuevaPlanta"
                           placeholder="Ej: 0, 1, -1"
                           (keydown.enter)="$event.preventDefault(); agregarPlanta()" />
                  </mat-form-field>
                  <button mat-stroked-button type="button" (click)="agregarPlanta()">
                    <mat-icon>add</mat-icon> Añadir
                  </button>
                </div>
                <div class="fisica-actions">
                  <button mat-flat-button color="primary" [disabled]="guardandoPlantas()" (click)="guardarPlantas()">
                    @if (guardandoPlantas()) { <mat-spinner diameter="18" /> } @else { <mat-icon>save</mat-icon> }
                    Guardar
                  </button>
                  <button mat-button type="button" (click)="editandoPlantas.set(false)">Cancelar</button>
                </div>
              </div>
            }
          </mat-card-content>
        </mat-card>

        <!-- Características físicas -->
        <mat-card>
          <mat-card-header>
            <mat-icon mat-card-avatar>straighten</mat-icon>
            <mat-card-title>Características físicas</mat-card-title>
            <mat-card-subtitle>Visibles en el catálogo público</mat-card-subtitle>
          </mat-card-header>
          <mat-card-content>
            @if (!editandoFisica()) {
              <dl class="data-list">
                <dt>Altura máxima</dt>
                <dd>{{ parking()!.alturaMaximaMetros != null ? (parking()!.alturaMaximaMetros + ' m') : 'No especificada' }}</dd>
                <dt>Ancho máximo</dt>
                <dd>{{ parking()!.anchoMaximoMetros != null ? (parking()!.anchoMaximoMetros + ' m') : 'No especificado' }}</dd>
              </dl>
              <button mat-stroked-button (click)="editandoFisica.set(true)" class="edit-btn">
                <mat-icon>edit</mat-icon> Editar
              </button>
            } @else {
              <form [formGroup]="fisicaForm" (ngSubmit)="guardarFisica()" class="fisica-form">
                <mat-form-field appearance="outline">
                  <mat-label>Altura máxima (m)</mat-label>
                  <input matInput type="number" step="0.05" min="0" formControlName="alturaMaximaMetros"
                         placeholder="Ej: 2.10" />
                  <mat-hint>Altura libre de entrada en metros</mat-hint>
                </mat-form-field>
                <mat-form-field appearance="outline">
                  <mat-label>Ancho máximo (m)</mat-label>
                  <input matInput type="number" step="0.05" min="0" formControlName="anchoMaximoMetros"
                         placeholder="Ej: 2.40" />
                  <mat-hint>Ancho máximo del vano en metros</mat-hint>
                </mat-form-field>
                <div class="fisica-actions">
                  <button mat-flat-button color="primary" type="submit" [disabled]="guardandoFisica()">
                    @if (guardandoFisica()) { <mat-spinner diameter="18" /> } @else { <mat-icon>save</mat-icon> }
                    Guardar
                  </button>
                  <button mat-button type="button" (click)="cancelarFisica()">Cancelar</button>
                </div>
              </form>
            }
          </mat-card-content>
        </mat-card>

        <!-- Nomenclatura de plazas -->
        <mat-card>
          <mat-card-header>
            <mat-icon mat-card-avatar>tag</mat-icon>
            <mat-card-title>Nomenclatura de plazas</mat-card-title>
            <mat-card-subtitle>Formato del número de plaza</mat-card-subtitle>
          </mat-card-header>
          <mat-card-content>
            @if (!editandoNom()) {
              <dl class="data-list">
                <dt>Prefijo</dt>
                <dd>{{ parking()!.prefijoPlaza || '(ninguno)' }}</dd>
                <dt>Separador</dt>
                <dd>{{ parking()!.separadorPlaza ? ('"' + parking()!.separadorPlaza + '"') : '(ninguno)' }}</dd>
                <dt>Dígitos mínimos</dt>
                <dd>{{ parking()!.digitosPlaza ? parking()!.digitosPlaza : 'Sin relleno' }}</dd>
                <dt>Ejemplo (plaza 5)</dt>
                <dd class="mono preview-ejemplo">{{ ejemploNomActual() }}</dd>
              </dl>
              <button mat-stroked-button (click)="abrirNom()" class="edit-btn">
                <mat-icon>edit</mat-icon> Editar
              </button>
            } @else {
              <div class="nom-form">
                <mat-form-field appearance="outline">
                  <mat-label>Prefijo (opcional)</mat-label>
                  <input matInput maxlength="10" placeholder="Ej: P"
                         [ngModel]="nomPrefijo()"
                         (ngModelChange)="nomPrefijo.set($event)" />
                  <mat-hint>Máx. 10 caracteres</mat-hint>
                </mat-form-field>
                <mat-form-field appearance="outline">
                  <mat-label>Separador (opcional)</mat-label>
                  <input matInput maxlength="2" placeholder="Ej: -"
                         [ngModel]="nomSep()"
                         (ngModelChange)="nomSep.set($event)" />
                  <mat-hint>Máx. 2 caracteres</mat-hint>
                </mat-form-field>
                <mat-form-field appearance="outline">
                  <mat-label>Dígitos mínimos</mat-label>
                  <input matInput type="number" min="0" max="6"
                         [ngModel]="nomDigitos()"
                         (ngModelChange)="nomDigitos.set(+$event)" />
                  <mat-hint>0 = sin relleno, 3 = 001, 002…</mat-hint>
                </mat-form-field>
                <div class="nom-preview">
                  <span class="nom-preview-label">Vista previa (plaza 5):</span>
                  <span class="mono nom-preview-value">{{ previewNomenclatura() }}</span>
                </div>
                <div class="fisica-actions">
                  <button mat-flat-button color="primary" [disabled]="guardandoNom()" (click)="guardarNomenclatura()">
                    @if (guardandoNom()) { <mat-spinner diameter="18" /> } @else { <mat-icon>save</mat-icon> }
                    Guardar
                  </button>
                  <button mat-button type="button" (click)="editandoNom.set(false)">Cancelar</button>
                </div>
              </div>
            }
          </mat-card-content>
        </mat-card>

        <mat-card>
          <mat-card-header>
            <mat-icon mat-card-avatar>extension</mat-icon>
            <mat-card-title>Módulos premium</mat-card-title>
            <mat-card-subtitle>Activados por el administrador de la plataforma</mat-card-subtitle>
          </mat-card-header>
          <mat-card-content>
            <div class="modulos-list">
              @for (m of todosModulos; track m) {
                <div class="modulo-item">
                  <mat-chip [class]="isActivo(m) ? 'modulo-activo' : 'modulo-inactivo'">
                    <mat-icon matChipAvatar>{{ isActivo(m) ? 'check_circle' : 'radio_button_unchecked' }}</mat-icon>
                    {{ moduloLabel(m) }}
                  </mat-chip>
                  <span class="modulo-estado">{{ isActivo(m) ? 'Activo' : 'Inactivo' }}</span>
                </div>
              }
            </div>
            <p class="modulos-nota">
              <mat-icon class="nota-icon">info</mat-icon>
              Para activar o desactivar módulos, contacta con el administrador de ParkingHub.
            </p>
          </mat-card-content>
        </mat-card>

        <!-- Generar plazas -->
        <mat-card class="bulk-card">
          <mat-card-header>
            <mat-icon mat-card-avatar>add_road</mat-icon>
            <mat-card-title>Generar plazas</mat-card-title>
            <mat-card-subtitle>Crea plazas en bloque con la nomenclatura configurada</mat-card-subtitle>
          </mat-card-header>
          <mat-card-content>
            <form [formGroup]="bulkForm" class="bulk-form">
              <mat-form-field appearance="outline">
                <mat-label>Desde (número)</mat-label>
                <input matInput type="number" min="1" formControlName="desde" />
              </mat-form-field>
              <mat-form-field appearance="outline">
                <mat-label>Hasta (número)</mat-label>
                <input matInput type="number" min="1" formControlName="hasta" />
              </mat-form-field>
              @if (parking()!.plantas.length > 0) {
                <mat-form-field appearance="outline">
                  <mat-label>Planta (opcional)</mat-label>
                  <mat-select formControlName="planta">
                    <mat-option [value]="null">Sin planta</mat-option>
                    @for (p of parking()!.plantas; track p) {
                      <mat-option [value]="p">Planta {{ p }}</mat-option>
                    }
                  </mat-select>
                </mat-form-field>
              }
              <div class="bulk-actions">
                <button mat-stroked-button type="button"
                        [disabled]="bulkForm.invalid || cargandoPreview()"
                        (click)="previsualizarBulk()">
                  @if (cargandoPreview()) { <mat-spinner diameter="18" /> } @else { <mat-icon>preview</mat-icon> }
                  Previsualizar
                </button>
                <button mat-flat-button color="primary" type="button"
                        [disabled]="bulkForm.invalid || creando() || !previewResult()"
                        (click)="confirmarBulk()">
                  @if (creando()) { <mat-spinner diameter="18" /> } @else { <mat-icon>check</mat-icon> }
                  Confirmar y crear
                </button>
              </div>
            </form>

            @if (previewResult()) {
              <div class="bulk-preview-wrap">
                @if (previewResult()!.colisiones.length > 0) {
                  <div class="bulk-aviso">
                    <mat-icon>warning</mat-icon>
                    {{ previewResult()!.colisiones.length }} plaza(s) ya existen y se saltarán:
                    <span class="colision-list">{{ previewResult()!.colisiones.join(', ') }}</span>
                  </div>
                }
                @if (previewResult()!.numerosACrear.length > 0) {
                  <p class="bulk-preview-label">Se crearán {{ previewResult()!.numerosACrear.length }} plaza(s):</p>
                  <div class="bulk-chips">
                    @for (n of previewResult()!.numerosACrear.slice(0, 50); track n) {
                      <mat-chip>{{ n }}</mat-chip>
                    }
                    @if (previewResult()!.numerosACrear.length > 50) {
                      <mat-chip>+{{ previewResult()!.numerosACrear.length - 50 }} más…</mat-chip>
                    }
                  </div>
                } @else {
                  <p class="bulk-empty">Todas las plazas del rango ya existen.</p>
                }
              </div>
            }

            @if (bulkResultMsg()) {
              <div class="bulk-ok">
                <mat-icon>check_circle</mat-icon> {{ bulkResultMsg() }}
              </div>
            }
          </mat-card-content>
        </mat-card>

        <!-- Categorías de gasto -->
        <mat-card class="cat-card">
          <mat-card-header>
            <mat-icon mat-card-avatar>category</mat-icon>
            <mat-card-title>Categorías de gasto</mat-card-title>
            <mat-card-subtitle>Clasifica los gastos de la comunidad</mat-card-subtitle>
          </mat-card-header>
          <mat-card-content>

            @if (cargandoCat()) {
              <div class="spinner-wrap"><mat-spinner diameter="32" /></div>
            } @else {
              <div class="cat-list">
                @for (cat of categorias(); track cat.id) {
                  <div class="cat-row">
                    <mat-chip [class]="cat.activa ? 'chip-activa' : 'chip-inactiva'">{{ cat.nombre }}</mat-chip>
                    @if (cat.descripcion) {
                      <span class="cat-desc">{{ cat.descripcion }}</span>
                    }
                    <button mat-icon-button
                            [title]="cat.activa ? 'Archivar' : 'Activar'"
                            (click)="toggleCategoria(cat)">
                      <mat-icon>{{ cat.activa ? 'archive' : 'unarchive' }}</mat-icon>
                    </button>
                  </div>
                }
                @if (categorias().length === 0) {
                  <p class="cat-empty">Sin categorías. Añade la primera.</p>
                }
              </div>

              <form [formGroup]="catForm" (ngSubmit)="crearCategoria()" class="cat-form">
                <mat-form-field appearance="outline" class="cat-nombre">
                  <mat-label>Nueva categoría</mat-label>
                  <input matInput formControlName="nombre" placeholder="Ej: Mantenimiento" />
                </mat-form-field>
                <mat-form-field appearance="outline" class="cat-desc-field">
                  <mat-label>Descripción (opcional)</mat-label>
                  <input matInput formControlName="descripcion" />
                </mat-form-field>
                <button mat-flat-button color="primary" type="submit"
                        [disabled]="catForm.invalid || guardandoCat()">
                  <mat-icon>add</mat-icon> Añadir
                </button>
              </form>
            }

          </mat-card-content>
        </mat-card>

      </div>
    }
  `,
  styles: [`
    .page-title { font-size: 1.5rem; font-weight: 700; margin: 0 0 var(--ph-space-6); }
    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-8); }

    .config-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(340px, 1fr)); gap: var(--ph-space-4); }

    .data-list { margin: var(--ph-space-3) 0 0; display: grid; grid-template-columns: auto 1fr; gap: var(--ph-space-1) var(--ph-space-3); align-items: baseline; }
    dt { font-size: 0.8rem; color: var(--ph-gray-500); font-weight: 600; text-transform: uppercase; letter-spacing: 0.05em; }
    dd { margin: 0; font-size: 0.95rem; }
    .mono { font-family: monospace; font-size: 0.8rem; color: var(--ph-gray-600); }
    .preview-ejemplo { font-size: 1rem; color: var(--ph-primary, #1976d2); font-weight: 600; }
    .sin-plantas { color: var(--ph-gray-400); font-style: italic; }

    .modulos-list { display: flex; flex-direction: column; gap: var(--ph-space-2); margin: var(--ph-space-3) 0; }
    .modulo-item { display: flex; align-items: center; gap: var(--ph-space-2); }
    .modulo-estado { font-size: 0.8rem; color: var(--ph-gray-500); }
    .modulo-activo { --mdc-chip-label-text-color: #16a34a; background: #dcfce7 !important; }
    .modulo-inactivo { --mdc-chip-label-text-color: var(--ph-gray-500); background: var(--ph-gray-100) !important; }

    .modulos-nota { display: flex; align-items: center; gap: var(--ph-space-1); font-size: 0.8rem; color: var(--ph-gray-500); margin: var(--ph-space-2) 0 0; }
    .nota-icon { font-size: 1rem; vertical-align: middle; }

    .cat-card { grid-column: 1 / -1; }
    .cat-list { display: flex; flex-direction: column; gap: var(--ph-space-2); margin-bottom: var(--ph-space-4); }
    .cat-row { display: flex; align-items: center; gap: var(--ph-space-2); }
    .cat-desc { font-size: 0.82rem; color: var(--ph-gray-500); flex: 1; }
    .cat-empty { color: var(--ph-gray-400); font-size: 0.9rem; }
    .chip-activa { --mdc-chip-label-text-color: #16a34a; background: #dcfce7 !important; }
    .chip-inactiva { --mdc-chip-label-text-color: var(--ph-gray-400); background: var(--ph-gray-100) !important; text-decoration: line-through; }
    .cat-form { display: flex; gap: var(--ph-space-2); align-items: flex-start; flex-wrap: wrap; }
    .cat-nombre { flex: 0 0 220px; }
    .cat-desc-field { flex: 1 1 280px; }

    .edit-btn { margin-top: var(--ph-space-2); }
    .fisica-form { display: flex; flex-direction: column; gap: var(--ph-space-2); margin-top: var(--ph-space-2); }
    .fisica-actions { display: flex; gap: var(--ph-space-2); align-items: center; }

    /* Plantas */
    .plantas-form { display: flex; flex-direction: column; gap: var(--ph-space-3); margin-top: var(--ph-space-2); }
    .plantas-hint { display: flex; align-items: center; gap: var(--ph-space-1); font-size: 0.8rem; color: var(--ph-gray-500); margin: 0; }
    .plantas-chips { display: flex; flex-wrap: wrap; gap: 6px; min-height: 36px; align-items: center; }
    .plantas-add { display: flex; gap: var(--ph-space-2); align-items: flex-start; }
    .planta-input { width: 160px; }

    /* Nomenclatura */
    .nom-form { display: flex; flex-direction: column; gap: var(--ph-space-2); margin-top: var(--ph-space-2); }
    .nom-preview { display: flex; align-items: baseline; gap: var(--ph-space-2); padding: var(--ph-space-2) var(--ph-space-3); background: var(--ph-gray-50, #f9fafb); border-radius: 8px; }
    .nom-preview-label { font-size: 0.82rem; color: var(--ph-gray-500); }
    .nom-preview-value { font-size: 1.1rem; color: var(--ph-primary, #1976d2); font-weight: 700; }

    /* Bulk */
    .bulk-card { grid-column: 1 / -1; }
    .bulk-form { display: flex; gap: var(--ph-space-3); align-items: flex-start; flex-wrap: wrap; margin-top: var(--ph-space-2); }
    .bulk-actions { display: flex; gap: var(--ph-space-2); align-items: center; padding-top: 4px; }
    .bulk-preview-wrap { margin-top: var(--ph-space-4); }
    .bulk-aviso { display: flex; align-items: flex-start; gap: var(--ph-space-1); padding: var(--ph-space-3); background: #fefce8; border: 1px solid #fde047; border-radius: 8px; font-size: 0.88rem; color: #713f12; margin-bottom: var(--ph-space-3); }
    .colision-list { font-family: monospace; }
    .bulk-preview-label { font-size: 0.85rem; color: var(--ph-gray-600); margin: 0 0 var(--ph-space-2); }
    .bulk-chips { display: flex; flex-wrap: wrap; gap: 6px; }
    .bulk-empty { color: var(--ph-gray-400); font-size: 0.9rem; }
    .bulk-ok { display: flex; align-items: center; gap: var(--ph-space-1); margin-top: var(--ph-space-4); padding: var(--ph-space-2) var(--ph-space-3); background: #dcfce7; border-radius: 8px; color: #16a34a; font-weight: 600; }
  `],
})
export class ConfiguracionAdminComponent implements OnInit {
  private readonly adminService = inject(AdminService);
  private readonly fb = inject(FormBuilder);

  readonly cargando = signal(true);
  readonly parking = signal<ParkingActual | null>(null);
  readonly todosModulos = TODOS_MODULOS;

  // ── Plantas ─────────────────────────────────────────────────────
  readonly editandoPlantas = signal(false);
  readonly guardandoPlantas = signal(false);
  readonly plantasEdit = signal<number[]>([]);
  nuevaPlanta = '';

  // ── Características físicas ─────────────────────────────────────
  readonly editandoFisica = signal(false);
  readonly guardandoFisica = signal(false);

  readonly fisicaForm = this.fb.group({
    alturaMaximaMetros: [null as number | null],
    anchoMaximoMetros: [null as number | null],
  });

  // ── Nomenclatura ────────────────────────────────────────────────
  readonly editandoNom = signal(false);
  readonly guardandoNom = signal(false);

  // Signals para que computed() los trackee
  readonly nomPrefijo = signal('');
  readonly nomSep = signal('');
  readonly nomDigitos = signal(0);

  readonly previewNomenclatura = computed(() => {
    const prefijo = this.nomPrefijo();
    const sep = this.nomSep();
    const digitos = this.nomDigitos();
    const numStr = digitos > 0 ? '5'.padStart(digitos, '0') : '5';
    return prefijo === '' ? numStr : `${prefijo}${sep}${numStr}`;
  });

  readonly ejemploNomActual = computed(() => {
    const p = this.parking();
    if (!p) return '5';
    const prefijo = p.prefijoPlaza ?? '';
    const sep = p.separadorPlaza ?? '';
    const digitos = p.digitosPlaza ?? 0;
    const numStr = digitos > 0 ? '5'.padStart(digitos, '0') : '5';
    return prefijo === '' ? numStr : `${prefijo}${sep}${numStr}`;
  });

  // ── Bulk ────────────────────────────────────────────────────────
  readonly cargandoPreview = signal(false);
  readonly creando = signal(false);
  readonly previewResult = signal<{ numerosACrear: string[]; colisiones: string[] } | null>(null);
  readonly bulkResultMsg = signal<string | null>(null);

  readonly bulkForm = this.fb.group({
    desde: [1, [Validators.required, Validators.min(1)]],
    hasta: [10, [Validators.required, Validators.min(1)]],
    planta: [null as number | null],
  });

  // ── Categorías de gasto ─────────────────────────────────────────
  readonly categorias = signal<CategoriaGasto[]>([]);
  readonly cargandoCat = signal(true);
  readonly guardandoCat = signal(false);

  readonly catForm = this.fb.nonNullable.group({
    nombre: ['', [Validators.required, Validators.maxLength(100)]],
    descripcion: [''],
  });

  ngOnInit(): void {
    this.adminService.getParkingActual().subscribe({
      next: p => {
        this.parking.set(p);
        this.cargando.set(false);
        this.fisicaForm.patchValue({
          alturaMaximaMetros: p.alturaMaximaMetros,
          anchoMaximoMetros: p.anchoMaximoMetros,
        });
      },
      error: () => this.cargando.set(false),
    });
    this.cargarCategorias();
  }

  // ── Plantas ─────────────────────────────────────────────────────
  abrirPlantas(): void {
    this.plantasEdit.set([...this.parking()!.plantas].sort((a, b) => a - b));
    this.nuevaPlanta = '';
    this.editandoPlantas.set(true);
  }

  agregarPlanta(): void {
    const n = parseInt(this.nuevaPlanta, 10);
    if (isNaN(n)) return;
    if (this.plantasEdit().includes(n)) return;
    this.plantasEdit.update(list => [...list, n].sort((a, b) => a - b));
    this.nuevaPlanta = '';
  }

  quitarPlanta(planta: number): void {
    this.plantasEdit.update(list => list.filter(p => p !== planta));
  }

  guardarPlantas(): void {
    this.guardandoPlantas.set(true);
    this.adminService.updateParkingFisica({ plantas: this.plantasEdit() }).pipe(
      finalize(() => this.guardandoPlantas.set(false))
    ).subscribe({
      next: p => {
        this.parking.set(p);
        this.editandoPlantas.set(false);
      },
    });
  }

  // ── Física ──────────────────────────────────────────────────────
  guardarFisica(): void {
    const { alturaMaximaMetros, anchoMaximoMetros } = this.fisicaForm.getRawValue();
    this.guardandoFisica.set(true);
    this.adminService.updateParkingFisica({ alturaMaximaMetros, anchoMaximoMetros }).pipe(
      finalize(() => this.guardandoFisica.set(false))
    ).subscribe({
      next: p => {
        this.parking.set(p);
        this.editandoFisica.set(false);
      },
    });
  }

  cancelarFisica(): void {
    const p = this.parking();
    if (p) {
      this.fisicaForm.patchValue({
        alturaMaximaMetros: p.alturaMaximaMetros,
        anchoMaximoMetros: p.anchoMaximoMetros,
      });
    }
    this.editandoFisica.set(false);
  }

  // ── Nomenclatura ────────────────────────────────────────────────
  abrirNom(): void {
    const p = this.parking();
    this.nomPrefijo.set(p?.prefijoPlaza ?? '');
    this.nomSep.set(p?.separadorPlaza ?? '');
    this.nomDigitos.set(p?.digitosPlaza ?? 0);
    this.editandoNom.set(true);
  }

  guardarNomenclatura(): void {
    this.guardandoNom.set(true);
    this.adminService.updateParkingFisica({
      prefijoPlaza: this.nomPrefijo() || null,
      separadorPlaza: this.nomSep() || null,
      digitosPlaza: this.nomDigitos(),
    }).pipe(finalize(() => this.guardandoNom.set(false))).subscribe({
      next: p => {
        this.parking.set(p);
        this.editandoNom.set(false);
        this.previewResult.set(null);
      },
    });
  }

  // ── Bulk ────────────────────────────────────────────────────────
  previsualizarBulk(): void {
    const { desde, hasta, planta } = this.bulkForm.getRawValue();
    if (desde == null || hasta == null) return;
    this.cargandoPreview.set(true);
    this.bulkResultMsg.set(null);
    this.previewResult.set(null);
    this.adminService.previewBulk(desde, hasta, planta ?? undefined).pipe(
      finalize(() => this.cargandoPreview.set(false))
    ).subscribe({
      next: r => this.previewResult.set(r),
    });
  }

  confirmarBulk(): void {
    const { desde, hasta, planta } = this.bulkForm.getRawValue();
    if (desde == null || hasta == null) return;
    this.creando.set(true);
    this.adminService.crearBulk(desde, hasta, planta ?? undefined).pipe(
      finalize(() => this.creando.set(false))
    ).subscribe({
      next: r => {
        this.bulkResultMsg.set(`✓ ${r.creadas} plaza(s) creadas, ${r.saltadas} ya existían.`);
        this.previewResult.set(null);
        this.bulkForm.reset({ desde: 1, hasta: 10, planta: null });
      },
    });
  }

  // ── Categorías ──────────────────────────────────────────────────
  private cargarCategorias(): void {
    this.cargandoCat.set(true);
    this.adminService.getCategorias().subscribe({
      next: cats => { this.categorias.set(cats); this.cargandoCat.set(false); },
      error: () => this.cargandoCat.set(false),
    });
  }

  crearCategoria(): void {
    if (this.catForm.invalid) return;
    const { nombre, descripcion } = this.catForm.getRawValue();
    this.guardandoCat.set(true);
    this.adminService.createCategoria({ nombre, descripcion: descripcion || undefined }).pipe(
      finalize(() => this.guardandoCat.set(false))
    ).subscribe({
      next: cat => {
        this.categorias.update(list => [...list, cat]);
        this.catForm.reset();
      },
    });
  }

  toggleCategoria(cat: CategoriaGasto): void {
    this.adminService.updateCategoria(cat.id, { activa: !cat.activa }).subscribe({
      next: updated => this.categorias.update(list => list.map(c => c.id === updated.id ? updated : c)),
    });
  }

  isActivo(modulo: string): boolean {
    return this.parking()?.modulosActivos.includes(modulo) ?? false;
  }

  moduloLabel(m: string): string { return MODULO_LABELS[m] ?? m; }
}
