import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { IncidenciasPortalService, CrearIncidenciaRequest } from '../../propietario/services/incidencias-portal.service';

@Component({
  selector: 'app-nueva-incidencia-gestor',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatSnackBarModule,
    RouterLink,
  ],
  template: `
    <h1 class="page-title">Nueva incidencia</h1>

    <mat-card class="form-card">
      <mat-card-content>
        <div class="form-fields">
          <mat-form-field appearance="outline">
            <mat-label>Título</mat-label>
            <input matInput [(ngModel)]="titulo" maxlength="150" required />
          </mat-form-field>

          <div class="row-fields">
            <mat-form-field appearance="outline">
              <mat-label>Categoría</mat-label>
              <mat-select [(ngModel)]="categoria">
                <mat-option value="SEGURIDAD">Seguridad</mat-option>
                <mat-option value="AVERIA">Avería</mat-option>
                <mat-option value="LIMPIEZA">Limpieza</mat-option>
                <mat-option value="ACCESO">Acceso</mat-option>
                <mat-option value="OTRA">Otra</mat-option>
              </mat-select>
            </mat-form-field>

            <mat-form-field appearance="outline">
              <mat-label>Urgencia</mat-label>
              <mat-select [(ngModel)]="urgencia">
                <mat-option value="URGENTE">Urgente</mat-option>
                <mat-option value="ALTA">Alta</mat-option>
                <mat-option value="MEDIA">Media</mat-option>
                <mat-option value="BAJA">Baja</mat-option>
              </mat-select>
            </mat-form-field>
          </div>

          @if (categoria === 'SEGURIDAD') {
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Zona (opcional)</mat-label>
              <input matInput [(ngModel)]="zona" placeholder="Ej: Planta -2, acceso norte" maxlength="200" />
            </mat-form-field>
          }

          <mat-form-field appearance="outline" class="full-width">
            <mat-label>Descripción</mat-label>
            <textarea matInput [(ngModel)]="descripcion" rows="5" maxlength="2000" required></textarea>
          </mat-form-field>
        </div>
      </mat-card-content>
      <mat-card-actions>
        <button mat-button routerLink="/gestor/incidencias">Cancelar</button>
        <button mat-raised-button color="primary"
                [disabled]="enviando() || !titulo || !descripcion || !categoria || !urgencia"
                (click)="enviar()">
          Crear incidencia
        </button>
      </mat-card-actions>
    </mat-card>
  `,
  styles: [`
    .page-title { font-size: 1.5rem; font-weight: 700; margin-bottom: var(--ph-space-6); }

    .form-card { max-width: 600px; }
    .form-fields { display: flex; flex-direction: column; gap: var(--ph-space-4); padding: var(--ph-space-4) 0; }
    .full-width { width: 100%; }

    .row-fields {
      display: grid; grid-template-columns: 1fr 1fr; gap: var(--ph-space-4);
    }
  `],
})
export class NuevaIncidenciaGestorComponent {
  private readonly incidenciasService = inject(IncidenciasPortalService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly router = inject(Router);

  titulo = '';
  descripcion = '';
  categoria = 'AVERIA';
  urgencia = 'MEDIA';
  zona = '';
  readonly enviando = signal(false);

  enviar(): void {
    if (!this.titulo || !this.descripcion) return;
    this.enviando.set(true);
    const req: CrearIncidenciaRequest = {
      titulo: this.titulo,
      descripcion: this.descripcion,
      categoria: this.categoria,
      urgencia: this.urgencia,
    };
    if (this.categoria === 'SEGURIDAD' && this.zona.trim()) req.zona = this.zona.trim();
    this.incidenciasService.crearIncidencia(req).subscribe({
      next: () => {
        this.snackBar.open('Incidencia creada', 'OK', { duration: 3000 });
        this.router.navigate(['/gestor/incidencias']);
      },
      error: () => {
        this.enviando.set(false);
        this.snackBar.open('Error al crear la incidencia', 'OK', { duration: 4000 });
      },
    });
  }
}
