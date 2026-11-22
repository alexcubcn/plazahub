import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MatTabsModule } from '@angular/material/tabs';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatTooltipModule } from '@angular/material/tooltip';
import { GaritaService, VisitaGaritaDto } from '../../admin/services/garita.service';
import { GaritaCalendarioAdminComponent } from '../../admin/garita/garita-calendario.component';

@Component({
  selector: 'app-garita-gestor',
  standalone: true,
  imports: [
    CommonModule, DatePipe, FormsModule, RouterLink,
    MatTabsModule, MatCardModule, MatButtonModule, MatIconModule,
    MatProgressSpinnerModule, MatSnackBarModule, MatFormFieldModule,
    MatInputModule, MatTooltipModule,
    GaritaCalendarioAdminComponent,
  ],
  template: `
    <div class="page-header">
      <h1 class="page-title">Garita</h1>
    </div>

    <mat-tab-group animationDuration="150ms">

      <!-- TAB: VISITAS DE HOY -->
      <mat-tab label="Visitas de hoy">
        <div class="tab-content">
          <div class="tab-toolbar">
            <span class="fecha-label">{{ fechaHoy | date:'EEEE d MMMM':'':'es' }}</span>
            <button mat-icon-button (click)="recargarVisitas()" [disabled]="cargandoVisitas()"
                    matTooltip="Actualizar lista">
              @if (cargandoVisitas()) {
                <mat-spinner diameter="20" />
              } @else {
                <mat-icon>refresh</mat-icon>
              }
            </button>
          </div>

          @if (cargandoVisitas()) {
            <div class="spinner-wrap"><mat-spinner diameter="36" /></div>
          } @else if (visitasHoy().length === 0) {
            <div class="empty-state">
              <mat-icon>event_available</mat-icon>
              <p>No hay visitas programadas para hoy.</p>
            </div>
          } @else {
            <div class="visitas-list">
              @for (v of visitasHoy(); track v.id) {
                <mat-card class="visita-card">
                  <mat-card-content>
                    <div class="visita-header">
                      <div class="visita-hora">
                        <mat-icon>schedule</mat-icon>
                        {{ v.horaInicio }} – {{ v.horaFin }}
                      </div>
                      <span class="visita-estado" [class.cancelada]="v.estado === 'CANCELADA'">
                        {{ v.estado }}
                      </span>
                    </div>
                    <div class="visita-inquilino">
                      <mat-icon>person</mat-icon>
                      {{ v.inquilinoNombre || v.inquilinoId }}
                    </div>
                    @if (v.nota) {
                      <p class="visita-nota">{{ v.nota }}</p>
                    }
                    @if (v.pagoAlquilerId) {
                      <div class="visita-pago">
                        <mat-icon>payments</mat-icon>
                        Pago vinculado —
                        <span class="pago-estado">{{ v.estadoPago }}</span>
                        <a mat-button color="primary" [routerLink]="['/gestor/cobros']">
                          Ver cobros
                        </a>
                      </div>
                    }
                  </mat-card-content>
                </mat-card>
              }
            </div>
          }
        </div>
      </mat-tab>

      <!-- TAB: GESTIONAR DISPONIBILIDAD -->
      <mat-tab label="Gestionar disponibilidad">
        <div class="tab-content">
          <app-garita-calendario-admin />
        </div>
      </mat-tab>

    </mat-tab-group>
  `,
  styles: [`
    .page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: var(--ph-space-4); }
    .page-title { font-size: 1.5rem; font-weight: 700; margin: 0; }
    .tab-content { padding: var(--ph-space-4) 0; }
    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-8); }

    .tab-toolbar {
      display: flex; align-items: center; justify-content: space-between;
      margin-bottom: var(--ph-space-3);
    }
    .fecha-label {
      font-size: 0.9rem; font-weight: 600; color: var(--ph-gray-600);
      text-transform: capitalize;
    }

    .empty-state { display: flex; flex-direction: column; align-items: center; gap: var(--ph-space-2); padding: var(--ph-space-10); color: var(--ph-gray-400); mat-icon { font-size: 2.5rem; width: 2.5rem; height: 2.5rem; } }

    .visitas-list { display: flex; flex-direction: column; gap: var(--ph-space-3); }
    .visita-card mat-card-content { padding: var(--ph-space-3) var(--ph-space-4); }
    .visita-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: var(--ph-space-2); }
    .visita-hora { display: flex; align-items: center; gap: var(--ph-space-1); font-weight: 600; font-size: 1rem; }
    .visita-inquilino { display: flex; align-items: center; gap: var(--ph-space-1); font-size: 0.9rem; color: var(--ph-gray-700); }
    .visita-nota { font-size: 0.82rem; color: var(--ph-gray-500); margin: var(--ph-space-2) 0 0; font-style: italic; }
    .visita-estado { font-size: 0.75rem; font-weight: 700; padding: 2px 10px; border-radius: 999px; background: #d1fae5; color: #065f46; }
    .visita-estado.cancelada { background: var(--ph-gray-100); color: var(--ph-gray-500); }
    .visita-pago { display: flex; align-items: center; gap: var(--ph-space-1); font-size: 0.82rem; margin-top: var(--ph-space-2); color: var(--ph-gray-600); }
    .pago-estado { font-weight: 600; }
  `],
})
export class GaritaGestorComponent implements OnInit {
  private readonly garitaService = inject(GaritaService);

  readonly cargandoVisitas = signal(true);
  readonly visitasHoy = signal<VisitaGaritaDto[]>([]);
  readonly fechaHoy = new Date();

  ngOnInit() { this.recargarVisitas(); }

  recargarVisitas() {
    this.cargandoVisitas.set(true);
    const hoy = new Date().toISOString().split('T')[0];
    this.garitaService.getVisitas(hoy).subscribe({
      next: v => { this.visitasHoy.set(v); this.cargandoVisitas.set(false); },
      error: () => this.cargandoVisitas.set(false),
    });
  }
}
