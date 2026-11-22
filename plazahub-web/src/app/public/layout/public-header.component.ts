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

        <a class="brand" routerLink="/plazas/alquiler">
          <span class="brand-icon">P</span>
          Aparkio
        </a>

        <nav>
          <a class="nav-link" routerLink="/plazas/alquiler" routerLinkActive="nav-active">Alquiler</a>
          <a class="nav-link" routerLink="/plazas/comprar" routerLinkActive="nav-active">Comprar</a>
          @if (feature.isActive('FLEX')) {
            <a class="nav-link" routerLink="/aparcar-ahora" routerLinkActive="nav-active">Aparcar ahora</a>
          }
          <a class="nav-cta" routerLink="/auth/login">
            Acceder
            <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><line x1="5" y1="12" x2="19" y2="12"/><polyline points="12 5 19 12 12 19"/></svg>
          </a>
        </nav>

      </div>
    </header>
  `,
  styles: [`
    header {
      position: sticky;
      top: 0;
      z-index: 100;
      background: rgba(255,255,255,0.97);
      border-bottom: 1px solid rgba(13,33,55,0.08);
      transition: box-shadow var(--ph-transition), backdrop-filter var(--ph-transition);
      backdrop-filter: blur(0px);
    }
    header.scrolled {
      box-shadow: 0 2px 16px rgba(13,33,55,0.10);
      backdrop-filter: blur(12px);
    }
    .header-inner {
      display: flex;
      align-items: center;
      justify-content: space-between;
      height: 66px;
    }

    /* ── Marca ── */
    .brand {
      display: flex;
      align-items: center;
      gap: 10px;
      text-decoration: none;
      color: #0D2137;
      font-size: 1.15rem;
      font-weight: 800;
      letter-spacing: -0.025em;
      transition: opacity var(--ph-transition-fast);
      &:hover { opacity: 0.8; }
    }
    .brand-icon {
      width: 32px; height: 32px;
      border-radius: 8px;
      background: linear-gradient(135deg, #1E5FAD 0%, #0E3D7A 100%);
      color: #fff;
      font-size: 0.85rem;
      font-weight: 900;
      display: flex; align-items: center; justify-content: center;
      letter-spacing: 0;
      flex-shrink: 0;
    }

    /* ── Nav links ── */
    nav {
      display: flex;
      align-items: center;
      gap: 4px;
    }

    .nav-link {
      text-decoration: none;
      color: #4B5563;
      font-size: 0.9rem;
      font-weight: 600;
      padding: 6px 14px;
      border-radius: 8px;
      position: relative;
      transition: color var(--ph-transition-fast), background var(--ph-transition-fast);
      letter-spacing: 0.01em;

      &:hover {
        color: #0D2137;
        background: rgba(13,33,55,0.05);
      }

      &.nav-active {
        color: #1E5FAD;
        background: rgba(30,95,173,0.07);
      }
    }

    /* ── CTA Acceder ── */
    .nav-cta {
      display: inline-flex;
      align-items: center;
      gap: 6px;
      text-decoration: none;
      color: #fff;
      font-size: 0.875rem;
      font-weight: 700;
      letter-spacing: 0.01em;
      padding: 9px 20px;
      border-radius: 10px;
      margin-left: 8px;
      background: linear-gradient(135deg, #0D2137 0%, #1B3F6B 100%);
      box-shadow: 0 2px 8px rgba(13,33,55,0.25);
      transition: transform var(--ph-transition-fast), box-shadow var(--ph-transition-fast), background var(--ph-transition-fast);

      svg { transition: transform var(--ph-transition-fast); }

      &:hover {
        transform: translateY(-1px);
        box-shadow: 0 6px 16px rgba(13,33,55,0.35);
        svg { transform: translateX(2px); }
      }
      &:active { transform: translateY(0); }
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
