import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { AppSpinnerComponent } from '../../shared/app-spinner.component';
import { AdminService, TurnoAdmin, ConfiguracionTurnos, HorarioTurno } from '../services/admin.service';
import { forkJoin } from 'rxjs';

@Component({
  selector: 'app-turnos-admin',
  standalone: true,
  imports: [
    CommonModule, FormsModule, MatCardModule, MatButtonModule, MatIconModule,
    MatTabsModule, MatFormFieldModule, MatInputModule, MatSnackBarModule, AppSpinnerComponent,
  ],
  template: `
    <h1 class="page-title">Turnos del gestor</h1>

    <mat-tab-group>
      <!-- ── Historial ─────────────────────────────────────── -->
      <mat-tab label="Historial de turnos">
        @if (cargando()) {
          <div class="spinner-wrap"><app-spinner diameter="40" /></div>
        } @else if (turnos().length === 0) {
          <p class="empty-state">No hay turnos cerrados aún.</p>
        } @else {
          <div class="turnos-list">
            @for (t of turnos(); track t.id) {
              <mat-card class="turno-card">
                <mat-card-content>
                  <div class="turno-header">
                    <div class="turno-info">
                      <div class="turno-gestor-row">
                        <span class="turno-gestor">{{ t.nombreGestor }}</span>
                        @if (t.tipoTurno === 'VIGILANCIA') {
                          <span class="badge-vigilancia"><mat-icon>security</mat-icon> Vigilancia</span>
                        }
                      </div>
                      <span class="turno-fecha">
                        {{ t.fechaInicio | date:'dd/MM/yyyy HH:mm' }}
                        @if (t.fechaFin) { → {{ t.fechaFin | date:'HH:mm' }} }
                      </span>
                    </div>
                    <div class="turno-resumen">
                      @if (t.efectivoCobrado != null) {
                        <span class="turno-stat">Cobrado: <strong>{{ t.efectivoCobrado | currency:'EUR':'symbol':'1.2-2' }}</strong></span>
                        <span class="turno-stat">Entregado: <strong>{{ t.efectivoEntregadoPropietarios | currency:'EUR':'symbol':'1.2-2' }}</strong></span>
                        <span class="turno-stat">En caja: <strong>{{ t.efectivoEnCajaCierre | currency:'EUR':'symbol':'1.2-2' }}</strong></span>
                      }
                    </div>
                  </div>
                  @if (t.notasCierre) {
                    <p class="turno-notas">{{ t.notasCierre }}</p>
                  }
                </mat-card-content>
              </mat-card>
            }
          </div>
        }
      </mat-tab>

      <!-- ── Configuración ─────────────────────────────────── -->
      <mat-tab label="Configuración de turnos">
        @if (cargandoConfig()) {
          <div class="spinner-wrap"><app-spinner diameter="40" /></div>
        } @else if (config()) {
          <mat-card class="config-card">
            <mat-card-header><mat-card-title>Horarios</mat-card-title></mat-card-header>
            <mat-card-content>
              <div class="horarios-grid">
                @for (h of horarios(); track h.numero) {
                  <mat-card class="horario-item">
                    <mat-card-content>
                      <p class="horario-nombre"><strong>Turno {{ h.numero }}: {{ h.nombre }}</strong></p>
                      <div class="horario-horas">
                        <mat-form-field appearance="outline" class="hora-field">
                          <mat-label>Inicio</mat-label>
                          <input matInput type="time" [(ngModel)]="h.horaInicio" />
                        </mat-form-field>
                        <mat-form-field appearance="outline" class="hora-field">
                          <mat-label>Fin</mat-label>
                          <input matInput type="time" [(ngModel)]="h.horaFin" />
                        </mat-form-field>
                      </div>
                    </mat-card-content>
                  </mat-card>
                }
              </div>
            </mat-card-content>
            <mat-card-actions>
              <button mat-raised-button color="primary"
                      [disabled]="guardando()"
                      (click)="guardarConfig()">
                <mat-icon>save</mat-icon> Guardar cambios
              </button>
            </mat-card-actions>
          </mat-card>
        }
      </mat-tab>
    </mat-tab-group>
  `,
  styles: [`
    .page-title { font-size: 1.5rem; font-weight: 700; margin: 0 0 var(--ph-space-4); }
    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-8); }
    .empty-state { color: var(--ph-gray-500); padding: var(--ph-space-4) 0; }

    .turnos-list { display: flex; flex-direction: column; gap: var(--ph-space-3); padding: var(--ph-space-4) 0; }
    .turno-card mat-card-content { padding: var(--ph-space-4); }
    .turno-header { display: flex; justify-content: space-between; align-items: flex-start; flex-wrap: wrap; gap: var(--ph-space-2); }
    .turno-info { display: flex; flex-direction: column; gap: 2px; }
    .turno-gestor-row { display: flex; align-items: center; gap: var(--ph-space-2); }
    .turno-gestor { font-weight: 700; }
    .badge-vigilancia { display: inline-flex; align-items: center; gap: 3px; font-size: 0.7rem; font-weight: 600; padding: 2px 8px; border-radius: 12px; background: #ede9fe; color: #6d28d9; mat-icon { font-size: 13px; width: 13px; height: 13px; } }
    .turno-fecha { font-size: 0.875rem; color: var(--ph-gray-600); }
    .turno-resumen { display: flex; flex-direction: column; align-items: flex-end; gap: 2px; }
    .turno-stat { font-size: 0.875rem; color: var(--ph-gray-600); }
    .turno-notas { font-size: 0.875rem; color: var(--ph-gray-500); font-style: italic; margin: var(--ph-space-2) 0 0; }

    .config-card { margin-top: var(--ph-space-4); }
    .horarios-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(260px, 1fr)); gap: var(--ph-space-3); margin: var(--ph-space-3) 0; }
    .horario-item mat-card-content { padding: var(--ph-space-3); }
    .horario-nombre { margin: 0 0 var(--ph-space-2); font-size: 0.9rem; }
    .horario-horas { display: flex; gap: var(--ph-space-2); }
    .hora-field { flex: 1; }
  `],
})
export class TurnosAdminComponent implements OnInit {
  private readonly adminService = inject(AdminService);
  private readonly snackBar = inject(MatSnackBar);

