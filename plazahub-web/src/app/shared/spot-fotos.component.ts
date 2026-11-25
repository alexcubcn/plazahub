import { Component, OnInit, inject, input, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { AppSpinnerComponent } from './app-spinner.component';
import { FotoPlaza, SpotService } from '../core/services/spot.service';

@Component({
  selector: 'app-spot-fotos',
  standalone: true,
  imports: [CommonModule, MatIconModule, MatButtonModule, MatSnackBarModule, AppSpinnerComponent],
  template: `
    <section class="fotos-section">
      <h3 class="fotos-titulo">Fotos de la plaza</h3>

      @if (cargando()) {
        <div class="fotos-loading">
          <app-spinner [diameter]="40" />
        </div>
      } @else {

        <!-- Estado vacío -->
        @if (fotos().length === 0) {
          <label class="drop-zone" [for]="inputId">
            <mat-icon class="drop-icon">add_photo_alternate</mat-icon>
            <span class="drop-texto">Añade fotos de la plaza</span>
            <span class="drop-sub">JPEG, PNG o WebP · máx. 10 MB · hasta 10 fotos</span>
          </label>
        }

        <!-- Lista de fotos -->
        @if (fotos().length > 0) {
          <div class="fotos-grid">
            @for (foto of fotos(); track foto.id; let i = $index) {
              <div class="foto-item">
                <img [src]="foto.url" alt="Foto {{ i + 1 }}" class="foto-thumb"
                     (error)="onImgError($event)" />
                <div class="foto-acciones">
                  <button mat-icon-button (click)="moverArriba(i)" [disabled]="i === 0 || subiendo()"
                          title="Subir posición">
                    <mat-icon>arrow_upward</mat-icon>
                  </button>
                  <button mat-icon-button (click)="moverAbajo(i)" [disabled]="i === fotos().length - 1 || subiendo()"
                          title="Bajar posición">
                    <mat-icon>arrow_downward</mat-icon>
                  </button>
                  <button mat-icon-button color="warn" (click)="eliminar(foto)" [disabled]="subiendo()"
                          title="Eliminar foto">
                    <mat-icon>delete</mat-icon>
                  </button>
                </div>
                @if (i === 0) {
                  <span class="foto-principal-badge">Principal</span>
                }
              </div>
            }

            <!-- Añadir más (si hay < 10) -->
            @if (fotos().length < 10) {
              <label class="foto-add-btn" [for]="inputId" [class.disabled]="subiendo()">
                @if (subiendo()) {
                  <app-spinner [diameter]="28" />
                } @else {
                  <mat-icon>add_photo_alternate</mat-icon>
                  <span>Añadir foto</span>
                }
              </label>
            }
          </div>
        }

        <!-- Input de fichero oculto -->
        <input [id]="inputId" type="file" accept="image/jpeg,image/png,image/webp"
               class="file-input" (change)="onFileSelected($event)" [disabled]="subiendo()" />

        <!-- Error -->
        @if (error()) {
          <p class="fotos-error">{{ error() }}</p>
        }
      }
    </section>
  `,
  styles: [`
    .fotos-section { display: flex; flex-direction: column; gap: var(--ph-space-4); }

    .fotos-titulo {
      font-size: 0.9rem;
      font-weight: 700;
      color: var(--ph-text-primary);
      margin: 0;
    }

    .fotos-loading {
      display: flex;
      justify-content: center;
      padding: var(--ph-space-6);
    }

    /* Drop zone vacío */
    .drop-zone {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      gap: var(--ph-space-2);
      border: 2px dashed var(--ph-gray-300);
      border-radius: var(--ph-radius-lg);
      padding: var(--ph-space-8) var(--ph-space-4);
      cursor: pointer;
      transition: border-color var(--ph-transition), background var(--ph-transition);
      text-align: center;
      &:hover {
        border-color: var(--ph-primary);
        background: color-mix(in srgb, var(--ph-primary) 4%, transparent);
      }
    }
    .drop-icon { font-size: 2.5rem; width: 2.5rem; height: 2.5rem; color: var(--ph-gray-400); }
    .drop-texto { font-size: 0.9rem; font-weight: 600; color: var(--ph-text-secondary); }
    .drop-sub { font-size: 0.75rem; color: var(--ph-gray-400); }

    /* Grid de fotos */
    .fotos-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(130px, 1fr));
      gap: var(--ph-space-3);
    }

    .foto-item {
      position: relative;
      border-radius: var(--ph-radius-md);
      overflow: hidden;
      border: 1px solid var(--ph-gray-200);
      aspect-ratio: 4/3;
    }

    .foto-thumb {
      width: 100%;
      height: 100%;
      object-fit: cover;
      display: block;
    }

    .foto-acciones {
      position: absolute;
      inset: 0;
      display: flex;
      align-items: center;
      justify-content: center;
      gap: 2px;
      background: rgba(0,0,0,0.5);
      opacity: 0;
      transition: opacity 150ms ease;
      .foto-item:hover & { opacity: 1; }
    }
    .foto-acciones button { color: white !important; }

    .foto-principal-badge {
      position: absolute;
      top: 6px;
      left: 6px;
      background: var(--ph-primary);
      color: white;
      font-size: 0.65rem;
      font-weight: 700;
      letter-spacing: 0.04em;
      text-transform: uppercase;
      padding: 2px 7px;
      border-radius: 100px;
    }

    /* Botón añadir más */
    .foto-add-btn {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      gap: 4px;
      border: 2px dashed var(--ph-gray-300);
      border-radius: var(--ph-radius-md);
      aspect-ratio: 4/3;
      cursor: pointer;
      color: var(--ph-gray-500);
      font-size: 0.75rem;
      font-weight: 600;
      transition: border-color var(--ph-transition), color var(--ph-transition), background var(--ph-transition);
      &:not(.disabled):hover {
        border-color: var(--ph-primary);
        color: var(--ph-primary);
        background: color-mix(in srgb, var(--ph-primary) 4%, transparent);
      }
      &.disabled { cursor: not-allowed; opacity: 0.5; }
    }

    .file-input { display: none; }

    .fotos-error {
      font-size: 0.82rem;
      color: var(--ph-error, #d32f2f);
      margin: 0;
    }
  `]
})
export class SpotFotosComponent implements OnInit {
  readonly spotId = input.required<string>();

  private readonly spotService = inject(SpotService);
  private readonly snackBar = inject(MatSnackBar);

  readonly fotos = signal<FotoPlaza[]>([]);
  readonly cargando = signal(true);
  readonly subiendo = signal(false);
  readonly error = signal<string | null>(null);

  readonly inputId = `spot-fotos-input-${Math.random().toString(36).slice(2, 8)}`;

  ngOnInit(): void {
    this.spotService.getFotos(this.spotId()).subscribe({
      next: fotos => { this.fotos.set(fotos); this.cargando.set(false); },
      error: () => { this.cargando.set(false); }
    });
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;
    input.value = '';

    if (this.fotos().length >= 10) {
      this.error.set('Se ha alcanzado el límite máximo de 10 fotos por plaza.');
      return;
    }

    this.error.set(null);
    this.subiendo.set(true);

    this.spotService.uploadFoto(this.spotId(), file).subscribe({
      next: foto => {
        this.fotos.update(fs => [...fs, foto]);
        this.subiendo.set(false);
        this.snackBar.open('Foto añadida correctamente', '', { duration: 2500 });
      },
      error: (err) => {
        const msg = err?.error?.error ?? 'Error al subir la foto. Comprueba el formato y tamaño.';
        this.error.set(msg);
        this.subiendo.set(false);
      }
    });
  }

  eliminar(foto: FotoPlaza): void {
    this.spotService.deleteFoto(this.spotId(), foto.id).subscribe({
      next: () => {
        this.fotos.update(fs => fs.filter(f => f.id !== foto.id));
        this.snackBar.open('Foto eliminada', '', { duration: 2000 });
      },
      error: () => this.snackBar.open('Error al eliminar la foto', '', { duration: 2500 })
    });
  }

  moverArriba(index: number): void {
    if (index === 0) return;
    const updated = [...this.fotos()];
    [updated[index - 1], updated[index]] = [updated[index], updated[index - 1]];
    this.aplicarOrden(updated);
  }

  moverAbajo(index: number): void {
    if (index === this.fotos().length - 1) return;
    const updated = [...this.fotos()];
    [updated[index], updated[index + 1]] = [updated[index + 1], updated[index]];
    this.aplicarOrden(updated);
  }

  private aplicarOrden(ordenadas: FotoPlaza[]): void {
    const withOrden = ordenadas.map((f, i) => ({ ...f, orden: i + 1 }));
    this.fotos.set(withOrden);
    const payload = withOrden.map(f => ({ id: f.id, orden: f.orden }));
    this.spotService.reordenarFotos(this.spotId(), payload).subscribe();
  }

  onImgError(event: Event): void {
    (event.target as HTMLImageElement).style.display = 'none';
  }
}
