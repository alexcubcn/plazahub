import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-skeleton-card',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="skeleton-grid">
      @for (_ of items; track $index) {
        <div class="skeleton-card">
          <div class="skeleton-img shimmer"></div>
          <div class="skeleton-body">
            <div class="skeleton-line shimmer wide"></div>
            <div class="skeleton-line shimmer medium"></div>
            <div class="skeleton-line shimmer narrow"></div>
            <div class="skeleton-footer">
              <div class="skeleton-badge shimmer"></div>
              <div class="skeleton-price shimmer"></div>
            </div>
          </div>
        </div>
      }
    </div>
  `,
  styles: [`
    @keyframes shimmer {
      0%   { background-position: -200% 0; }
      100% { background-position:  200% 0; }
    }

    .shimmer {
      background: linear-gradient(90deg,
        var(--ph-gray-100) 25%,
        var(--ph-gray-300) 50%,
        var(--ph-gray-100) 75%
      );
      background-size: 200% 100%;
      animation: shimmer 1.5s infinite linear;
      border-radius: var(--ph-radius-sm);
    }

    .skeleton-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
      gap: var(--ph-space-6);
    }

    .skeleton-card {
      border-radius: var(--ph-radius);
      overflow: hidden;
      background: var(--ph-white);
      box-shadow: var(--ph-shadow);
      min-height: 280px;
    }

    .skeleton-img {
      height: 160px;
      border-radius: 0;
    }

    .skeleton-body {
      padding: var(--ph-space-4);
      display: flex;
      flex-direction: column;
      gap: var(--ph-space-3);
    }

    .skeleton-line {
      height: 14px;
      &.wide   { width: 85%; }
      &.medium { width: 65%; }
      &.narrow { width: 45%; }
    }

    .skeleton-footer {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-top: var(--ph-space-2);
    }

    .skeleton-badge { width: 80px; height: 24px; border-radius: 12px; }
    .skeleton-price { width: 70px; height: 20px; }
  `],
})
export class SkeletonCardComponent {
  @Input() count = 6;
  get items(): number[] { return Array(this.count).fill(0); }
}
