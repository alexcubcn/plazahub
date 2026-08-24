import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule, DatePipe, CurrencyPipe } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { InquilinoService, MiContrato } from '../services/inquilino.service';

const METODO_LABEL: Record<string, string> = {
  EFECTIVO: 'Efectivo en garita',
  BIZUM_PROPIETARIO: 'Bizum al propietario',
  BIZUM_PARKING: 'Bizum al parking',
};

@Component({
  selector: 'app-contrato-inquilino',
  standalone: true,
  imports: [CommonModule, DatePipe, CurrencyPipe, MatCardModule, MatIconModule, MatProgressSpinnerModule],
  template: `
    <div class="section">
      <h1 class="page-title">Mi contrato</h1>

      @if (cargando()) {
        <div class="loading"><mat-spinner diameter="40" /></div>
      } @else if (!contrato()) {
        <div class="empty-state">
          <mat-icon>description</mat-icon>
          <p>No tienes ningún contrato de alquiler activo.</p>
          <p class="hint">Contacta con el administrador del parking si crees que es un error.</p>
        </div>
      } @else {
        <mat-card class="detalle-card">
          <mat-card-header>
            <mat-icon mat-card-avatar>description</mat-icon>
            <mat-card-title>Plaza {{ contrato()!.plazaNumero }}</mat-card-title>
            <mat-card-subtitle>Contrato activo</mat-card-subtitle>
          </mat-card-header>
          <mat-card-content>
            <div class="campos">
              <div class="campo">
                <span class="campo-label">Planta</span>
                <span class="campo-valor">{{ contrato()!.planta != null ? contrato()!.planta : 'No especificada' }}</span>
              </div>
              <div class="campo">
                <span class="campo-label">Propietario</span>
                <span class="campo-valor">{{ contrato()!.propietarioNombre }}</span>
              </div>
              <div class="campo">
                <span class="campo-label">Inicio del contrato</span>
                <span class="campo-valor">{{ contrato()!.fechaInicio | date:'dd/MM/yyyy' }}</span>
              </div>
              <div class="campo">
                <span class="campo-label">Fin del contrato</span>
                <span class="campo-valor">{{ contrato()!.fechaFin ? (contrato()!.fechaFin | date:'dd/MM/yyyy') : 'Indefinido' }}</span>
              </div>
              <div class="campo">
                <span class="campo-label">Importe mensual</span>
                <span class="campo-valor importe">{{ contrato()!.importeMensual | currency:'EUR':'symbol':'1.2-2':'es' }}</span>
              </div>
              <div class="campo">
                <span class="campo-label">Método de pago</span>
                <span class="campo-valor">{{ metodoPagoLabel(contrato()!.metodoPago) }}</span>
              </div>
              <div class="campo">
                <span class="campo-label">Estado</span>
                <span class="estado-badge">{{ contrato()!.estado }}</span>
              </div>
            </div>
          </mat-card-content>
        </mat-card>
      }
    </div>
  `,
  styles: [`
    .page-title { margin: 0 0 var(--ph-space-6); font-size: 1.5rem; font-weight: 700; }
    .loading { display: flex; justify-content: center; padding: var(--ph-space-10); }
    .empty-state { display: flex; flex-direction: column; align-items: center; gap: var(--ph-space-3); padding: var(--ph-space-10); color: var(--ph-gray-500); mat-icon { font-size: 3rem; width: 3rem; height: 3rem; } }
    .hint { font-size: 0.85rem; color: var(--ph-gray-400); margin: 0; }
    .detalle-card { max-width: 600px; }
    .campos { display: flex; flex-direction: column; gap: var(--ph-space-4); margin-top: var(--ph-space-4); }
    .campo { display: flex; justify-content: space-between; align-items: center; padding: var(--ph-space-3) 0; border-bottom: 1px solid var(--ph-gray-100); &:last-child { border-bottom: none; } }
    .campo-label { font-size: 0.85rem; color: var(--ph-gray-500); }
    .campo-valor { font-weight: 500; }
    .importe { font-size: 1.1rem; font-weight: 700; color: var(--ph-primary); }
    .estado-badge { background: #d1fae5; color: #065f46; padding: 3px 12px; border-radius: 999px; font-size: 0.8rem; font-weight: 700; }
  `],
})
export class ContratoInquilinoComponent implements OnInit {
  private readonly service = inject(InquilinoService);
  readonly cargando = signal(true);
  readonly contrato = signal<MiContrato | null>(null);

  ngOnInit() {
    this.service.getMiContrato().subscribe({
      next: c => { this.contrato.set(c); this.cargando.set(false); },
      error: () => this.cargando.set(false),
    });
  }

  metodoPagoLabel(metodo: string) { return METODO_LABEL[metodo] ?? metodo; }
}
