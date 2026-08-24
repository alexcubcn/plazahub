import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';

@Component({
  selector: 'app-aparcar-ahora',
  standalone: true,
  imports: [RouterLink, MatButtonModule],
  template: `
    <div class="placeholder">
      <span class="material-icons icon">directions_car</span>
      <h1>Aparcar ahora</h1>
      <p>Próximamente — Esta funcionalidad estará disponible en breve.</p>
      <a mat-stroked-button routerLink="/plazas/alquiler">Ver plazas disponibles</a>
    </div>
  `,
  styles: [`
    .placeholder {
      display: flex; flex-direction: column; align-items: center;
      justify-content: center; padding: 80px 24px; gap: 16px; text-align: center;
    }
    .icon { font-size: 72px; color: #bdbdbd; }
    h1 { margin: 0; color: #424242; }
    p { color: #757575; margin: 0; }
  `]
})
export class AparcarAhoraComponent {}
