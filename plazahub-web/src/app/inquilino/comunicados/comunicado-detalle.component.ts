import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ComunidadService, ComunicadoDetalle } from '../../propietario/services/comunidad.service';

@Component({
  selector: 'app-comunicado-detalle-inquilino',
  standalone: true,
  imports: [CommonModule, RouterLink, DatePipe, MatButtonModule, MatIconModule, MatCardModule, MatProgressSpinnerModule],
  template: `
    <div class="section">
      <a routerLink="../" mat-button>
        <mat-icon>arrow_back</mat-icon> Volver
      </a>

      @if (cargando()) {
        <div class="loading"><mat-spinner diameter="40" /></div>
      } @else if (comunicado()) {
        <mat-card class="detalle-card">
          <mat-card-header>
            <mat-card-title>{{ comunicado()!.titulo }}</mat-card-title>
            <mat-card-subtitle>{{ comunicado()!.tipo }} · {{ comunicado()!.publicadoEn | date:'dd/MM/yyyy HH:mm' }}</mat-card-subtitle>
          </mat-card-header>
          <mat-card-content>
            <div class="cuerpo" [innerHTML]="comunicado()!.cuerpo"></div>
          </mat-card-content>
        </mat-card>
      } @else {
        <p class="error">Comunicado no encontrado.</p>
      }
    </div>
  `,
  styles: [`
    .section { display: flex; flex-direction: column; gap: var(--ph-space-4); }
    .loading { display: flex; justify-content: center; padding: var(--ph-space-10); }
    .detalle-card { margin-top: var(--ph-space-2); }
    .cuerpo { margin-top: var(--ph-space-4); line-height: 1.7; color: var(--ph-text-primary); }
    .error { color: var(--ph-gray-500); text-align: center; }
  `],
})
export class ComunicadoDetalleInquilinoComponent implements OnInit {
  private readonly service = inject(ComunidadService);
  private readonly route = inject(ActivatedRoute);
  readonly cargando = signal(true);
  readonly comunicado = signal<ComunicadoDetalle | null>(null);

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id')!;
    this.service.getComunicado(id).subscribe({
      next: c => {
        this.comunicado.set(c);
        this.cargando.set(false);
        if (!c.leido) this.service.marcarLeido(id).subscribe();
      },
      error: () => this.cargando.set(false),
    });
  }
}
