import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ComunidadService, ContactoDirectorio } from '../services/comunidad.service';

@Component({
  selector: 'app-directorio',
  standalone: true,
  imports: [CommonModule, FormsModule, MatCardModule, MatIconModule, MatButtonModule, MatInputModule, MatFormFieldModule, MatProgressSpinnerModule],
  template: `
    <div class="section">
      <div class="header-row">
        <h1 class="page-title">Directorio</h1>
        <mat-form-field appearance="outline" class="search-field">
          <mat-label>Buscar</mat-label>
          <input matInput [(ngModel)]="busqueda" placeholder="Nombre, plaza...">
          <mat-icon matSuffix>search</mat-icon>
        </mat-form-field>
      </div>

      @if (cargando()) {
        <div class="loading"><mat-spinner diameter="40" /></div>
      } @else if (filtrados().length === 0) {
        <div class="empty-state">
          <mat-icon>people</mat-icon>
          <p>{{ busqueda ? 'Sin resultados para "' + busqueda + '"' : 'No hay contactos en el directorio.' }}</p>
        </div>
      } @else {
        <div class="contactos-grid">
          @for (c of filtrados(); track c.id) {
            <mat-card class="contacto-card">
              <mat-card-content>
                <div class="contacto-avatar">
                  {{ iniciales(c.nombreCompleto) }}
                </div>
                <div class="contacto-info">
                  <div class="contacto-nombre">{{ c.nombreCompleto }}</div>
                  <div class="contacto-plaza">Plaza {{ c.plazaNumero }}</div>
                  @if (c.telefono) {
                    <a class="contacto-link" href="tel:{{ c.telefono }}">
                      <mat-icon class="link-icon">phone</mat-icon> {{ c.telefono }}
                    </a>
                  }
                  @if (c.email) {
                    <a class="contacto-link" href="mailto:{{ c.email }}">
                      <mat-icon class="link-icon">email</mat-icon> {{ c.email }}
                    </a>
                  }
                </div>
              </mat-card-content>
            </mat-card>
          }
        </div>
      }
    </div>
  `,
  styles: [`
    .header-row { display: flex; align-items: center; justify-content: space-between; flex-wrap: wrap; gap: var(--ph-space-3); margin-bottom: var(--ph-space-4); }
    .page-title { margin: 0; font-size: 1.5rem; font-weight: 700; }
    .search-field { width: 260px; }
    .loading { display: flex; justify-content: center; padding: var(--ph-space-10); }
    .empty-state { display: flex; flex-direction: column; align-items: center; gap: var(--ph-space-3); padding: var(--ph-space-10); color: var(--ph-gray-500); mat-icon { font-size: 3rem; width: 3rem; height: 3rem; } }
    .contactos-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(250px, 1fr)); gap: var(--ph-space-4); }
    .contacto-card mat-card-content { display: flex; gap: var(--ph-space-3); padding: var(--ph-space-4) !important; }
    .contacto-avatar { width: 48px; height: 48px; border-radius: 50%; background: var(--ph-primary); color: white; display: flex; align-items: center; justify-content: center; font-weight: 700; font-size: 1rem; flex-shrink: 0; }
    .contacto-info { display: flex; flex-direction: column; gap: 4px; overflow: hidden; }
    .contacto-nombre { font-weight: 700; font-size: 0.95rem; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
    .contacto-plaza { font-size: 0.8rem; color: var(--ph-gray-500); margin-bottom: 2px; }
    .contacto-link { display: flex; align-items: center; gap: 4px; font-size: 0.82rem; color: var(--ph-primary); text-decoration: none; &:hover { text-decoration: underline; } }
    .link-icon { font-size: 0.85rem; width: 0.85rem; height: 0.85rem; }
  `],
})
export class DirectorioComponent implements OnInit {
  private readonly service = inject(ComunidadService);
  readonly cargando = signal(true);
  readonly contactos = signal<ContactoDirectorio[]>([]);
  busqueda = '';

  readonly filtrados = computed(() => {
    const q = this.busqueda.toLowerCase();
    return q
      ? this.contactos().filter(c =>
          c.nombreCompleto.toLowerCase().includes(q) ||
          c.plazaNumero.toLowerCase().includes(q)
        )
      : this.contactos();
  });

  ngOnInit() {
    this.service.getDirectorio().subscribe({
      next: c => { this.contactos.set(c); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }

  iniciales(nombre: string) {
    return nombre.split(' ').slice(0, 2).map(p => p[0]).join('').toUpperCase();
  }
}
