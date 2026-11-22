import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { ComunidadService, DocumentoResumen } from '../../propietario/services/comunidad.service';
import { HttpClient } from '@angular/common/http';

const TIPO_LABEL: Record<string, string> = {
  ESTATUTOS: 'Estatutos',
  REGLAMENTO: 'Reglamento',
  ACTA_REUNION: 'Acta de reunión',
  OTRO: 'Otro',
};

@Component({
  selector: 'app-documentos-admin',
  standalone: true,
  imports: [
    CommonModule, FormsModule,
    MatButtonModule, MatIconModule, MatProgressSpinnerModule, MatSnackBarModule,
    MatSlideToggleModule, MatFormFieldModule, MatInputModule, MatSelectModule,
    MatTooltipModule, MatDialogModule,
  ],
  template: `
    <div class="page-header">
      <h1 class="page-title">Documentos</h1>
      <button mat-raised-button color="primary" (click)="mostrarFormSubida.set(!mostrarFormSubida())">
        <mat-icon>upload_file</mat-icon> Subir documento
      </button>
    </div>

    <!-- Formulario de subida -->
    @if (mostrarFormSubida()) {
      <div class="upload-form">
        <h3 class="form-title">Nuevo documento</h3>
        <div class="form-row">
          <mat-form-field appearance="outline" class="field-nombre">
            <mat-label>Nombre</mat-label>
            <input matInput [(ngModel)]="formNombre" placeholder="Ej: Estatutos 2024" />
          </mat-form-field>
          <mat-form-field appearance="outline" class="field-tipo">
            <mat-label>Tipo</mat-label>
            <mat-select [(ngModel)]="formTipo">
              <mat-option value="ESTATUTOS">Estatutos</mat-option>
              <mat-option value="REGLAMENTO">Reglamento</mat-option>
              <mat-option value="ACTA_REUNION">Acta de reunión</mat-option>
              <mat-option value="OTRO">Otro</mat-option>
            </mat-select>
          </mat-form-field>
        </div>
        <mat-form-field appearance="outline" class="field-desc">
          <mat-label>Descripción (opcional)</mat-label>
          <input matInput [(ngModel)]="formDescripcion" />
        </mat-form-field>
        <div class="toggle-row">
          <mat-slide-toggle [(ngModel)]="formVisibleInquilinos" color="primary">
            Visible para inquilinos
          </mat-slide-toggle>
          <span class="toggle-hint">Si está activo, el inquilino verá este documento en su portal.</span>
        </div>
        <div class="file-row">
          <input #fileInput type="file" hidden (change)="onFileSelected($event)" />
          <button mat-stroked-button (click)="fileInput.click()">
            <mat-icon>attach_file</mat-icon>
            {{ ficheroSeleccionado ? ficheroSeleccionado.name : 'Seleccionar fichero' }}
          </button>
          @if (ficheroSeleccionado) {
            <span class="file-size">{{ formatBytes(ficheroSeleccionado.size) }}</span>
          }
        </div>
        <div class="form-actions">
          <button mat-button (click)="cancelarSubida()">Cancelar</button>
          <button mat-raised-button color="primary"
                  [disabled]="subiendo() || !formNombre || !ficheroSeleccionado"
                  (click)="subirDocumento()">
            @if (subiendo()) { <mat-spinner diameter="18" /> }
            @else { Subir }
          </button>
        </div>
      </div>
    }

    <!-- Listado -->
    @if (cargando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else if (documentos().length === 0) {
      <div class="empty-state">
        <mat-icon>folder_open</mat-icon>
        <p>No hay documentos. Sube el primero.</p>
      </div>
    } @else {
      <div class="docs-list">
        @for (doc of documentos(); track doc.id) {
          <div class="doc-row">
            <div class="doc-info">
              <span class="doc-nombre">{{ doc.nombre }}</span>
              <span class="doc-tipo">{{ tipoLabel(doc.tipo) }}</span>
              @if (doc.descripcion) {
                <span class="doc-desc">{{ doc.descripcion }}</span>
              }
            </div>
            <div class="doc-actions">
              <mat-slide-toggle
                [checked]="doc.visibleParaInquilinos"
                (change)="toggleVisibilidad(doc, $event.checked)"
                color="primary"
                matTooltip="Visible para inquilinos">
              </mat-slide-toggle>
              <span class="visibilidad-label">{{ doc.visibleParaInquilinos ? 'Visible a inquilinos' : 'Solo internos' }}</span>
              @if (doc.versionVigenteId) {
                <button mat-icon-button (click)="descargar(doc)" matTooltip="Descargar">
                  <mat-icon>download</mat-icon>
                </button>
              }
              <button mat-icon-button color="warn" (click)="confirmarEliminar(doc)" matTooltip="Eliminar">
                <mat-icon>delete</mat-icon>
              </button>
            </div>
          </div>
        }
      </div>
    }
  `,
  styles: [`
    .page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: var(--ph-space-5); }
    .page-title { font-size: 1.5rem; font-weight: 700; margin: 0; }
    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-10); }
    .empty-state { display: flex; flex-direction: column; align-items: center; gap: var(--ph-space-3); padding: var(--ph-space-10); color: var(--ph-gray-500); mat-icon { font-size: 3rem; width: 3rem; height: 3rem; } }

    .upload-form {
      background: var(--ph-gray-50); border: 1px solid var(--ph-gray-200); border-radius: var(--ph-radius-md);
      padding: var(--ph-space-4); margin-bottom: var(--ph-space-5);
    }
    .form-title { font-size: 1rem; font-weight: 600; margin: 0 0 var(--ph-space-3); }
    .form-row { display: flex; gap: var(--ph-space-3); }
    .field-nombre { flex: 2; }
    .field-tipo { flex: 1; }
    .field-desc { width: 100%; }
    .toggle-row { display: flex; align-items: center; gap: var(--ph-space-3); margin-bottom: var(--ph-space-3); }
    .toggle-hint { font-size: 0.8rem; color: var(--ph-gray-500); }
    .file-row { display: flex; align-items: center; gap: var(--ph-space-3); margin-bottom: var(--ph-space-4); }
    .file-size { font-size: 0.8rem; color: var(--ph-gray-500); }
    .form-actions { display: flex; justify-content: flex-end; gap: var(--ph-space-2); }

    .docs-list { display: flex; flex-direction: column; gap: var(--ph-space-2); }
    .doc-row {
      display: flex; align-items: center; gap: var(--ph-space-4);
      padding: var(--ph-space-3) var(--ph-space-4);
      background: white; border: 1px solid var(--ph-gray-200); border-radius: var(--ph-radius-md);
    }
    .doc-info { flex: 1; display: flex; flex-direction: column; gap: 2px; }
    .doc-nombre { font-weight: 600; font-size: 0.9rem; }
    .doc-tipo { font-size: 0.75rem; color: var(--ph-primary); font-weight: 600; }
    .doc-desc { font-size: 0.8rem; color: var(--ph-gray-500); }
    .doc-actions { display: flex; align-items: center; gap: var(--ph-space-2); }
    .visibilidad-label { font-size: 0.75rem; color: var(--ph-gray-500); min-width: 110px; }
  `],
})
export class DocumentosAdminComponent implements OnInit {
  private readonly service = inject(ComunidadService);
  private readonly http = inject(HttpClient);
  private readonly snack = inject(MatSnackBar);

