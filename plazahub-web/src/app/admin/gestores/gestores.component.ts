import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { AdminService } from '../services/admin.service';

@Component({
  selector: 'app-gestores-admin',
  standalone: true,
  imports: [
    CommonModule, FormsModule, MatCardModule, MatButtonModule, MatIconModule,
    MatFormFieldModule, MatInputModule, MatSelectModule, MatSnackBarModule,
  ],
  template: `
    <div class="page-header">
      <h1 class="page-title">Personal</h1>
    </div>

    <mat-card class="invitar-card">
      <mat-card-header>
        <mat-card-title>Invitar personal</mat-card-title>
        <mat-card-subtitle>La persona recibirá un email para completar su registro.</mat-card-subtitle>
      </mat-card-header>
      <mat-card-content>
        <div class="form-fields">
          <mat-form-field appearance="outline">
            <mat-label>Email</mat-label>
            <input matInput type="email" [(ngModel)]="email" placeholder="personal@ejemplo.com" />
            <mat-icon matPrefix>email</mat-icon>
          </mat-form-field>
          <mat-form-field appearance="outline">
            <mat-label>Rol</mat-label>
            <mat-select [(ngModel)]="rol">
              <mat-option value="GESTOR">
                <div class="rol-option">
                  <mat-icon>manage_accounts</mat-icon>
                  <div>
                    <span class="rol-nombre">Gestor</span>
                    <span class="rol-desc">Turnos, cobros, plazas delegadas</span>
                  </div>
                </div>
              </mat-option>
              <mat-option value="VIGILANTE">
                <div class="rol-option">
                  <mat-icon>security</mat-icon>
                  <div>
                    <span class="rol-nombre">Vigilante</span>
                    <span class="rol-desc">Turnos de vigilancia, incidencias de seguridad</span>
                  </div>
                </div>
              </mat-option>
            </mat-select>
          </mat-form-field>
        </div>
      </mat-card-content>
      <mat-card-actions>
        <button mat-raised-button color="primary"
                [disabled]="enviando() || !email || !rol"
                (click)="invitar()">
          <mat-icon>send</mat-icon> Enviar invitación
        </button>
      </mat-card-actions>
    </mat-card>

    <div class="info-cards">
      <mat-card class="info-card">
        <mat-card-content>
          <p class="info-text">
            <mat-icon class="info-icon">manage_accounts</mat-icon>
            <span><strong>Gestor</strong> — puede abrir/cerrar turnos, registrar cobros, gestionar plazas delegadas y atender solicitudes de alquiler.</span>
          </p>
        </mat-card-content>
      </mat-card>
      <mat-card class="info-card">
        <mat-card-content>
          <p class="info-text">
            <mat-icon class="info-icon" style="color:#6d28d9">security</mat-icon>
            <span><strong>Vigilante</strong> — puede abrir/cerrar turnos de vigilancia y registrar incidencias de seguridad. Sin acceso a datos económicos.</span>
          </p>
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    .page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: var(--ph-space-6); }
    .page-title { font-size: 1.5rem; font-weight: 700; margin: 0; }

    .invitar-card { max-width: 520px; margin-bottom: var(--ph-space-4); }
    .form-fields { display: flex; flex-direction: column; gap: var(--ph-space-3); margin-top: var(--ph-space-3); }

    .rol-option { display: flex; align-items: center; gap: var(--ph-space-2); }
    .rol-option mat-icon { color: var(--ph-gray-500); flex-shrink: 0; }
    .rol-nombre { display: block; font-weight: 600; font-size: 0.9rem; }
    .rol-desc { display: block; font-size: 0.75rem; color: var(--ph-gray-500); }

    .info-cards { max-width: 520px; display: flex; flex-direction: column; gap: var(--ph-space-3); }
    .info-card { background: color-mix(in srgb, var(--ph-primary) 6%, white); }
    .info-text { display: flex; align-items: flex-start; gap: var(--ph-space-2); margin: 0; font-size: 0.875rem; color: var(--ph-gray-700); }
    .info-icon { color: var(--ph-primary); flex-shrink: 0; margin-top: 2px; }
  `],
})
export class GestoresAdminComponent implements OnInit {
  private readonly adminService = inject(AdminService);
  private readonly snackBar = inject(MatSnackBar);

  readonly enviando = signal(false);
  email = '';
  rol = 'GESTOR';
  private parkingId = '';

  ngOnInit(): void {
    this.adminService.getParkingActual().subscribe(p => { this.parkingId = p.id; });
  }

  invitar(): void {
    if (!this.email || !this.parkingId) return;
    this.enviando.set(true);
    this.adminService.invitar(this.email, this.rol, this.parkingId).subscribe({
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
