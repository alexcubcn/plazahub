import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { SuperAdminService, ParkingItem } from '../superadmin.service';

@Component({
  selector: 'app-dashboard-superadmin',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatIconModule, MatProgressSpinnerModule],
  template: `
    <div class="dashboard-container">
      <h1>Dashboard global</h1>

      @if (cargando()) {
        <div class="loading-center">
          <mat-spinner diameter="48"></mat-spinner>
        </div>
      } @else {
        <div class="kpi-grid">
          <mat-card>
            <mat-card-content>
              <div class="kpi-icon-row">
                <mat-icon class="kpi-icon">local_parking</mat-icon>
              </div>
              <div class="kpi-value">{{ totalParkings() }}</div>
              <div class="kpi-label">Parkings totales</div>
            </mat-card-content>
          </mat-card>

          <mat-card>
            <mat-card-content>
              <div class="kpi-icon-row">
                <mat-icon class="kpi-icon kpi-success">check_circle</mat-icon>
              </div>
              <div class="kpi-value">{{ parkingsActivos() }}</div>
              <div class="kpi-label">Con admin activo</div>
            </mat-card-content>
          </mat-card>

          <mat-card>
            <mat-card-content>
              <div class="kpi-icon-row">
                <mat-icon class="kpi-icon kpi-warn">hourglass_empty</mat-icon>
              </div>
              <div class="kpi-value">{{ invitacionesPendientes() }}</div>
              <div class="kpi-label">Invitaciones pendientes</div>
            </mat-card-content>
          </mat-card>

          <mat-card>
            <mat-card-content>
              <div class="kpi-icon-row">
                <mat-icon class="kpi-icon kpi-accent">star</mat-icon>
              </div>
              <div class="kpi-value">{{ totalModulosActivos() }}</div>
              <div class="kpi-label">Módulos premium activos</div>
            </mat-card-content>
          </mat-card>
        </div>
      }
    </div>
  `,
  styles: [`
    .dashboard-container { padding: 24px; max-width: 1200px; }
    h1 { margin-bottom: 24px; }
    .loading-center { display: flex; justify-content: center; padding: 64px; }

    .kpi-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(180px, 1fr));
      gap: 16px;
    }

    .kpi-icon-row { margin-bottom: 8px; }
    .kpi-icon { font-size: 32px; width: 32px; height: 32px; color: var(--ph-primary); }
    .kpi-success { color: #43a047; }
    .kpi-warn { color: #fb8c00; }
    .kpi-accent { color: #8e24aa; }

    .kpi-value { font-size: 36px; font-weight: 700; line-height: 1.1; }
    .kpi-label { font-size: 13px; color: var(--mat-sys-on-surface-variant, #666); margin-top: 4px; }

    mat-card-content { padding: 16px !important; }
  `],
})
export class DashboardSuperadminComponent implements OnInit {
  private readonly service = inject(SuperAdminService);

  cargando = signal(true);
  parkings = signal<ParkingItem[]>([]);

  totalParkings = computed(() => this.parkings().length);
  parkingsActivos = computed(() => this.parkings().filter(p => !p.adminInvitacionPendiente && p.adminEmail).length);
  invitacionesPendientes = computed(() => this.parkings().filter(p => p.adminInvitacionPendiente).length);
  totalModulosActivos = computed(() =>
    this.parkings().reduce((sum, p) => sum + (p.modulosActivos?.length ?? 0), 0)
  );

  async ngOnInit() {
    try {
      this.parkings.set(await this.service.getParkings());
    } finally {
      this.cargando.set(false);
    }
  }
}
