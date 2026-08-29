import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatChipsModule } from '@angular/material/chips';
import { AdminService, PropietarioAdmin } from '../services/admin.service';

@Component({
  selector: 'app-propietarios-admin',
  standalone: true,
  imports: [
    CommonModule, FormsModule, MatCardModule, MatButtonModule, MatIconModule,
    MatFormFieldModule, MatInputModule, MatSnackBarModule, MatProgressSpinnerModule, MatChipsModule,
  ],
  template: `
    <div class="page-header">
      <h1 class="page-title">Propietarios</h1>
      <div class="header-actions">
        <mat-form-field appearance="outline" class="filtro-busqueda">
          <mat-label>Buscar propietario</mat-label>
          <mat-icon matPrefix>search</mat-icon>
          <input matInput [ngModel]="filtroTexto()" (ngModelChange)="filtroTexto.set($event)" placeholder="Nombre o apellidos" />
          @if (filtroTexto()) {
            <button matSuffix mat-icon-button (click)="filtroTexto.set('')">
              <mat-icon>close</mat-icon>
            </button>
          }
        </mat-form-field>
        <button mat-raised-button color="primary" (click)="mostrarFormInvitar.set(!mostrarFormInvitar())">
          <mat-icon>person_add</mat-icon> Invitar
        </button>
      </div>
    </div>

    @if (mostrarFormInvitar()) {
      <mat-card class="invitar-card">
        <mat-card-header><mat-card-title>Invitar propietario</mat-card-title></mat-card-header>
        <mat-card-content>
          <div class="form-row">
            <mat-form-field appearance="outline">
              <mat-label>Email</mat-label>
              <input matInput type="email" [(ngModel)]="emailInvitar" />
            </mat-form-field>
          </div>
        </mat-card-content>
        <mat-card-actions>
          <button mat-button (click)="mostrarFormInvitar.set(false)">Cancelar</button>
          <button mat-raised-button color="primary"
                  [disabled]="enviandoInvitacion() || !emailInvitar"
                  (click)="invitar()">
            Enviar invitación
          </button>
        </mat-card-actions>
      </mat-card>
    }

    @if (cargando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else if (propietariosFiltrados().length === 0) {
      <p class="empty-state">No hay propietarios con ese criterio.</p>
    } @else {
      <div class="propietarios-grid">
        @for (prop of propietariosFiltrados(); track prop.id) {
          <mat-card class="prop-card">
            <mat-card-content>
              <div class="prop-header">
                <div class="prop-info">
                  <span class="prop-nombre">{{ prop.nombreCompleto }}</span>
                  <span class="prop-email">{{ prop.email }}</span>
                  <span class="prop-tel">{{ prop.telefono }}</span>
                </div>
                <div class="prop-meta">
                  <mat-chip class="plazas-chip plazas-chip-link" (click)="verPlazas(prop.id)">
                    {{ prop.numPlazas }} plazas
                  </mat-chip>
                  @if (prop.tieneCuenta) {
                    <mat-chip class="cuenta-chip">Con cuenta</mat-chip>
                  } @else {
                    <mat-chip class="sin-cuenta-chip">Sin cuenta</mat-chip>
                  }
                </div>
              </div>
              <div class="prop-actions">
                <button mat-stroked-button color="warn"
                        [disabled]="eliminando()[prop.id]"
                        (click)="confirmarBaja(prop)">
                  <mat-icon>person_remove</mat-icon> Dar de baja
                </button>
              </div>
            </mat-card-content>
          </mat-card>
        }
      </div>
    }

    @if (confirmando()) {
      <mat-card class="confirmacion-card">
        <mat-card-content>
          <p><strong>¿Dar de baja a {{ confirmando()!.nombreCompleto }}?</strong></p>
          <p class="confirm-sub">Esta acción eliminará el perfil del propietario. Sus plazas quedarán sin propietario asignado.</p>
        </mat-card-content>
        <mat-card-actions>
          <button mat-button (click)="confirmando.set(null)">Cancelar</button>
          <button mat-raised-button color="warn" (click)="darDeBaja()">Confirmar baja</button>
        </mat-card-actions>
      </mat-card>
    }
  `,
  styles: [`
    .page-header { display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: var(--ph-space-6); flex-wrap: wrap; gap: var(--ph-space-3); }
    .page-title { font-size: 1.5rem; font-weight: 700; margin: 0; }
    .header-actions { display: flex; align-items: flex-start; gap: var(--ph-space-3); flex-wrap: wrap; }
    .filtro-busqueda { min-width: 240px; }
    .plazas-chip-link { cursor: pointer; }
    .plazas-chip-link:hover { opacity: 0.8; }
    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-8); }
    .empty-state { color: var(--ph-gray-500); }

    .invitar-card { margin-bottom: var(--ph-space-6); max-width: 480px; }
    .form-row { padding: var(--ph-space-3) 0; }
    .form-row mat-form-field { width: 100%; }

    .propietarios-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(320px, 1fr)); gap: var(--ph-space-4); }

    .prop-card mat-card-content { padding: var(--ph-space-4); }
    .prop-header { display: flex; justify-content: space-between; margin-bottom: var(--ph-space-3); gap: var(--ph-space-2); }
    .prop-info { display: flex; flex-direction: column; gap: 2px; }
    .prop-nombre { font-weight: 700; }
    .prop-email, .prop-tel { font-size: 0.875rem; color: var(--ph-gray-600); }
    .prop-meta { display: flex; flex-direction: column; align-items: flex-end; gap: var(--ph-space-1); }
    .prop-actions { margin-top: var(--ph-space-2); }

    .plazas-chip { --mdc-chip-label-text-color: var(--ph-primary); background: color-mix(in srgb, var(--ph-primary) 10%, white) !important; }
    .cuenta-chip { --mdc-chip-label-text-color: #16a34a; background: #dcfce7 !important; }
    .sin-cuenta-chip { --mdc-chip-label-text-color: var(--ph-gray-600); background: var(--ph-gray-100) !important; }

    .confirmacion-card { border: 2px solid var(--ph-danger, #ef4444); margin-top: var(--ph-space-4); }
    .confirm-sub { font-size: 0.875rem; color: var(--ph-gray-600); }
  `],
})
export class PropietariosAdminComponent implements OnInit {
  private readonly adminService = inject(AdminService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly router = inject(Router);

  readonly cargando = signal(true);
  readonly propietarios = signal<PropietarioAdmin[]>([]);
  readonly mostrarFormInvitar = signal(false);
  readonly enviandoInvitacion = signal(false);
  readonly eliminando = signal<Record<string, boolean>>({});
  readonly confirmando = signal<PropietarioAdmin | null>(null);

  readonly filtroTexto = signal('');
  readonly propietariosFiltrados = computed(() => {
    const texto = this.filtroTexto().toLowerCase().trim();
    if (!texto) return this.propietarios();
    return this.propietarios().filter(p => p.nombreCompleto.toLowerCase().includes(texto));
  });

  emailInvitar = '';
  parkingId = '';

  ngOnInit(): void {
    this.adminService.getParkingActual().subscribe(p => { this.parkingId = p.id; });
    this.cargar();
  }

  private cargar(): void {
    this.cargando.set(true);
    this.adminService.getPropietarios().subscribe({
      next: data => { this.propietarios.set(data); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }

  invitar(): void {
    if (!this.emailInvitar || !this.parkingId) return;
    this.enviandoInvitacion.set(true);
    this.adminService.invitar(this.emailInvitar, 'PROPIETARIO', this.parkingId).subscribe({
      next: () => {
        this.enviandoInvitacion.set(false);
        this.mostrarFormInvitar.set(false);
        this.emailInvitar = '';
        this.snackBar.open('Invitación enviada correctamente', 'OK', { duration: 3000 });
      },
      error: () => {
        this.enviandoInvitacion.set(false);
        this.snackBar.open('Error al enviar la invitación', 'OK', { duration: 4000 });
      },
    });
  }

  verPlazas(propietarioId: string): void {
    this.router.navigate(['/admin/plazas'], { queryParams: { propietarioId } });
  }

  confirmarBaja(prop: PropietarioAdmin): void {
    this.confirmando.set(prop);
  }

  darDeBaja(): void {
    const prop = this.confirmando();
    if (!prop) return;
    this.eliminando.update(m => ({ ...m, [prop.id]: true }));
    this.adminService.eliminarPropietario(prop.id).subscribe({
      next: () => {
        this.confirmando.set(null);
        this.snackBar.open('Propietario dado de baja', 'OK', { duration: 3000 });
        this.cargar();
      },
      error: () => {
        this.eliminando.update(m => ({ ...m, [prop.id]: false }));
        this.snackBar.open('Error al dar de baja', 'OK', { duration: 4000 });
      },
    });
  }
}
