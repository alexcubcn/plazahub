import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { IncidenciasPortalService } from '../services/incidencias-portal.service';

const CATEGORIAS = ['AVERIA', 'SEGURIDAD', 'LIMPIEZA', 'ACCESO', 'OTRA'];
const URGENCIAS = ['BAJA', 'MEDIA', 'ALTA', 'URGENTE'];

@Component({
  selector: 'app-nueva-incidencia',
  standalone: true,
  imports: [
    CommonModule, RouterLink, ReactiveFormsModule,
    MatButtonModule, MatIconModule, MatFormFieldModule,
    MatInputModule, MatSelectModule, MatProgressSpinnerModule,
  ],
  template: `
    <div class="section">
      <a routerLink="../" mat-button>
        <mat-icon>arrow_back</mat-icon> Volver
      </a>

      <h1 class="page-title">Nueva incidencia</h1>

      <form [formGroup]="form" (ngSubmit)="enviar()" class="form-card">
        <mat-form-field appearance="outline" class="full">
          <mat-label>Título</mat-label>
          <input matInput formControlName="titulo" placeholder="Describe brevemente el problema">
          @if (form.get('titulo')?.errors?.['required'] && form.get('titulo')?.touched) {
            <mat-error>El título es obligatorio</mat-error>
          }
        </mat-form-field>

        <div class="row-2">
          <mat-form-field appearance="outline">
            <mat-label>Categoría</mat-label>
            <mat-select formControlName="categoria">
              @for (cat of categorias; track cat) {
                <mat-option [value]="cat">{{ cat }}</mat-option>
              }
            </mat-select>
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>Urgencia</mat-label>
            <mat-select formControlName="urgencia">
              @for (u of urgencias; track u) {
                <mat-option [value]="u">{{ u }}</mat-option>
              }
            </mat-select>
          </mat-form-field>
        </div>

        <mat-form-field appearance="outline" class="full">
          <mat-label>Descripción</mat-label>
          <textarea matInput formControlName="descripcion" rows="5"
            placeholder="Explica el problema con el mayor detalle posible"></textarea>
          @if (form.get('descripcion')?.errors?.['required'] && form.get('descripcion')?.touched) {
            <mat-error>La descripción es obligatoria</mat-error>
          }
        </mat-form-field>

        <div class="actions">
          <a mat-button routerLink="../">Cancelar</a>
          <button mat-flat-button color="primary" type="submit" [disabled]="enviando()">
            @if (enviando()) { <mat-spinner diameter="18" /> } @else { Enviar incidencia }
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
    .row-2 { display: grid; grid-template-columns: 1fr 1fr; gap: var(--ph-space-4); }
    .actions { display: flex; justify-content: flex-end; gap: var(--ph-space-2); }
    mat-spinner { display: inline-block; }
  `],
})
export class NuevaIncidenciaComponent {
  private readonly service = inject(IncidenciasPortalService);
  private readonly router = inject(Router);
  private readonly snack = inject(MatSnackBar);
  private readonly fb = inject(FormBuilder);

  readonly enviando = signal(false);
  readonly categorias = CATEGORIAS;
  readonly urgencias = URGENCIAS;

  readonly form = this.fb.group({
    titulo:      ['', Validators.required],
    descripcion: ['', Validators.required],
    categoria:   ['AVERIA', Validators.required],
    urgencia:    ['MEDIA', Validators.required],
  });

  enviar() {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.enviando.set(true);
    this.service.crearIncidencia(this.form.getRawValue() as any).subscribe({
      next: () => {
        this.snack.open('Incidencia registrada. El equipo gestor ha sido notificado.', 'OK', { duration: 4000 });
        this.router.navigate(['../'], { relativeTo: undefined });
        this.router.navigate(['/propietario/incidencias']);
      },
      error: () => {
        this.enviando.set(false);
        this.snack.open('Error al crear la incidencia. Inténtalo de nuevo.', 'OK', { duration: 3000 });
      },
    });
  }
}
