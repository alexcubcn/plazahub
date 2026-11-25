import {
  Component,
  OnDestroy,
  OnInit,
  input,
  output,
  signal,
} from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';

const PHOTOS = [
  'headers/h1.jpg',
  'headers/h2.jpg',
  'headers/h3.jpg',
  'headers/h4.jpg',
  'headers/h5.jpg',
  'headers/h6.jpg',
];

const SLIDE_DURATION = 12000;
const FADE_DURATION  = 2500;

@Component({
  selector: 'app-portal-header',
  standalone: true,
  imports: [MatIconModule, MatButtonModule],
  template: `
    <header class="ph-header">
      <!-- Photo slides -->
      @for (photo of photos; track photo; let i = $index) {
        <div
          class="ph-slide"
          [class.ph-slide--active]="activeIndex() === i"
          [style.background-image]="'url(' + photo + ')'"
          [attr.aria-hidden]="activeIndex() !== i">
        </div>
      }

      <!-- Gradient overlay -->
      <div class="ph-overlay"></div>

      <!-- Controls overlay -->
      <div class="ph-controls">
        <button
          mat-icon-button
          class="ph-menu-btn"
          (click)="menuClick.emit()"
          aria-label="Abrir menú">
          <mat-icon>menu</mat-icon>
        </button>
        <span class="ph-title">{{ title() }}</span>
      </div>
    </header>
  `,
  styles: [`
    .ph-header {
      position: relative;
      flex-shrink: 0;
      height: 160px;
      overflow: hidden;
      border-radius: 16px;
      margin: 16px 16px 16px;
      z-index: 2;
      box-shadow: 0 4px 20px rgba(0,0,0,0.35);
    }

    /* ---- Slides ---- */
    .ph-slide {
      position: absolute;
      inset: 0;
      background-size: cover;
      background-position: center;
      opacity: 0;
      transition: opacity 2500ms ease-in-out;
      will-change: opacity, transform;
      animation: ph-kenburns 20s ease-in-out infinite alternate;
    }

    .ph-slide--active {
      opacity: 1;
    }

    @keyframes ph-kenburns {
      0%   { transform: scale(1.08) translateY(-2%); }
      100% { transform: scale(1.00) translateY(2%);  }
    }

    /* ---- Gradient overlay ---- */
    .ph-overlay {
      position: absolute;
      inset: 0;
      background: linear-gradient(
        to bottom,
        rgba(0, 0, 0, 0.18) 0%,
        rgba(0, 0, 0, 0.55) 100%
      );
      pointer-events: none;
    }

    /* ---- Controls ---- */
    .ph-controls {
      position: absolute;
      bottom: 0;
      left: 0;
      right: 0;
      display: flex;
      align-items: center;
      gap: 8px;
      padding: 10px 12px 12px;
    }

    .ph-menu-btn {
      color: white !important;
      flex-shrink: 0;
    }

    .ph-title {
      color: white;
      font-size: 1rem;
      font-weight: 700;
      letter-spacing: 0.01em;
      text-shadow: 0 1px 4px rgba(0,0,0,0.5);
      flex: 1;
      white-space: nowrap;
      overflow: hidden;
      text-overflow: ellipsis;
    }
  `],
})
export class PortalHeaderComponent implements OnInit, OnDestroy {
  readonly title = input<string>('Aparkio');
  readonly menuClick = output<void>();

  readonly photos = PHOTOS;
  readonly activeIndex = signal(0);

  private timer?: ReturnType<typeof setInterval>;

  ngOnInit(): void {
    this.timer = setInterval(() => {
      this.activeIndex.update(i => (i + 1) % PHOTOS.length);
    }, SLIDE_DURATION);
  }

  ngOnDestroy(): void {
    clearInterval(this.timer);
  }
}
