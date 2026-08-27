import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { AdminService, ParkingActual } from '../services/admin.service';

const MODULO_LABELS: Record<string, string> = {
  FLEX: 'Parking Flex', BARRERAS: 'Control de barreras', REPORTING_AVANZADO: 'Reporting avanzado',
};
const TODOS_MODULOS = ['FLEX', 'BARRERAS', 'REPORTING_AVANZADO'];

@Component({
  selector: 'app-configuracion-admin',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatChipsModule, MatIconModule, MatProgressSpinnerModule],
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
  `],
})
export class ConfiguracionAdminComponent implements OnInit {
  private readonly adminService = inject(AdminService);

  readonly cargando = signal(true);
  readonly parking = signal<ParkingActual | null>(null);
  readonly todosModulos = TODOS_MODULOS;

  ngOnInit(): void {
    this.adminService.getParkingActual().subscribe({
      next: p => { this.parking.set(p); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }

  isActivo(modulo: string): boolean {
    return this.parking()?.modulosActivos.includes(modulo) ?? false;
  }

  moduloLabel(m: string): string { return MODULO_LABELS[m] ?? m; }
}
