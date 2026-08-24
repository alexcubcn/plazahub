import { Component } from '@angular/core';

@Component({
  selector: 'app-public-footer',
  standalone: true,
  template: `
    <footer>
      <div class="ph-container footer-inner">
        <span class="brand">ParkingHub</span>
        <span class="copy">© {{ year }} · Gestión de plazas de parking</span>
      </div>
    </footer>
  `,
  styles: [`
    footer {
      background: var(--ph-gray-900);
      color: var(--ph-gray-300);
      padding: var(--ph-space-6) 0;
      margin-top: auto;
    }
    .footer-inner {
      display: flex;
      align-items: center;
      justify-content: space-between;
      flex-wrap: wrap;
      gap: var(--ph-space-2);
    }
    .brand {
      font-weight: 700;
      font-size: 1rem;
      color: var(--ph-white);
      letter-spacing: -0.02em;
    }
    .copy { font-size: 13px; }
  `]
})
export class PublicFooterComponent {
  readonly year = new Date().getFullYear();
}
