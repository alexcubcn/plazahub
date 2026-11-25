import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatChipsModule } from '@angular/material/chips';
import { AppSpinnerComponent } from '../../shared/app-spinner.component';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { AdminService, GastoComunidad, CategoriaGasto } from '../services/admin.service';
import { finalize } from 'rxjs';

@Component({
  selector: 'app-gastos-admin',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatInputModule,
    MatFormFieldModule,
    MatSelectModule,
    MatChipsModule,
    AppSpinnerComponent,
    MatDatepickerModule,
    MatNativeDateModule,
  ],
  template: `
    <div class="page-header">
      <h1 class="page-title">Gastos de la comunidad</h1>
      <button mat-flat-button color="primary" (click)="abrirNuevoGasto()">
        <mat-icon>add</mat-icon> Nuevo gasto
      </button>
    </div>

    @if (mostrarForm()) {
      <mat-card class="form-card">
        <mat-card-header>
          <mat-card-title>{{ gastoEditando() ? 'Editar gasto' : 'Registrar gasto' }}</mat-card-title>
        </mat-card-header>
        <mat-card-content>
          <form [formGroup]="form" (ngSubmit)="guardarGasto()" class="gasto-form">

            <mat-form-field appearance="outline">
              <mat-label>Categoría</mat-label>
              <mat-select formControlName="categoriaId">
                @for (c of categoriasActivas(); track c.id) {
                  <mat-option [value]="c.id">{{ c.nombre }}</mat-option>
                }
              </mat-select>
              @if (categoriasActivas().length === 0) {
                <mat-hint class="hint-warn">Sin categorías activas. Ve a Configuración para crearlas.</mat-hint>
              }
            </mat-form-field>

            <mat-form-field appearance="outline">
              <mat-label>Importe (€)</mat-label>
              <input matInput type="number" step="0.01" formControlName="importe" />
            </mat-form-field>

            <mat-form-field appearance="outline">
              <mat-label>Fecha</mat-label>
              <input matInput type="date" formControlName="fecha" />
            </mat-form-field>

            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Descripción</mat-label>
              <input matInput formControlName="descripcion" />
            </mat-form-field>

            <mat-form-field appearance="outline">
              <mat-label>Proveedor (opcional)</mat-label>
              <input matInput formControlName="proveedor" />
            </mat-form-field>

            <div class="recurrente-toggle">
              <label class="toggle-label">
                <input type="checkbox" formControlName="esRecurrente" />
                Gasto recurrente
              </label>
            </div>

            <div class="form-actions">
              <button mat-flat-button color="primary" type="submit"
                      [disabled]="form.invalid || guardando()">
                @if (guardando()) {
                  <app-spinner diameter="18" />
                } @else {
                  <mat-icon>save</mat-icon>
                }
                Guardar
              </button>
              <button mat-button type="button" (click)="cerrarForm()">Cancelar</button>
            </div>

          </form>
        </mat-card-content>
      </mat-card>
    }

    <!-- Filtros -->
    <mat-card class="filters-card">
      <mat-card-content>
        <form [formGroup]="filtros" (ngSubmit)="aplicarFiltros()" class="filters-form">
          <mat-form-field appearance="outline">
            <mat-label>Desde</mat-label>
            <input matInput type="date" formControlName="desde" />
          </mat-form-field>
          <mat-form-field appearance="outline">
            <mat-label>Hasta</mat-label>
            <input matInput type="date" formControlName="hasta" />
          </mat-form-field>
          <mat-form-field appearance="outline">
            <mat-label>Categoría</mat-label>
            <mat-select formControlName="categoriaId">
              <mat-option value="">Todas</mat-option>
              @for (c of categorias(); track c.id) {
                <mat-option [value]="c.id">{{ c.nombre }}</mat-option>
              }
            </mat-select>
          </mat-form-field>
          <button mat-stroked-button type="submit">
            <mat-icon>filter_list</mat-icon> Filtrar
          </button>
          <button mat-stroked-button type="button" (click)="resetFiltros()">
            <mat-icon>clear</mat-icon> Limpiar
          </button>
          <button mat-stroked-button type="button" (click)="exportar()" [disabled]="exportando()">
            <mat-icon>download</mat-icon> Exportar Excel
          </button>
        </form>
      </mat-card-content>
    </mat-card>

    <!-- Tabla -->
    @if (cargando()) {
      <div class="spinner-wrap"><app-spinner diameter="40" /></div>
    } @else if (gastos().length === 0) {
      <mat-card>
        <mat-card-content class="empty-state">
          <mat-icon>receipt_long</mat-icon>
          <p>No hay gastos registrados con los filtros actuales.</p>
        </mat-card-content>
      </mat-card>
    } @else {
      <mat-card>
        <mat-card-content>
          <table mat-table [dataSource]="gastos()" class="gastos-table">

            <ng-container matColumnDef="fecha">
              <th mat-header-cell *matHeaderCellDef>Fecha</th>
              <td mat-cell *matCellDef="let g">{{ g.fecha | date:'dd/MM/yyyy' }}</td>
            </ng-container>

            <ng-container matColumnDef="categoria">
              <th mat-header-cell *matHeaderCellDef>Categoría</th>
              <td mat-cell *matCellDef="let g">
                <mat-chip class="cat-chip">{{ g.categoriaNombre }}</mat-chip>
              </td>
            </ng-container>

            <ng-container matColumnDef="descripcion">
              <th mat-header-cell *matHeaderCellDef>Descripción</th>
              <td mat-cell *matCellDef="let g">
                {{ g.descripcion }}
                @if (g.esRecurrente) {
                  <mat-chip class="recurrente-chip">Recurrente</mat-chip>
                }
              </td>
            </ng-container>

            <ng-container matColumnDef="proveedor">
              <th mat-header-cell *matHeaderCellDef>Proveedor</th>
              <td mat-cell *matCellDef="let g">{{ g.proveedor || '—' }}</td>
            </ng-container>

            <ng-container matColumnDef="importe">
              <th mat-header-cell *matHeaderCellDef class="col-right">Importe</th>
              <td mat-cell *matCellDef="let g" class="col-right importe">
                {{ g.importe | currency:'EUR':'symbol':'1.2-2':'es' }}
              </td>
            </ng-container>

            <ng-container matColumnDef="registrado">
              <th mat-header-cell *matHeaderCellDef>Registrado por</th>
              <td mat-cell *matCellDef="let g">{{ g.creadoPorNombre || '—' }}</td>
            </ng-container>

            <ng-container matColumnDef="acciones">
              <th mat-header-cell *matHeaderCellDef></th>
              <td mat-cell *matCellDef="let g">
                @if (esMesActual(g.fecha)) {
                  <button mat-icon-button title="Editar" (click)="editarGasto(g)">
                    <mat-icon>edit</mat-icon>
                  </button>
                  <button mat-icon-button color="warn" title="Eliminar" (click)="eliminarGasto(g)">
                    <mat-icon>delete</mat-icon>
                  </button>
                } @else {
                  <mat-icon class="lock-icon" title="Periodo cerrado">lock</mat-icon>
                }
              </td>
            </ng-container>

            <tr mat-header-row *matHeaderRowDef="columnas"></tr>
            <tr mat-row *matRowDef="let row; columns: columnas;"></tr>
          </table>
          <div class="total-row">
            <span class="total-label">TOTAL</span>
            <span class="total-importe">{{ totalImporte() | currency:'EUR':'symbol':'1.2-2':'es' }}</span>
          </div>
        </mat-card-content>
      </mat-card>
    }
  `,
  styles: [`
    .page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: var(--ph-space-4); }
    .page-title { font-size: 1.5rem; font-weight: 700; margin: 0; }

    .form-card, .filters-card { margin-bottom: var(--ph-space-4); }
    .gasto-form { display: grid; grid-template-columns: repeat(auto-fill, minmax(200px, 1fr)); gap: var(--ph-space-3); align-items: start; }
    .full-width { grid-column: 1 / -1; }
    .recurrente-toggle { display: flex; align-items: center; padding-top: var(--ph-space-2); }
    .toggle-label { display: flex; align-items: center; gap: var(--ph-space-2); cursor: pointer; font-size: 0.9rem; }
    .form-actions { display: flex; justify-content: flex-end; grid-column: 1 / -1; }

    .filters-form { display: flex; gap: var(--ph-space-3); align-items: flex-start; flex-wrap: wrap; }

    .gastos-table { width: 100%; }
    .col-right { text-align: right; }
    .importe { font-weight: 600; }
    .cat-chip { font-size: 0.75rem; background: var(--ph-gray-100) !important; }
    .recurrente-chip { font-size: 0.72rem; margin-left: var(--ph-space-1); background: #dbeafe !important; color: #1e40af; }

    .total-row { display: flex; justify-content: flex-end; align-items: center; gap: var(--ph-space-4); padding: var(--ph-space-3) var(--ph-space-2); border-top: 2px solid var(--ph-gray-300); margin-top: 4px; }
    .total-label { font-weight: 700; color: var(--ph-gray-600); font-size: 0.85rem; text-transform: uppercase; letter-spacing: 0.05em; }
    .total-importe { font-weight: 700; font-size: 1.05rem; }

    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-8); }
    .empty-state { display: flex; flex-direction: column; align-items: center; gap: var(--ph-space-2); padding: var(--ph-space-8); color: var(--ph-gray-400); }
    .empty-state mat-icon { font-size: 3rem; width: 3rem; height: 3rem; }
    .lock-icon { font-size: 1.1rem; color: var(--ph-gray-400); vertical-align: middle; cursor: default; }
    .form-actions { display: flex; gap: var(--ph-space-2); justify-content: flex-end; grid-column: 1 / -1; }
    .hint-warn { color: #b45309; }
  `],
})
export class GastosAdminComponent implements OnInit {
  private readonly adminService = inject(AdminService);
  private readonly fb = inject(FormBuilder);

