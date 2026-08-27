import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { AdminService } from '../services/admin.service';

@Component({
  selector: 'app-gestores-admin',
  standalone: true,
  imports: [
    CommonModule, FormsModule, MatCardModule, MatButtonModule, MatIconModule,
    MatFormFieldModule, MatInputModule, MatSnackBarModule,
  ],
  template: `
    <div class="page-header">
      <h1 class="page-title">Gestores</h1>
    </div>

    <mat-card class="invitar-card">
      <mat-card-header>
        <mat-card-title>Invitar gestor</mat-card-title>
        <mat-card-subtitle>El gestor recibirá un email para completar su registro.</mat-card-subtitle>
      </mat-card-header>
      <mat-card-content>
        <mat-form-field appearance="outline" class="email-field">
          <mat-label>Email del gestor</mat-label>
          <input matInput type="email" [(ngModel)]="email" placeholder="gestor@ejemplo.com" />
          <mat-icon matPrefix>manage_accounts</mat-icon>
        </mat-form-field>
      </mat-card-content>
      <mat-card-actions>
        <button mat-raised-button color="primary"
                [disabled]="enviando() || !email"
                (click)="invitar()">
          <mat-icon>send</mat-icon> Enviar invitación
        </button>
      </mat-card-actions>
    </mat-card>

    <mat-card class="info-card">
      <mat-card-content>
        <p class="info-text">
          <mat-icon class="info-icon">info</mat-icon>
          Los gestores pueden abrir/cerrar turnos, registrar cobros, gestionar plazas delegadas
          y atender solicitudes de alquiler. Para ver los turnos realizados, ve a la sección
          <strong>Turnos</strong>.
        </p>
      </mat-card-content>
    </mat-card>
  `,
  styles: [`
    .page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: var(--ph-space-6); }
    .page-title { font-size: 1.5rem; font-weight: 700; margin: 0; }

    .invitar-card { max-width: 520px; margin-bottom: var(--ph-space-4); }
    .email-field { width: 100%; margin-top: var(--ph-space-3); }

    .info-card { max-width: 520px; background: color-mix(in srgb, var(--ph-primary) 6%, white); }
    .info-text { display: flex; align-items: flex-start; gap: var(--ph-space-2); margin: 0; font-size: 0.875rem; color: var(--ph-gray-700); }
    .info-icon { color: var(--ph-primary); flex-shrink: 0; margin-top: 2px; }
  `],
})
export class GestoresAdminComponent implements OnInit {
  private readonly adminService = inject(AdminService);
  private readonly snackBar = inject(MatSnackBar);

  readonly enviando = signal(false);
  email = '';
  private parkingId = '';

  ngOnInit(): void {
    this.adminService.getParkingActual().subscribe(p => { this.parkingId = p.id; });
  }

  invitar(): void {
    if (!this.email || !this.parkingId) return;
    this.enviando.set(true);
    this.adminService.invitar(this.email, 'GESTOR', this.parkingId).subscribe({
      next: () => {
        this.enviando.set(false);
        this.email = '';
        this.snackBar.open('Invitación enviada correctamente', 'OK', { duration: 3000 });
      },
      error: () => {
        this.enviando.set(false);
        this.snackBar.open('Error al enviar la invitación', 'OK', { duration: 4000 });
      },
    });
  }
}
