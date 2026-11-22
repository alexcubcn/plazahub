import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-galeria',
  standalone: true,
  template: `
    @if (fotosValidas().length > 0) {
      <div class="galeria">
        <img [src]="fotosValidas()[0]" alt="Foto de plaza" class="foto-principal"
             (error)="onError(fotosValidas()[0])" />
        @if (fotosValidas().length > 1) {
          <div class="miniaturas">
            @for (foto of fotosValidas().slice(1, 4); track foto) {
              <img [src]="foto" alt="Foto adicional" class="miniatura"
                   (error)="onError(foto)" />
            }
          </div>
        }
      </div>
    } @else {
      <img src="/images/plaza-default.jpg" alt="Plaza de parking" class="foto-principal foto-default" />
    }
  `,
  styles: [`
    .galeria { display: flex; flex-direction: column; gap: 8px; }
    .foto-principal { width: 100%; height: 280px; object-fit: cover; border-radius: 8px; }
    .foto-default { object-fit: cover; }
    .miniaturas { display: flex; gap: 8px; }
    .miniatura { flex: 1; height: 90px; object-fit: cover; border-radius: 4px; }
  `]
})
export class GaleriaComponent {
  @Input() fotos?: string[];

  private erroredUrls = new Set<string>();

  fotosValidas(): string[] {
    return (this.fotos ?? []).filter(f => !this.erroredUrls.has(f));
  }

  onError(url: string): void {
    this.erroredUrls.add(url);
  }
}