  readonly columnas = ['fecha', 'categoria', 'descripcion', 'proveedor', 'importe', 'registrado', 'acciones'];
  readonly mostrarForm = signal(false);
  readonly gastoEditando = signal<GastoComunidad | null>(null);
  readonly cargando = signal(true);
  readonly guardando = signal(false);
  readonly exportando = signal(false);

  readonly gastos = signal<GastoComunidad[]>([]);
  readonly categorias = signal<CategoriaGasto[]>([]);
  readonly categoriasActivas = computed(() => this.categorias().filter(c => c.activa));
  readonly totalImporte = computed(() => this.gastos().reduce((sum, g) => sum + g.importe, 0));

  readonly form = this.fb.nonNullable.group({
    categoriaId: ['', Validators.required],
    importe: [0, [Validators.required, Validators.min(0.01)]],
    fecha: [new Date().toISOString().split('T')[0], Validators.required],
    descripcion: ['', Validators.required],
    proveedor: [''],
    esRecurrente: [false],
  });

  readonly filtros = this.fb.nonNullable.group({
    desde: [''],
    hasta: [''],
    categoriaId: [''],
  });

  ngOnInit(): void {
    this.adminService.getCategorias().subscribe({ next: cats => this.categorias.set(cats) });
    this.cargarGastos();
  }