  readonly cargando = signal(true);
  readonly cargandoConfig = signal(true);
  readonly guardando = signal(false);
  readonly turnos = signal<TurnoAdmin[]>([]);
  readonly config = signal<ConfiguracionTurnos | null>(null);
  readonly horarios = signal<HorarioTurno[]>([]);
  private parkingId = '';

  ngOnInit(): void {
    this.adminService.getParkingActual().subscribe({
      next: p => {
        this.parkingId = p.id;
        this.cargarConfig();
      },
      error: () => this.cargandoConfig.set(false),
    });
    this.cargarTurnos();
  }

  private cargarTurnos(): void {
    this.adminService.getHistorialTurnos().subscribe({
      next: data => { this.turnos.set(data); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }

  private cargarConfig(): void {
    this.adminService.getConfiguracionTurnos(this.parkingId).subscribe({
      next: cfg => {
        this.config.set(cfg);
        this.horarios.set(cfg.horarios.map(h => ({ ...h })));
        this.cargandoConfig.set(false);
      },
      error: () => this.cargandoConfig.set(false),
    });
  }

  guardarConfig(): void {
    this.guardando.set(true);
    const req = { numTurnos: this.horarios().length, horarios: this.horarios() };
    this.adminService.actualizarConfiguracionTurnos(this.parkingId, req).subscribe({
      next: () => {
        this.guardando.set(false);
        this.snackBar.open('Configuración guardada', 'OK', { duration: 2000 });
      },
      error: () => {
        this.guardando.set(false);
        this.snackBar.open('Error al guardar la configuración', 'OK', { duration: 4000 });
      },
    });
  }
}
