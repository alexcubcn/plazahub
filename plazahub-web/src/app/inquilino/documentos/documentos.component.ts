import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatChipsModule } from '@angular/material/chips';
import { ComunidadService, DocumentoResumen } from '../../propietario/services/comunidad.service';

const TIPO_LABEL: Record<string, string> = {
  ESTATUTOS: 'Estatutos',
  REGLAMENTO: 'Reglamento',
  ACTA_REUNION: 'Acta',
  OTRO: 'Otro',
};

const TIPO_ICON: Record<string, string> = {
  ESTATUTOS: 'gavel',
  REGLAMENTO: 'rule',
  ACTA_REUNION: 'assignment',
  OTRO: 'insert_drive_file',
};

@Component({
  selector: 'app-documentos-inquilino',
  standalone: true,
  imports: [CommonModule, MatListModule, MatIconModule, MatButtonModule, MatProgressSpinnerModule, MatChipsModule],
  template: `
    <div class="section">
      <h1 class="page-title">Documentos del parking</h1>
      <p class="page-sub">Normativa y documentos que el administrador ha puesto a tu disposición.</p>

      @if (cargando()) {
        <div class="loading"><mat-spinner diameter="40" /></div>
      } @else if (documentos().length === 0) {
        <div class="empty-state">
          <mat-icon>folder_open</mat-icon>
          <p>No hay documentos disponibles por el momento.</p>
        </div>
      } @else {
        <div class="docs-list">
          @for (doc of documentos(); track doc.id) {
            <div class="doc-row">
              <mat-icon class="doc-icon">{{ tipoIcon(doc.tipo) }}</mat-icon>
              <div class="doc-info">
                <span class="doc-nombre">{{ doc.nombre }}</span>
                @if (doc.descripcion) {
                  <span class="doc-desc">{{ doc.descripcion }}</span>
                }
                <span class="tipo-chip">{{ tipoLabel(doc.tipo) }}</span>
              </div>
              @if (doc.versionVigenteId) {
                <button mat-icon-button color="primary" (click)="descargar(doc)" matTitle="Descargar">
                  <mat-icon>download</mat-icon>
                </button>
              } @else {
                <span class="sin-fichero">Sin fichero</span>
              }
            </div>
          }
        </div>
      }
    </div>
  `,
  styles: [`
    .page-title { margin: 0 0 4px; font-size: 1.5rem; font-weight: 700; }
    .page-sub { color: var(--ph-gray-500); font-size: 0.875rem; margin: 0 0 var(--ph-space-5); }
    .loading { display: flex; justify-content: center; padding: var(--ph-space-10); }
    .empty-state { display: flex; flex-direction: column; align-items: center; gap: var(--ph-space-3); padding: var(--ph-space-10); color: var(--ph-gray-500); mat-icon { font-size: 3rem; width: 3rem; height: 3rem; } }

    .docs-list { display: flex; flex-direction: column; gap: var(--ph-space-2); }
    .doc-row {
      display: flex; align-items: center; gap: var(--ph-space-3);
      padding: var(--ph-space-3) var(--ph-space-4);
      background: white; border: 1px solid var(--ph-gray-200); border-radius: var(--ph-radius-md);
    }
    .doc-icon { color: var(--ph-primary); flex-shrink: 0; }
    .doc-info { flex: 1; display: flex; flex-direction: column; gap: 2px; }
    .doc-nombre { font-weight: 600; font-size: 0.9rem; }
    .doc-desc { font-size: 0.8rem; color: var(--ph-gray-500); }
    .tipo-chip { font-size: 0.72rem; font-weight: 600; color: var(--ph-primary); background: var(--ph-primary-light, #e0e7ff); padding: 2px 8px; border-radius: 999px; align-self: flex-start; }
    .sin-fichero { font-size: 0.75rem; color: var(--ph-gray-400); }
  `],
})
export class DocumentosInquilinoComponent implements OnInit {
  private readonly service = inject(ComunidadService);
  readonly cargando = signal(true);
  readonly documentos = signal<DocumentoResumen[]>([]);

  ngOnInit() {
    this.service.getDocumentosPublicos().subscribe({
      next: d => { this.documentos.set(d); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }

  tipoLabel(tipo: string) { return TIPO_LABEL[tipo] ?? tipo; }
  tipoIcon(tipo: string) { return TIPO_ICON[tipo] ?? 'insert_drive_file'; }

  descargar(doc: DocumentoResumen) {
    this.service.descargarDocumento(doc.id, doc.nombre).subscribe();
  }
}
