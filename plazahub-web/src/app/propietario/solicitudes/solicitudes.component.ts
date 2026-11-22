import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { HttpClient, HttpParams } from '@angular/common/http';
import { map } from 'rxjs/operators';

interface SolicitudPropietario {
  id: string;
  plazaId: string;
  numeroPlaza: string;
  nombre: string;
  email: string;
  telefono?: string;
  mensaje?: string;
  estado: string;
  createdAt: string;
}

@Component({
  selector: 'app-solicitudes-propietario',
  standalone: true,
  imports: [
    CommonModule, MatCardModule, MatButtonModule, MatChipsModule,
    MatIconModule, MatSnackBarModule, MatProgressSpinnerModule,
  ],
  template: `
    <div class="page-header">
      <h1 class="page-title">Solicitudes de alquiler</h1>
    </div>

    @if (cargando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else if (solicitudes().length === 0) {
      <p class="empty-state">No tienes solicitudes pendientes.</p>
    } @else {
      <div class="solicitudes-list">
        @for (s of solicitudes(); track s.id) {
          <mat-card class="solicitud-card">
            <mat-card-content>
              <div class="solicitud-header">
                <div class="solicitud-info">
                  <span class="solicitud-plaza">Plaza {{ s.numeroPlaza }}</span>
                  <span class="solicitud-nombre">{{ s.nombre }}</span>
                  <span class="solicitud-email">{{ s.email }}</span>
                  @if (s.telefono) { <span class="solicitud-tel">{{ s.telefono }}</span> }
                  @if (s.mensaje) { <p class="solicitud-mensaje">"{{ s.mensaje }}"</p> }
                </div>
                <div class="solicitud-meta">
                  <mat-chip [class]="'estado-' + s.estado.toLowerCase()">{{ s.estado }}</mat-chip>
                  <span class="solicitud-fecha">{{ s.createdAt | date:'dd/MM/yyyy' }}</span>
                </div>
              </div>
              @if (s.estado === 'PENDIENTE') {
                <div class="solicitud-actions">
                  <button mat-raised-button color="primary"
                          [disabled]="procesando()[s.id]"
                          (click)="aprobar(s)">
                    <mat-icon>check_circle</mat-icon> Aprobar
                  </button>
                  <button mat-stroked-button color="warn"
                          [disabled]="procesando()[s.id]"
                          (click)="rechazar(s)">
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
    .page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: var(--ph-space-6); }
    .page-title { font-size: 1.5rem; font-weight: 700; margin: 0; }
    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-8); }
    .empty-state { color: var(--ph-gray-500); }
    .solicitudes-list { display: flex; flex-direction: column; gap: var(--ph-space-3); }
    .solicitud-card mat-card-content { padding: var(--ph-space-4); }
    .solicitud-header { display: flex; justify-content: space-between; align-items: flex-start; gap: var(--ph-space-3); margin-bottom: var(--ph-space-3); }
    .solicitud-info { display: flex; flex-direction: column; gap: 3px; }
    .solicitud-plaza { font-weight: 700; }
    .solicitud-nombre { font-weight: 600; }
    .solicitud-email, .solicitud-tel { font-size: 0.875rem; color: var(--ph-gray-600); }
    .solicitud-mensaje { font-size: 0.875rem; color: var(--ph-gray-500); font-style: italic; margin: var(--ph-space-1) 0 0; }
    .solicitud-meta { display: flex; flex-direction: column; align-items: flex-end; gap: var(--ph-space-1); }
    .solicitud-fecha { font-size: 0.75rem; color: var(--ph-gray-400); }
    .solicitud-actions { display: flex; gap: var(--ph-space-2); }
    .estado-pendiente { --mdc-chip-label-text-color: #b45309; background: #fef3c7 !important; }
    .estado-aprobada { --mdc-chip-label-text-color: #16a34a; background: #dcfce7 !important; }
    .estado-rechazada { --mdc-chip-label-text-color: #dc2626; background: #fee2e2 !important; }
  `],
})
export class SolicitudesPropietarioComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly snackBar = inject(MatSnackBar);

  readonly cargando = signal(true);
  readonly solicitudes = signal<SolicitudPropietario[]>([]);
  readonly procesando = signal<Record<string, boolean>>({});

  ngOnInit(): void { this.cargar(); }

  cargar(): void {
    this.cargando.set(true);
    const params = new HttpParams().set('estado', 'PENDIENTE');
    this.http.get<{ data: SolicitudPropietario[] }>('/api/v1/solicitudes-alquiler', { params })
      .pipe(map(r => r.data ?? []))
      .subscribe({
        next: data => { this.solicitudes.set(data); this.cargando.set(false); },
        error: () => this.cargando.set(false),
      });
  }

  aprobar(s: SolicitudPropietario): void {
    this.procesando.update(m => ({ ...m, [s.id]: true }));
    this.http.patch(`/api/v1/solicitudes-alquiler/${s.id}/estado`, { estado: 'APROBADA' }).subscribe({
      next: () => {
        this.snackBar.open('Solicitud aprobada. Se ha enviado la invitación al solicitante.', 'OK', { duration: 4000 });
        this.cargar();
      },
      error: (err) => {
        this.procesando.update(m => ({ ...m, [s.id]: false }));
        const msg = err?.error?.error ?? 'Error al aprobar la solicitud';
        this.snackBar.open(msg, 'OK', { duration: 4000 });
      },
    });
  }

  rechazar(s: SolicitudPropietario): void {
    this.procesando.update(m => ({ ...m, [s.id]: true }));
    this.http.patch(`/api/v1/solicitudes-alquiler/${s.id}/estado`, { estado: 'RECHAZADA' }).subscribe({
      next: () => {
        this.snackBar.open('Solicitud rechazada', 'OK', { duration: 2000 });
        this.cargar();
      },
      error: () => {
        this.procesando.update(m => ({ ...m, [s.id]: false }));
        this.snackBar.open('Error al rechazar la solicitud', 'OK', { duration: 4000 });
      },
    });
  }
}