  private cargarGastos(params?: { desde?: string; hasta?: string; categoriaId?: string }): void {
    this.cargando.set(true);
    this.adminService.getGastos(params).subscribe({
      next: g => { this.gastos.set(g); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }

  esMesActual(fecha: string): boolean {
    const f = new Date(fecha);
    const hoy = new Date();
    return f.getFullYear() === hoy.getFullYear() && f.getMonth() === hoy.getMonth();
  }

  abrirNuevoGasto(): void {
    this.gastoEditando.set(null);
    this.form.reset({ fecha: new Date().toISOString().split('T')[0], esRecurrente: false, importe: 0 });
    this.mostrarForm.set(true);
  }

  editarGasto(g: GastoComunidad): void {
    this.gastoEditando.set(g);
    this.form.patchValue({
      categoriaId: g.categoriaId,
      importe: g.importe,
      fecha: g.fecha.split('T')[0],
      descripcion: g.descripcion,
      proveedor: g.proveedor ?? '',
      esRecurrente: g.esRecurrente,
    });
    this.mostrarForm.set(true);
  }

  cerrarForm(): void {
    this.mostrarForm.set(false);
    this.gastoEditando.set(null);
  }

  guardarGasto(): void {
    if (this.form.invalid) return;
    const v = this.form.getRawValue();
    const editando = this.gastoEditando();
    this.guardando.set(true);

    if (editando) {
      this.adminService.updateGasto(editando.id, {
        categoriaId: v.categoriaId,
        importe: v.importe,
        fecha: new Date(v.fecha).toISOString(),
        descripcion: v.descripcion,
        proveedor: v.proveedor || undefined,
        esRecurrente: v.esRecurrente,
      }).pipe(finalize(() => this.guardando.set(false))).subscribe({
        next: g => {
          this.gastos.update(list => list.map(x => x.id === g.id ? g : x));
          this.cerrarForm();
        },
      });
    } else {
      this.adminService.createGasto({
        categoriaId: v.categoriaId,
        importe: v.importe,
        fecha: new Date(v.fecha).toISOString(),
        descripcion: v.descripcion,
        proveedor: v.proveedor || undefined,
        esRecurrente: v.esRecurrente,
      }).pipe(finalize(() => this.guardando.set(false))).subscribe({
        next: g => {
          this.gastos.update(list => [g, ...list]);
          this.cerrarForm();
        },
      });
    }
  }

  eliminarGasto(gasto: GastoComunidad): void {
    if (!confirm(`¿Eliminar el gasto "${gasto.descripcion}" de ${new Intl.NumberFormat('es-ES', { style: 'currency', currency: 'EUR' }).format(gasto.importe)}?`)) return;
    this.adminService.deleteGasto(gasto.id).subscribe({
      next: () => this.gastos.update(list => list.filter(g => g.id !== gasto.id)),
    });
  }

  aplicarFiltros(): void {
    const { desde, hasta, categoriaId } = this.filtros.getRawValue();
    this.cargarGastos({
      desde: desde ? new Date(desde).toISOString() : undefined,
      hasta: hasta ? new Date(hasta).toISOString() : undefined,
      categoriaId: categoriaId || undefined,
    });
  }

  resetFiltros(): void {
    this.filtros.reset();
    this.cargarGastos();
  }

  exportar(): void {
    this.exportando.set(true);
    const { desde, hasta, categoriaId } = this.filtros.getRawValue();
    this.adminService.exportarGastos({
      desde: desde ? new Date(desde).toISOString() : undefined,
      hasta: hasta ? new Date(hasta).toISOString() : undefined,
      categoriaId: categoriaId || undefined,
    }).pipe(finalize(() => this.exportando.set(false))).subscribe({
      next: blob => {
        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = `gastos-${new Date().toISOString().split('T')[0]}.xlsx`;
        a.click();
        URL.revokeObjectURL(url);
      },
    });
  }
}