  readonly cargando = signal(true);
  readonly subiendo = signal(false);
  readonly mostrarFormSubida = signal(false);
  readonly documentos = signal<DocumentoResumen[]>([]);

  formNombre = '';
  formTipo = 'OTRO';
  formDescripcion = '';
  formVisibleInquilinos = false;
  ficheroSeleccionado: File | null = null;

  ngOnInit() { this.cargar(); }

  cargar() {
    this.cargando.set(true);
    this.service.getDocumentos().subscribe({
      next: d => { this.documentos.set(d); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }

  onFileSelected(event: Event) {
    const input = event.target as HTMLInputElement;
    this.ficheroSeleccionado = input.files?.[0] ?? null;
  }

  subirDocumento() {
    if (!this.ficheroSeleccionado || !this.formNombre) return;
    this.subiendo.set(true);

    const form = new FormData();
    form.append('nombre', this.formNombre);
    form.append('tipo', this.formTipo);
    form.append('descripcion', this.formDescripcion);
    form.append('visibleParaInquilinos', String(this.formVisibleInquilinos));
    form.append('fichero', this.ficheroSeleccionado);

    this.http.post<{ data: DocumentoResumen }>('/api/v1/documentos', form).subscribe({
      next: () => {
        this.subiendo.set(false);
        this.snack.open('Documento subido correctamente', 'OK', { duration: 2500 });
        this.cancelarSubida();
        this.cargar();
      },
      error: () => {
        this.subiendo.set(false);
        this.snack.open('Error al subir el documento', 'OK', { duration: 4000 });
      },
    });
  }

  cancelarSubida() {
    this.mostrarFormSubida.set(false);
    this.formNombre = '';
    this.formTipo = 'OTRO';
    this.formDescripcion = '';
    this.formVisibleInquilinos = false;
    this.ficheroSeleccionado = null;
  }

  toggleVisibilidad(doc: DocumentoResumen, visible: boolean) {
    this.service.actualizarVisibilidadDocumento(doc.id, visible).subscribe({
      next: updated => {
        this.documentos.update(docs => docs.map(d => d.id === updated.id ? updated : d));
        this.snack.open(visible ? 'Visible para inquilinos' : 'Solo visible internamente', 'OK', { duration: 2000 });
      },
      error: () => this.snack.open('Error al actualizar visibilidad', 'OK', { duration: 4000 }),
    });
  }

  descargar(doc: DocumentoResumen) {
    this.service.descargarDocumento(doc.id, doc.nombre).subscribe();
  }

  confirmarEliminar(doc: DocumentoResumen) {
    if (!confirm(`¿Eliminar "${doc.nombre}"? Esta acción no se puede deshacer.`)) return;
    this.service.eliminarDocumento(doc.id).subscribe({
      next: () => {
        this.documentos.update(docs => docs.filter(d => d.id !== doc.id));
        this.snack.open('Documento eliminado', 'OK', { duration: 2000 });
      },
      error: () => this.snack.open('Error al eliminar', 'OK', { duration: 4000 }),
    });
  }

  tipoLabel(tipo: string) { return TIPO_LABEL[tipo] ?? tipo; }
  formatBytes(bytes: number): string {
    if (bytes < 1024) return `${bytes} B`;
    if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
    return `${(bytes / (1024 * 1024)).toFixed(1)} MB`;
  }
}
