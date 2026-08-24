import { Component, HostListener, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { ParkingService } from '../../core/services/parking.service';
import { FeatureService } from '../../core/services/feature.service';

@Component({
  selector: 'app-public-header',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, MatButtonModule],
  template: `
    <header [class.scrolled]="scrolled()">
      <div class="ph-container header-inner">
        <a class="brand" routerLink="/plazas/alquiler">ParkingHub</a>
        <nav>
          <a mat-button routerLink="/plazas/alquiler" routerLinkActive="active">Alquiler</a>
          <a mat-button routerLink="/plazas/comprar" routerLinkActive="active">Comprar</a>
          @if (feature.isActive('FLEX')) {
            <a mat-button routerLink="/aparcar-ahora" routerLinkActive="active">Aparcar ahora</a>
          }
          <a mat-flat-button color="primary" routerLink="/auth/login">Acceder</a>
        </nav>
      </div>
    </header>
  `,
  styles: [`
    header {
      position: sticky;
      top: 0;
      z-index: 100;
      background: var(--ph-white);
      border-bottom: 1px solid var(--ph-gray-300);
      transition: box-shadow var(--ph-transition);
    }
    header.scrolled {
      box-shadow: var(--ph-shadow-sm);
    }
    .header-inner {
      display: flex;
      align-items: center;
      justify-content: space-between;
      height: 60px;
    }
    .brand {
      font-size: 1.2rem;
      font-weight: 700;
      color: var(--ph-primary);
      text-decoration: none;
      letter-spacing: -0.02em;
    }
    nav { display: flex; gap: var(--ph-space-1); }
    nav a {
      color: var(--ph-gray-700) !important;
      font-weight: 500;
      font-size: 14px;
      border-radius: var(--ph-radius-sm);
      transition: color var(--ph-transition), background var(--ph-transition);
    }
    nav a:hover {
      color: var(--ph-primary) !important;
      background: var(--ph-primary-50) !important;
    }
    nav a.active {
      color: var(--ph-primary) !important;
      background: var(--ph-primary-50) !important;
      border-bottom: 2px solid var(--ph-primary);
    }
  `]
})
export class PublicHeaderComponent {
  readonly parking = inject(ParkingService);
  readonly feature = inject(FeatureService);
  readonly scrolled = signal(false);

  @HostListener('window:scroll')
  onScroll(): void {
    this.scrolled.set(window.scrollY > 10);
  }
}
