import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule, DatePipe, CurrencyPipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { StatusBadgeComponent } from '../../shared/status-badge.component';
import { ContratosService, ContratoDetalle } from '../services/contratos.service';

@Component({
  selector: 'app-contrato-detalle',
  standalone: true,
  imports: [CommonModule, RouterLink, DatePipe, CurrencyPipe, MatCardModule, MatButtonModule, MatIconModule, MatProgressSpinnerModule, StatusBadgeComponent],
  template: `
    <div class="section">
      <a routerLink="../" mat-button>
        <mat-icon>arrow_back</mat-icon> Volver a contratos
      </a>

      @if (cargando()) {
        <div class="loading"><mat-spinner diameter="40" /></div>
      } @else if (contrato()) {
        <mat-card class="detalle-card">
          <mat-card-header>
            <mat-card-title>Contrato — Plaza {{ contrato()!.plazaNumero }}</mat-card-title>
            <div class="header-badge"><app-status-badge [estado]="contrato()!.estado" /></div>
          </mat-card-header>
          <mat-card-content>
            <div class="info-grid">
              <div class="info-item">
                <span class="info-label">Inquilino</span>
                <span>{{ contrato()!.inquilinoNombre }}</span>
              </div>
              <div class="info-item">
                <span class="info-label">Email</span>
                <span>{{ contrato()!.inquilinoEmail }}</span>
              </div>
              <div class="info-item">
                <span class="info-label">Inicio</span>
                <span>{{ contrato()!.fechaInicio | date:'dd/MM/yyyy' }}</span>
              </div>
              @if (contrato()!.fechaFin) {
                <div class="info-item">
                  <span class="info-label">Fin</span>
                  <span>{{ contrato()!.fechaFin | date:'dd/MM/yyyy' }}</span>
                </div>
              }
              <div class="info-item">
                <span class="info-label">Importe mensual</span>
                <span class="importe">{{ contrato()!.importeMensual | currency:'EUR':'symbol':'1.2-2':'es' }}</span>
              </div>
              <div class="info-item">
                <span class="info-label">Método de pago</span>
                <span>{{ contrato()!.metodoPago }}</span>
              </div>
              @if (contrato()!.notas) {
                <div class="info-item full-width">
                  <span class="info-label">Notas</span>
                  <span>{{ contrato()!.notas }}</span>
                </div>
              }
            </div>
          </mat-card-content>
        </mat-card>
      } @else {
        <p class="error">Contrato no encontrado.</p>
      }
    </div>
  `,
  styles: [`
    .section { display: flex; flex-direction: column; gap: var(--ph-space-4); }
    .loading { display: flex; justify-content: center; padding: var(--ph-space-10); }
    .detalle-card { margin-top: var(--ph-space-2); }
    .detalle-card mat-card-header { display: flex; justify-content: space-between; align-items: center; }
    .header-badge { margin-left: auto; }
    .info-grid { display: grid; grid-template-columns: 1fr 1fr; gap: var(--ph-space-4); margin-top: var(--ph-space-4); }
    .info-item { display: flex; flex-direction: column; gap: 4px; }
    .info-item.full-width { grid-column: 1 / -1; }
    .info-label { font-size: 0.8rem; color: var(--ph-gray-500); text-transform: uppercase; letter-spacing: 0.05em; }
    .importe { font-weight: 700; font-size: 1.1rem; color: var(--ph-primary); }
    .error { color: var(--ph-gray-500); text-align: center; }
  `],
})
export class ContratoDetalleComponent implements OnInit {
  private readonly service = inject(ContratosService);
  private readonly route = inject(ActivatedRoute);
  readonly cargando = signal(true);
  readonly contrato = signal<ContratoDetalle | null>(null);

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id')!;
    this.service.getContrato(id).subscribe({
      next: c => { this.contrato.set(c); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }
}
