import { Component } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-parking-inactivo',
  standalone: true,
  imports: [MatIconModule, MatButtonModule, RouterLink],
  template: `
    <div class="error-page">
      <mat-icon class="error-icon">block</mat-icon>
      <h1>Servicio no disponible</h1>
      <p>Este parking está temporalmente inactivo.</p>
      <p class="subtitle">Si crees que se trata de un error, contacta con el administrador de tu parking.</p>
      <a mat-stroked-button routerLink="/auth/login">Volver al inicio</a>
    </div>
  `,
  styles: [`
    .error-page {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      min-height: 100vh;
      gap: 16px;
      text-align: center;
      padding: 24px;
    }
    .error-icon {
      font-size: 72px;
      width: 72px;
      height: 72px;
      color: var(--mat-sys-error, #c62828);
    }
    h1 { margin: 0; font-size: 1.8rem; }
    p { margin: 0; color: var(--mat-sys-on-surface-variant, #666); max-width: 400px; }
    .subtitle { font-size: 0.875rem; }
  `],
})
export class ParkingInactivoComponent {}
