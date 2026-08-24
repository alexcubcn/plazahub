import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { IncidenciasPortalService } from '../../propietario/services/incidencias-portal.service';

@Component({
  selector: 'app-nueva-sugerencia-inquilino',
  standalone: true,
  imports: [
    CommonModule, RouterLink, ReactiveFormsModule,
    MatButtonModule, MatIconModule, MatFormFieldModule,
    MatInputModule, MatSelectModule, MatCheckboxModule, MatProgressSpinnerModule,
  ],
  template: `
    <div class="section">
      <a routerLink="../" mat-button>
        <mat-icon>arrow_back</mat-icon> Volver
      </a>

      <h1 class="page-title">Nueva sugerencia o queja</h1>

      <form [formGroup]="form" (ngSubmit)="enviar()" class="form-card">
        <mat-form-field appearance="outline" class="full">
          <mat-label>Tipo</mat-label>
          <mat-select formControlName="tipo">
            <mat-option value="SUGERENCIA">Sugerencia</mat-option>
            <mat-option value="QUEJA">Queja</mat-option>
          </mat-select>
        </mat-form-field>

        <mat-form-field appearance="outline" class="full">
          <mat-label>{{ form.get('tipo')?.value === 'QUEJA' ? 'Describe tu queja' : 'Describe tu sugerencia' }}</mat-label>
          <textarea matInput formControlName="contenido" rows="6"
            [placeholder]="form.get('tipo')?.value === 'QUEJA' ? 'Explica el problema que quieres reportar...' : 'Comparte tu idea o propuesta de mejora...'"></textarea>
          @if (form.get('contenido')?.errors?.['required'] && form.get('contenido')?.touched) {
            <mat-error>El contenido es obligatorio</mat-error>
          }
          @if (form.get('contenido')?.errors?.['minlength'] && form.get('contenido')?.touched) {
            <mat-error>Mínimo 20 caracteres</mat-error>
          }
        </mat-form-field>

        <div class="anonima-section">
          <mat-checkbox formControlName="anonima">Enviar de forma anónima</mat-checkbox>
          <div class="anonima-hint">
            <mat-icon class="hint-icon">info_outline</mat-icon>
            Si marcas esta opción, el equipo gestor no verá tu identidad.
          </div>
        </div>

        <div class="actions">
          <a mat-button routerLink="../">Cancelar</a>
          <button mat-flat-button color="primary" type="submit" [disabled]="enviando()">
            @if (enviando()) { <mat-spinner diameter="18" /> } @else { Enviar }
          </button>
        </div>
      </form>
    </div>
  `,
  styles: [`
    .section { display: flex; flex-direction: column; gap: var(--ph-space-4); }
    .page-title { margin: 0; font-size: 1.5rem; font-weight: 700; }
    .form-card { display: flex; flex-direction: column; gap: var(--ph-space-4); background: white; padding: var(--ph-space-6); border-radius: var(--ph-radius-md); border: 1px solid var(--ph-gray-200); }
    .full { width: 100%; }
    .anonima-section { display: flex; flex-direction: column; gap: var(--ph-space-2); }
    .anonima-hint { display: flex; align-items: center; gap: 4px; font-size: 0.82rem; color: var(--ph-gray-500); margin-left: 32px; }
    .hint-icon { font-size: 1rem; width: 1rem; height: 1rem; }
    .actions { display: flex; justify-content: flex-end; gap: var(--ph-space-2); }
    mat-spinner { display: inline-block; }
  `],
})
export class NuevaSugerenciaInquilinoComponent {
  private readonly service = inject(IncidenciasPortalService);
  private readonly router = inject(Router);
  private readonly snack = inject(MatSnackBar);
  private readonly fb = inject(FormBuilder);

  readonly enviando = signal(false);

  readonly form = this.fb.group({
    tipo:      ['SUGERENCIA', Validators.required],
    contenido: ['', [Validators.required, Validators.minLength(20)]],
    anonima:   [false],
  });

  enviar() {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.enviando.set(true);
    this.service.crearSugerencia(this.form.getRawValue() as any).subscribe({
      next: () => {
        this.snack.open('Enviado correctamente. Gracias por tu aportación.', 'OK', { duration: 4000 });
        this.router.navigate(['/inquilino/sugerencias']);
      },
      error: () => {
        this.enviando.set(false);
        this.snack.open('Error al enviar. Inténtalo de nuevo.', 'OK', { duration: 3000 });
      },
    });
  }
}
