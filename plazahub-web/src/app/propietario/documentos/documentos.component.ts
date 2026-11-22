import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ComunidadService, DocumentoResumen } from '../services/comunidad.service';

const TIPO_ICON: Record<string, string> = {
  ESTATUTOS: 'gavel',
  REGLAMENTO: 'rule',
  ACTA_REUNION: 'assignment',
  OTRO: 'insert_drive_file',
};

const TIPO_LABEL: Record<string, string> = {
  ESTATUTOS: 'Estatutos',
  REGLAMENTO: 'Reglamento',
  ACTA_REUNION: 'Acta',
  OTRO: 'Otro',
};

@Component({
  selector: 'app-documentos',
  standalone: true,
  imports: [CommonModule, MatListModule, MatIconModule, MatButtonModule, MatProgressSpinnerModule],
  template: `
    <div class="section">
      <h1 class="page-title">Documentos</h1>

      @if (cargando()) {
        <div class="loading"><mat-spinner diameter="40" /></div>
      } @else if (documentos().length === 0) {
        <div class="empty-state">
          <mat-icon>folder_open</mat-icon>
          <p>No hay documentos disponibles.</p>
        </div>
      } @else {
        <mat-list class="docs-list">
          @for (doc of documentos(); track doc.id) {
            <mat-list-item class="doc-item">
              <mat-icon matListItemIcon class="doc-icon">{{ icon(doc.tipo) }}</mat-icon>
              <span matListItemTitle>{{ doc.nombre }}</span>
              <span matListItemLine>{{ tipoLabel(doc.tipo) }}{{ doc.descripcion ? ' · ' + doc.descripcion : '' }}</span>
              @if (doc.versionVigenteId) {
                <button mat-icon-button matListItemMeta title="Descargar" (click)="descargar(doc)">
                  <mat-icon>download</mat-icon>
                </button>
              }
            </mat-list-item>
          }
        </mat-list>
      }
    </div>
  `,
  styles: [`
    .page-title { margin: 0 0 var(--ph-space-6); font-size: 1.5rem; font-weight: 700; }
    .loading { display: flex; justify-content: center; padding: var(--ph-space-10); }
    .empty-state { display: flex; flex-direction: column; align-items: center; gap: var(--ph-space-3); padding: var(--ph-space-10); color: var(--ph-gray-500); mat-icon { font-size: 3rem; width: 3rem; height: 3rem; } }
    .docs-list { border: 1px solid var(--ph-gray-200); border-radius: var(--ph-radius-md); }
    .doc-item { border-bottom: 1px solid var(--ph-gray-100); &:last-child { border-bottom: none; } }
    .doc-icon { color: var(--ph-primary) !important; }
  `],
})
export class DocumentosComponent implements OnInit {
  private readonly service = inject(ComunidadService);
  readonly cargando = signal(true);
  readonly documentos = signal<DocumentoResumen[]>([]);

  ngOnInit() {
    this.service.getDocumentos().subscribe({
      next: d => { this.documentos.set(d); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }

  icon(tipo: string) { return TIPO_ICON[tipo] ?? 'insert_drive_file'; }
  tipoLabel(tipo: string) { return TIPO_LABEL[tipo] ?? tipo; }

  descargar(doc: DocumentoResumen) {
    this.service.descargarDocumento(doc.id, doc.nombre).subscribe();
  }
}
