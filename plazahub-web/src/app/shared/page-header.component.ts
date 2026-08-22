import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-page-header',
  standalone: true,
  template: `
    <div class="page-header">
      <div class="page-header__text">
        <h1>{{ title }}</h1>
        @if (subtitle) {
          <p class="subtitle">{{ subtitle }}</p>
        }
      </div>
      <div class="page-header__actions">
        <ng-content />
      </div>
    </div>
    <hr class="divider" />
  `,
  styles: [`
    .page-header {
      display: flex;
      align-items: flex-start;
      justify-content: space-between;
      gap: var(--ph-space-4);
      flex-wrap: wrap;
    }
    h1 { margin: 0; }
    .subtitle {
      margin: var(--ph-space-1) 0 0;
      color: var(--ph-gray-500);
      font-size: 15px;
    }
    .page-header__actions {
      display: flex;
      align-items: center;
      gap: var(--ph-space-2);
      flex-shrink: 0;
    }
    .divider {
      border: none;
      border-top: 1px solid var(--ph-gray-300);
      margin: var(--ph-space-4) 0 var(--ph-space-6);
    }
  `]
})
export class PageHeaderComponent {
  @Input({ required: true }) title!: string;
  @Input() subtitle?: string;
}
