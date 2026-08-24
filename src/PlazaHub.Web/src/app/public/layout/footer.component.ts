import { Component } from '@angular/core';

@Component({
  selector: 'app-footer',
  standalone: true,
  template: `
    <footer>
      <p>© {{ year }} PlazaHub · Gestión de plazas de parking</p>
    </footer>
  `,
  styles: [`
    footer {
      background: #f5f5f5;
      border-top: 1px solid #e0e0e0;
      padding: 16px;
      text-align: center;
      color: #757575;
      font-size: 0.85rem;
      margin-top: auto;
    }
  `]
})
export class FooterComponent {
  readonly year = new Date().getFullYear();
}
