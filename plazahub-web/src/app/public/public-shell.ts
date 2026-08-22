import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { PublicHeaderComponent } from './layout/public-header.component';
import { PublicFooterComponent } from './layout/public-footer.component';

@Component({
  selector: 'app-public-shell',
  standalone: true,
  imports: [RouterOutlet, PublicHeaderComponent, PublicFooterComponent],
  template: `
    <div class="layout">
      <app-public-header />
      <main class="content">
        <router-outlet />
      </main>
      <app-public-footer />
    </div>
  `,
  styles: [`
    .layout { display: flex; flex-direction: column; min-height: 100vh; }
    .content { flex: 1; padding: 24px 16px; max-width: 1200px; margin: 0 auto; width: 100%; }
  `]
})
export class PublicShellComponent {}
