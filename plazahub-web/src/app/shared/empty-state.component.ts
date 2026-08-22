import { Component, Input, Output, EventEmitter } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';

@Component({
  selector: 'app-empty-state',
  standalone: true,
  imports: [MatIconModule, MatButtonModule],
  template: `
    <div class="empty-state">
      <mat-icon class="icon">{{ icon }}</mat-icon>
      <h3 class="title">{{ title }}</h3>
      <p class="message">{{ message }}</p>
      @if (actionLabel) {
        <button mat-flat-button (click)="action.emit()">{{ actionLabel }}</button>
      }
    </div>
  `,
  styles: [`
    .empty-state {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      padding: var(--ph-space-16) var(--ph-space-8);
      text-align: center;
      gap: var(--ph-space-3);
    }
    .icon {
      font-size: 56px;
      width: 56px;
      height: 56px;
      color: var(--ph-gray-300);
    }
    .title {
      font-size: 18px;
      font-weight: 600;
      color: var(--ph-gray-700);
      margin: 0;
    }
    .message {
      font-size: 15px;
      color: var(--ph-gray-500);
      margin: 0;
      max-width: 360px;
    }
    button { margin-top: var(--ph-space-2); }
  `]
})
export class EmptyStateComponent {
  @Input() icon = 'inbox';
  @Input({ required: true }) title!: string;
  @Input({ required: true }) message!: string;
  @Input() actionLabel?: string;
  @Output() action = new EventEmitter<void>();
}
