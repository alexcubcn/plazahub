import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatBadgeModule } from '@angular/material/badge';
import { HttpErrorResponse } from '@angular/common/http';
import { SuperAdminService, ParkingItem } from '../superadmin.service';

const MODULOS = ['FLEX', 'BARRERAS', 'REPORTING_AVANZADO'];

@Component({
  selector: 'app-parkings-superadmin',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    MatCardModule,
    MatIconModule,
    MatButtonModule,
    MatChipsModule,
    MatSlideToggleModule,
    MatProgressSpinnerModule,
    MatSnackBarModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatExpansionModule,
    MatBadgeModule,
  ],
  template: `
    <div class="parkings-container">
      <div class="page-header">
        <h1>Parkings</h1>
        <button mat-raised-button color="primary" (click)="mostrarFormulario.set(!mostrarFormulario())">
          <mat-icon>add</mat-icon> Nuevo parking
        </button>
      </div>

      <!-- Formulario de creación -->
      @if (mostrarFormulario()) {
        <mat-card class="crear-card">
          <mat-card-header>
            <mat-card-title>Crear nuevo parking</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <form [formGroup]="form" (ngSubmit)="crearParking()" class="crear-form">
              <mat-form-field>
                <mat-label>Subdominio (slug)</mat-label>
                <input matInput formControlName="slug" placeholder="ej: barcelona">
                @if (slugError()) {
                  <mat-error>{{ slugError() }}</mat-error>
                } @else if (form.get('slug')?.hasError('required') && form.get('slug')?.touched) {
                  <mat-error>El subdominio es obligatorio</mat-error>
                }
              </mat-form-field>

              <mat-form-field>
                <mat-label>Email del administrador</mat-label>
                <input matInput formControlName="adminEmail" type="email" placeholder="admin@parking.com">
                @if (form.get('adminEmail')?.hasError('required') && form.get('adminEmail')?.touched) {
                  <mat-error>El email del administrador es obligatorio</mat-error>
                } @else if (form.get('adminEmail')?.hasError('email') && form.get('adminEmail')?.touched) {
                  <mat-error>Introduce un email válido</mat-error>
                }
              </mat-form-field>

              <mat-form-field>
                <mat-label>Plan</mat-label>
                <mat-select formControlName="plan">
                  <mat-option value="ESTANDAR">Estándar</mat-option>
                  <mat-option value="PREMIUM">Premium</mat-option>
                </mat-select>
              </mat-form-field>

              <mat-form-field>
                <mat-label>Dominio custom (opcional)</mat-label>
                <input matInput formControlName="dominioCustom" placeholder="ej: parking.midominio.com">
              </mat-form-field>

              <div class="form-actions">
                <button mat-button type="button" (click)="cancelarFormulario()">Cancelar</button>
                <button mat-raised-button color="primary" type="submit" [disabled]="guardando()">
                  @if (guardando()) {
                    <mat-spinner diameter="20" style="display:inline-block;"></mat-spinner>
                  } @else {
                    Crear parking
                  }
                </button>
              </div>
            </form>
          </mat-card-content>
        </mat-card>
      }

      <!-- Listado -->
      @if (cargando()) {
        <div class="loading-center">
          <mat-spinner diameter="48"></mat-spinner>
        </div>
      } @else {
        <div class="parkings-grid">
          @for (parking of parkings(); track parking.id) {
            <mat-card class="parking-card">
              <mat-card-header>
                <mat-icon mat-card-avatar>local_parking</mat-icon>
                <mat-card-title>{{ parking.slug }}</mat-card-title>
                <mat-card-subtitle>Plan: {{ parking.plan }}</mat-card-subtitle>
              </mat-card-header>

              <mat-card-content>
                <!-- Estado parking -->
                <div class="parking-estado">
                  <mat-slide-toggle
                    [checked]="parking.estado === 'ACTIVO'"
                    [disabled]="toggling()[parking.id + '__estado'] === true"
                    (change)="toggleEstado(parking, $event.checked)">
                    {{ parking.estado === 'ACTIVO' ? 'Activo' : 'Inactivo' }}
                  </mat-slide-toggle>
                </div>

                <!-- Estado admin -->
                <div class="admin-status">
                  @if (parking.adminInvitacionPendiente) {
                    <span class="badge badge-warn">
                      <mat-icon class="badge-icon">hourglass_empty</mat-icon>
                      Invitación pendiente
                    </span>
                  } @else if (parking.adminEmail) {
                    <span class="badge badge-success">
                      <mat-icon class="badge-icon">check_circle</mat-icon>
                      Admin activo
                    </span>
                  } @else {
                    <span class="badge badge-error">
                      <mat-icon class="badge-icon">warning</mat-icon>
                      Sin admin
                    </span>
                  }
                  @if (parking.adminEmail) {
                    <div class="admin-email">{{ parking.adminEmail }}</div>
                  }
                </div>

                <!-- Módulos -->
                <div class="modulos-section">
                  <div class="modulos-title">Módulos premium</div>
                  @for (modulo of modulosList; track modulo) {
                    <div class="modulo-row">
                      <mat-slide-toggle
                        [checked]="isActivo(parking, modulo)"
                        [disabled]="toggling()[parking.id + modulo] === true"
                        (change)="toggleModulo(parking, modulo, $event.checked)">
                        {{ moduloLabel(modulo) }}
                      </mat-slide-toggle>
                    </div>
                  }
                </div>
              </mat-card-content>
            </mat-card>
          }
        </div>

        @if (parkings().length === 0) {
          <div class="empty-state">
            <mat-icon>local_parking</mat-icon>
            <p>No hay parkings registrados. Crea el primero.</p>
          </div>
        }
      }
    </div>
  `,
  styles: [`
    .parkings-container { padding: 24px; max-width: 1400px; }
    .page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 24px; }
    h1 { margin: 0; }

    .loading-center { display: flex; justify-content: center; padding: 64px; }

    .crear-card { margin-bottom: 24px; }
    .crear-form {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 0 16px;
      padding-top: 8px;
    }
    .form-actions {
      grid-column: 1 / -1;
      display: flex;
      gap: 8px;
      justify-content: flex-end;
      margin-top: 8px;
    }

    .parkings-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(320px, 1fr));
      gap: 16px;
    }

    .parking-card mat-card-content { padding-top: 8px; }

    .parking-estado { margin-bottom: 12px; padding-bottom: 12px; border-bottom: 1px solid var(--ph-gray-200, #eee); }
    .admin-status { display: flex; flex-direction: column; gap: 4px; margin-bottom: 16px; }
    .admin-email { font-size: 12px; color: var(--mat-sys-on-surface-variant, #666); margin-top: 2px; }

    .badge {
      display: inline-flex;
      align-items: center;
      gap: 4px;
      padding: 4px 8px;
      border-radius: 12px;
      font-size: 12px;
      font-weight: 500;
    }
    .badge-icon { font-size: 16px; width: 16px; height: 16px; }
    .badge-success { background: #e8f5e9; color: #2e7d32; }
    .badge-warn { background: #fff3e0; color: #e65100; }
    .badge-error { background: #ffebee; color: #c62828; }

    .modulos-section { }
    .modulos-title { font-size: 12px; font-weight: 600; color: var(--mat-sys-on-surface-variant, #666); margin-bottom: 8px; text-transform: uppercase; letter-spacing: 0.5px; }
    .modulo-row { margin-bottom: 6px; }

    .empty-state {
      text-align: center;
      padding: 64px;
      color: var(--mat-sys-on-surface-variant, #666);
    }
    .empty-state mat-icon { font-size: 48px; width: 48px; height: 48px; margin-bottom: 16px; }

    @media (max-width: 768px) {
      .crear-form { grid-template-columns: 1fr; }
      .parkings-container { padding: 16px; }
    }
  `],
})
export class ParkingsSuperadminComponent implements OnInit {
  private readonly service = inject(SuperAdminService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly fb = inject(FormBuilder);

  readonly modulosList = MODULOS;

  cargando = signal(true);
  guardando = signal(false);
  mostrarFormulario = signal(false);
  parkings = signal<ParkingItem[]>([]);
  slugError = signal<string | null>(null);
  toggling = signal<Record<string, boolean>>({});

  form = this.fb.group({
    slug: ['', Validators.required],
    adminEmail: ['', [Validators.required, Validators.email]],
    plan: ['ESTANDAR', Validators.required],
    dominioCustom: [''],
  });

  async ngOnInit() {
    await this.cargarParkings();
  }

  private async cargarParkings() {
    try {
      this.cargando.set(true);
      this.parkings.set(await this.service.getParkings());
    } finally {
      this.cargando.set(false);
    }
  }

  isActivo(parking: ParkingItem, modulo: string): boolean {
    return parking.modulosActivos?.includes(modulo) ?? false;
  }

  moduloLabel(modulo: string): string {
    const labels: Record<string, string> = {
      FLEX: 'Flex (parking por horas)',
      BARRERAS: 'Barreras automáticas',
      REPORTING_AVANZADO: 'Reporting avanzado',
    };
    return labels[modulo] ?? modulo;
  }

  async toggleEstado(parking: ParkingItem, activo: boolean) {
    const key = parking.id + '__estado';
    this.toggling.update(t => ({ ...t, [key]: true }));
    const nuevoEstado = activo ? 'ACTIVO' : 'INACTIVO';
    try {
      await this.service.updateEstado(parking.id, nuevoEstado);
      this.parkings.update(list =>
        list.map(p => p.id === parking.id ? { ...p, estado: nuevoEstado } : p)
      );
      this.snackBar.open(
        `Parking "${parking.slug}" ${activo ? 'activado' : 'desactivado'}.`,
        'Cerrar', { duration: 3000 }
      );
    } catch {
      this.snackBar.open('Error al cambiar el estado del parking.', 'Cerrar', { duration: 3000 });
    } finally {
      this.toggling.update(t => { const copy = { ...t }; delete copy[key]; return copy; });
    }
  }

  async toggleModulo(parking: ParkingItem, modulo: string, checked: boolean) {
    const key = parking.id + modulo;
    this.toggling.update(t => ({ ...t, [key]: true }));
    try {
      if (checked) {
        await this.service.activarModulo(parking.id, modulo);
        this.parkings.update(list =>
          list.map(p => p.id === parking.id
            ? { ...p, modulosActivos: [...(p.modulosActivos ?? []), modulo] }
            : p)
        );
      } else {
        await this.service.desactivarModulo(parking.id, modulo);
        this.parkings.update(list =>
          list.map(p => p.id === parking.id
            ? { ...p, modulosActivos: (p.modulosActivos ?? []).filter(m => m !== modulo) }
            : p)
        );
      }
    } catch {
      this.snackBar.open('Error al cambiar el módulo. Inténtalo de nuevo.', 'Cerrar', { duration: 3000 });
      await this.cargarParkings();
    } finally {
      this.toggling.update(t => { const copy = { ...t }; delete copy[key]; return copy; });
    }
  }

  async crearParking() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.slugError.set(null);
    this.guardando.set(true);

    const { slug, adminEmail, plan, dominioCustom } = this.form.value;
    try {
      const nuevo = await this.service.createParking({
        slug: slug!,
        adminEmail: adminEmail!,
        plan: plan!,
        dominioCustom: dominioCustom || undefined,
      });
      this.parkings.update(list => [...list, { ...nuevo, modulosActivos: [] }]);
      this.snackBar.open(
        `Parking "${nuevo.slug}" creado. Invitación enviada a ${adminEmail}.`,
        'Cerrar',
        { duration: 5000 }
      );
      this.cancelarFormulario();
    } catch (err) {
      if (err instanceof HttpErrorResponse && err.status === 422) {
        const msg: string = err.error?.error ?? 'Ya existe un parking con ese subdominio.';
        if (msg.toLowerCase().includes('subdominio')) {
          this.slugError.set(msg);
          this.form.get('slug')?.setErrors({ serverError: true });
        } else {
          this.snackBar.open(msg, 'Cerrar', { duration: 4000 });
        }
      } else {
        this.snackBar.open('Error al crear el parking.', 'Cerrar', { duration: 3000 });
      }
    } finally {
      this.guardando.set(false);
    }
  }

  cancelarFormulario() {
    this.form.reset({ plan: 'ESTANDAR' });
    this.slugError.set(null);
    this.mostrarFormulario.set(false);
  }
}
