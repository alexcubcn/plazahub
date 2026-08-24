import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-galeria',
  standalone: true,
  template: `
    @if (fotos && fotos.length > 0) {
      <div class="galeria">
        <img [src]="fotos[0]" [alt]="'Foto de plaza'" class="foto-principal" />
        @if (fotos.length > 1) {
          <div class="miniaturas">
            @for (foto of fotos.slice(1, 4); track foto) {
              <img [src]="foto" alt="Foto adicional" class="miniatura" />
            }
          </div>
        }
      </div>
    } @else {
      <div class="placeholder-foto">
        <span class="material-icons">local_parking</span>
        <span>Sin fotos disponibles</span>
      </div>
    }
  `,
  styles: [`
    .galeria { display: flex; flex-direction: column; gap: 8px; }
    .foto-principal { width: 100%; height: 280px; object-fit: cover; border-radius: 8px; }
    .miniaturas { display: flex; gap: 8px; }
    .miniatura { flex: 1; height: 90px; object-fit: cover; border-radius: 4px; }
    .placeholder-foto {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      height: 200px;
      background: #f5f5f5;
      border-radius: 8px;
      color: #9e9e9e;
      gap: 8px;
    }
    .placeholder-foto .material-icons { font-size: 48px; }
  `]
})
export class GaleriaComponent {
  @Input() fotos?: string[];
}
