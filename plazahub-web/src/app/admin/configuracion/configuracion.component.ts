import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatButtonModule } from '@angular/material/button';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { AdminService, ParkingActual, CategoriaGasto } from '../services/admin.service';
import { finalize } from 'rxjs';

const MODULO_LABELS: Record<string, string> = {
  FLEX: 'Parking Flex', BARRERAS: 'Control de barreras', REPORTING_AVANZADO: 'Reporting avanzado',
};
const TODOS_MODULOS = ['FLEX', 'BARRERAS', 'REPORTING_AVANZADO'];

@Component({
  selector: 'app-configuracion-admin',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, MatCardModule, MatChipsModule, MatIconModule,
            MatProgressSpinnerModule, MatButtonModule, MatInputModule, MatFormFieldModule],
  template: `
    <h1 class="page-title">Configuración del parking</h1>

    @if (cargando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else if (parking()) {
      <div class="config-grid">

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
              <dt>Plantas configuradas</dt>
              <dd>{{ parking()!.plantas.length }} planta(s): {{ parking()!.plantas.join(', ') }}</dd>
            </dl>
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

    .modulos-list { display: flex; flex-direction: column; gap: var(--ph-space-2); margin: var(--ph-space-3) 0; }
    .modulo-item { display: flex; align-items: center; gap: var(--ph-space-2); }
    .modulo-estado { font-size: 0.8rem; color: var(--ph-gray-500); }
    .modulo-activo { --mdc-chip-label-text-color: #16a34a; background: #dcfce7 !important; }
    .modulo-inactivo { --mdc-chip-label-text-color: var(--ph-gray-500); background: var(--ph-gray-100) !important; }

    .modulos-nota { display: flex; align-items: center; gap: var(--ph-space-1); font-size: 0.8rem; color: var(--ph-gray-500); margin: var(--ph-space-2) 0 0; }
    .nota-icon { font-size: 1rem; }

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
  `],
})
export class ConfiguracionAdminComponent implements OnInit {
  private readonly adminService = inject(AdminService);
  private readonly fb = inject(FormBuilder);

  readonly cargando = signal(true);
  readonly parking = signal<ParkingActual | null>(null);
  readonly todosModulos = TODOS_MODULOS;

  readonly editandoFisica = signal(false);
  readonly guardandoFisica = signal(false);

  readonly fisicaForm = this.fb.group({
    alturaMaximaMetros: [null as number | null],
    anchoMaximoMetros: [null as number | null],
  });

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
