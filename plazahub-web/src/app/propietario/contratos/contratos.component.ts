import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule, DatePipe, CurrencyPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { StatusBadgeComponent } from '../../shared/status-badge.component';
import { ContratosService, ContratoResumen } from '../services/contratos.service';

@Component({
  selector: 'app-contratos-propietario',
  standalone: true,
  imports: [CommonModule, RouterLink, DatePipe, CurrencyPipe, MatCardModule, MatButtonModule, MatIconModule, MatProgressSpinnerModule, StatusBadgeComponent],
  template: `
    <div class="section">
      <h1 class="page-title">Mis contratos</h1>

      @if (cargando()) {
        <div class="loading"><mat-spinner diameter="40" /></div>
      } @else if (contratos().length === 0) {
        <div class="empty-state">
          <mat-icon>description</mat-icon>
          <p>No tienes contratos de alquiler.</p>
        </div>
      } @else {
        <div class="contratos-list">
          @for (contrato of contratos(); track contrato.id) {
            <mat-card class="contrato-card" [routerLink]="contrato.id">
              <mat-card-content>
                <div class="contrato-header">
                  <div>
                    <div class="contrato-plaza">Plaza {{ contrato.plazaNumero }}</div>
                    <div class="contrato-inquilino">{{ contrato.inquilinoNombre }}</div>
                  </div>
                  <app-status-badge [estado]="contrato.estado" />
                </div>
                <div class="contrato-meta">
                  <span><mat-icon class="meta-icon">calendar_today</mat-icon>{{ contrato.fechaInicio | date:'dd/MM/yyyy' }}
                    @if (contrato.fechaFin) { — {{ contrato.fechaFin | date:'dd/MM/yyyy' }} }
                  </span>
                  <span class="importe">{{ contrato.importeMensual | currency:'EUR':'symbol':'1.2-2':'es' }}/mes</span>
                </div>
              </mat-card-content>
            </mat-card>
          }
        </div>
      }
    </div>
  `,
  styles: [`
    .page-title { margin: 0 0 var(--ph-space-6); font-size: 1.5rem; font-weight: 700; }
    .loading { display: flex; justify-content: center; padding: var(--ph-space-10); }
    .empty-state { display: flex; flex-direction: column; align-items: center; gap: var(--ph-space-3); padding: var(--ph-space-10); color: var(--ph-gray-500); mat-icon { font-size: 3rem; width: 3rem; height: 3rem; } }
    .contratos-list { display: flex; flex-direction: column; gap: var(--ph-space-3); }
    .contrato-card { cursor: pointer; transition: box-shadow 0.2s; &:hover { box-shadow: 0 4px 16px rgba(0,0,0,0.1); } }
    .contrato-card mat-card-content { padding: var(--ph-space-4) !important; }
    .contrato-header { display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: var(--ph-space-3); }
    .contrato-plaza { font-weight: 700; font-size: 1rem; }
    .contrato-inquilino { color: var(--ph-gray-600); font-size: 0.9rem; }
    .contrato-meta { display: flex; justify-content: space-between; align-items: center; font-size: 0.85rem; color: var(--ph-gray-600); }
    .meta-icon { font-size: 1rem; width: 1rem; height: 1rem; vertical-align: middle; margin-right: 2px; }
    .importe { font-weight: 600; color: var(--ph-text-primary); }
  `],
})
export class ContratosPropietarioComponent implements OnInit {
  private readonly service = inject(ContratosService);
  readonly cargando = signal(true);
  readonly contratos = signal<ContratoResumen[]>([]);

  ngOnInit() {
    this.service.getMisContratos().subscribe({
      next: c => { this.contratos.set(c.sort((a, b) => (a.estado === 'ACTIVO' ? -1 : 1))); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }
}
