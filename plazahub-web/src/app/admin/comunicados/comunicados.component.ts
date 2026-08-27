import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { AdminService, ComunicadoAdmin } from '../services/admin.service';

@Component({
  selector: 'app-comunicados-admin',
  standalone: true,
  imports: [
    CommonModule, FormsModule, MatCardModule, MatButtonModule, MatIconModule,
    MatFormFieldModule, MatInputModule, MatSelectModule, MatSnackBarModule, MatProgressSpinnerModule,
  ],
  template: `
    <div class="page-header">
      <h1 class="page-title">Comunicados</h1>
      <button mat-raised-button color="primary" (click)="mostrarForm.set(!mostrarForm())">
        <mat-icon>add</mat-icon> Nuevo comunicado
      </button>
    </div>

    @if (mostrarForm()) {
      <mat-card class="form-card">
        <mat-card-header><mat-card-title>Nuevo comunicado</mat-card-title></mat-card-header>
        <mat-card-content>
          <div class="form-fields">
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Título</mat-label>
              <input matInput [(ngModel)]="form.titulo" />
            </mat-form-field>
            <div class="form-row-2">
              <mat-form-field appearance="outline">
                <mat-label>Tipo</mat-label>
                <mat-select [(ngModel)]="form.tipo">
                  <mat-option value="GENERAL">General</mat-option>
                  <mat-option value="URGENTE">Urgente</mat-option>
                  <mat-option value="REUNION">Reunión</mat-option>
                  <mat-option value="MANTENIMIENTO">Mantenimiento</mat-option>
                </mat-select>
              </mat-form-field>
              <mat-form-field appearance="outline">
                <mat-label>Destinatarios</mat-label>
                <mat-select [(ngModel)]="form.destinatarios">
                  <mat-option value="TODOS">Todos</mat-option>
                  <mat-option value="PROPIETARIOS">Propietarios</mat-option>
                  <mat-option value="INQUILINOS">Inquilinos</mat-option>
                </mat-select>
              </mat-form-field>
            </div>
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Contenido</mat-label>
              <textarea matInput [(ngModel)]="form.cuerpo" rows="6"></textarea>
            </mat-form-field>
          </div>
        </mat-card-content>
        <mat-card-actions>
          <button mat-button (click)="mostrarForm.set(false)">Cancelar</button>
          <button mat-raised-button color="primary"
                  [disabled]="enviando() || !form.titulo || !form.cuerpo"
                  (click)="publicar()">
            <mat-icon>send</mat-icon> Publicar
          </button>
        </mat-card-actions>
      </mat-card>
    }

    @if (cargando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else if (comunicados().length === 0) {
      <p class="empty-state">No hay comunicados publicados.</p>
    } @else {
      <div class="comunicados-list">
        @for (c of comunicados(); track c.id) {
          <mat-card class="comunicado-card" [class.urgente]="c.tipo === 'URGENTE'">
            <mat-card-content>
              <div class="comunicado-header">
                <span class="comunicado-titulo">{{ c.titulo }}</span>
                <div class="comunicado-meta">
                  <span class="tipo-badge tipo-{{ c.tipo.toLowerCase() }}">{{ c.tipo }}</span>
                  <span class="comunicado-dest">→ {{ c.destinatarios }}</span>
                  <span class="comunicado-fecha">{{ c.publicadoEn | date:'dd/MM/yyyy' }}</span>
                </div>
              </div>
            </mat-card-content>
          </mat-card>
        }
      </div>
    }
  `,
  styles: [`
    .page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: var(--ph-space-6); }
    .page-title { font-size: 1.5rem; font-weight: 700; margin: 0; }
    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-8); }
    .empty-state { color: var(--ph-gray-500); }

    .form-card { margin-bottom: var(--ph-space-6); }
    .form-fields { display: flex; flex-direction: column; gap: var(--ph-space-2); padding: var(--ph-space-2) 0; }
    .full-width { width: 100%; }
    .form-row-2 { display: grid; grid-template-columns: 1fr 1fr; gap: var(--ph-space-2); }

    .comunicados-list { display: flex; flex-direction: column; gap: var(--ph-space-3); }
    .comunicado-card mat-card-content { padding: var(--ph-space-4); }
    .comunicado-card.urgente { border-left: 4px solid #dc2626; }
    .comunicado-header { display: flex; justify-content: space-between; align-items: flex-start; flex-wrap: wrap; gap: var(--ph-space-2); }
    .comunicado-titulo { font-weight: 700; font-size: 1rem; }
    .comunicado-meta { display: flex; flex-direction: column; align-items: flex-end; gap: 2px; }
    .comunicado-dest, .comunicado-fecha { font-size: 0.75rem; color: var(--ph-gray-400); }

    .tipo-badge { font-size: 0.7rem; font-weight: 700; padding: 2px 8px; border-radius: 999px; }
    .tipo-general { color: #1d4ed8; background: #dbeafe; }
    .tipo-urgente { color: #dc2626; background: #fee2e2; }
    .tipo-reunion { color: #6b21a8; background: #f3e8ff; }
    .tipo-mantenimiento { color: #b45309; background: #fef3c7; }
  `],
})
export class ComunicadosAdminComponent implements OnInit {
  private readonly adminService = inject(AdminService);
  private readonly snackBar = inject(MatSnackBar);

  readonly cargando = signal(true);
  readonly comunicados = signal<ComunicadoAdmin[]>([]);
  readonly mostrarForm = signal(false);
  readonly enviando = signal(false);

  form = { titulo: '', cuerpo: '', tipo: 'GENERAL', destinatarios: 'TODOS' };

  ngOnInit(): void { this.cargar(); }

  cargar(): void {
    this.cargando.set(true);
    this.adminService.getComunicados().subscribe({
      next: data => { this.comunicados.set(data); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }

  publicar(): void {
    if (!this.form.titulo || !this.form.cuerpo) return;
    this.enviando.set(true);
    this.adminService.crearComunicado(this.form).subscribe({
      next: () => {
        this.enviando.set(false);
        this.mostrarForm.set(false);
        this.form = { titulo: '', cuerpo: '', tipo: 'GENERAL', destinatarios: 'TODOS' };
        this.snackBar.open('Comunicado publicado', 'OK', { duration: 2000 });
        this.cargar();
      },
      error: () => {
        this.enviando.set(false);
        this.snackBar.open('Error al publicar el comunicado', 'OK', { duration: 4000 });
      },
    });
  }
}
