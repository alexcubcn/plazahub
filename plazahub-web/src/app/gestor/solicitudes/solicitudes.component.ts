import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { GestorService, SolicitudGestor } from '../services/gestor.service';

@Component({
  selector: 'app-solicitudes-gestor',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSnackBarModule,
    MatProgressSpinnerModule,
  ],
  template: `
    <h1 class="page-title">Solicitudes de alquiler</h1>

    @if (cargando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else if (solicitudes().length === 0) {
      <p class="empty-state">No hay solicitudes pendientes.</p>
    } @else {
      <div class="solicitudes-list">
        @for (sol of solicitudes(); track sol.id) {
          <mat-card class="sol-card">
            <mat-card-content>
              <div class="sol-header">
                <div class="sol-info">
                  <span class="sol-nombre">{{ sol.nombre }}</span>
                  <span class="sol-plaza">Plaza {{ sol.numeroPlaza }}</span>
                  <span class="sol-contacto">{{ sol.email }} · {{ sol.telefono }}</span>
                  @if (sol.mensaje) {
                    <span class="sol-mensaje">{{ sol.mensaje }}</span>
                  }
                  <span class="sol-fecha">{{ sol.createdAt | date:'dd/MM/yyyy HH:mm' }}</span>
                </div>
              </div>

              @if (rechazando()[sol.id]) {
                <div class="rechazo-form">
                  <button mat-button (click)="cancelarRechazo(sol.id)">Cancelar</button>
                  <button mat-raised-button color="warn"
                          [disabled]="procesando()[sol.id]"
                          (click)="confirmarRechazo(sol)">
                    Confirmar rechazo
                  </button>
                </div>
              } @else {
                <div class="sol-actions">
                  <button mat-raised-button color="primary"
                          [disabled]="procesando()[sol.id]"
                          (click)="aprobar(sol)">
                    <mat-icon>check_circle</mat-icon> Aprobar
                  </button>
                  <button mat-stroked-button color="warn"
                          [disabled]="procesando()[sol.id]"
                          (click)="iniciarRechazo(sol.id)">
                    <mat-icon>cancel</mat-icon> Rechazar
                  </button>
                </div>
              }
            </mat-card-content>
          </mat-card>
        }
      </div>
    }
  `,
  styles: [`
    .page-title { font-size: 1.5rem; font-weight: 700; margin-bottom: var(--ph-space-6); }
    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-8); }
    .empty-state { color: var(--ph-gray-500); }

    .solicitudes-list { display: flex; flex-direction: column; gap: var(--ph-space-3); }

    .sol-card mat-card-content { padding: var(--ph-space-4); }

    .sol-header { margin-bottom: var(--ph-space-3); }
    .sol-info { display: flex; flex-direction: column; gap: 4px; }
    .sol-nombre { font-weight: 700; font-size: 1rem; }
    .sol-plaza { font-weight: 600; color: var(--ph-primary); font-size: 0.9rem; }
    .sol-contacto { font-size: 0.875rem; color: var(--ph-gray-600); }
    .sol-mensaje { font-size: 0.875rem; color: var(--ph-gray-600); font-style: italic; }
    .sol-fecha { font-size: 0.75rem; color: var(--ph-gray-400); }

    .sol-actions, .rechazo-form { display: flex; gap: var(--ph-space-2); flex-wrap: wrap; align-items: center; }
  `],
})
export class SolicitudesGestorComponent implements OnInit {
  private readonly gestorService = inject(GestorService);
  private readonly snackBar = inject(MatSnackBar);

  readonly cargando = signal(true);
  readonly solicitudes = signal<SolicitudGestor[]>([]);
  readonly procesando = signal<Record<string, boolean>>({});
  readonly rechazando = signal<Record<string, boolean>>({});

  ngOnInit(): void {
    this.cargarSolicitudes();
  }

  private cargarSolicitudes(): void {
    this.cargando.set(true);
    this.gestorService.getSolicitudesPendientes().subscribe({
      next: data => { this.solicitudes.set(data); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }

  aprobar(sol: SolicitudGestor): void {
    this.setProcessing(sol.id, true);
    this.gestorService.aprobarSolicitud(sol.id).subscribe({
      next: () => {
        this.snackBar.open('Solicitud aprobada', 'OK', { duration: 3000 });
        this.cargarSolicitudes();
      },
      error: () => {
        this.setProcessing(sol.id, false);
        this.snackBar.open('Error al aprobar', 'OK', { duration: 4000 });
      },
    });
  }

  iniciarRechazo(id: string): void {
    this.rechazando.update(m => ({ ...m, [id]: true }));
  }

  cancelarRechazo(id: string): void {
    this.rechazando.update(m => ({ ...m, [id]: false }));
  }

  confirmarRechazo(sol: SolicitudGestor): void {
    this.setProcessing(sol.id, true);
    this.gestorService.rechazarSolicitud(sol.id).subscribe({
      next: () => {
        this.snackBar.open('Solicitud rechazada', 'OK', { duration: 3000 });
        this.cargarSolicitudes();
      },
      error: () => {
        this.setProcessing(sol.id, false);
        this.snackBar.open('Error al rechazar', 'OK', { duration: 4000 });
      },
    });
  }

  private setProcessing(id: string, value: boolean): void {
    this.procesando.update(m => ({ ...m, [id]: value }));
  }
}
