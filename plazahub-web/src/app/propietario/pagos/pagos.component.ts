import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule, DatePipe, CurrencyPipe } from '@angular/common';
import { forkJoin } from 'rxjs';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { PagosService, PagoAlquiler, PagoComunidad } from '../services/pagos.service';
import { SkeletonCardComponent } from '../../shared/skeleton-card.component';

type PagoItem = (PagoAlquiler | PagoComunidad) & { tipo: 'ALQUILER' | 'COMUNIDAD' };

const ESTADO_COLOR: Record<string, string> = {
  PENDIENTE: '#f59e0b',
  EN_GARITA: '#3b82f6',
  CONFIRMADO: '#10b981',
  NOTIFICADO_POR_INQUILINO: '#8b5cf6',
  ENTREGADO_PROPIETARIO: '#10b981',
};

@Component({
  selector: 'app-pagos-propietario',
  standalone: true,
  imports: [CommonModule, DatePipe, CurrencyPipe, MatCardModule, MatButtonModule, MatIconModule, MatChipsModule, SkeletonCardComponent],
  template: `
    <div class="section">
      <h1 class="page-title">Mis pagos</h1>

      @if (cargando()) {
        <app-skeleton-card [count]="3" />
      } @else if (pagos().length === 0) {
        <div class="empty-state">
          <mat-icon>payments</mat-icon>
          <p>No hay pagos registrados.</p>
        </div>
      } @else {
        <div class="pagos-list ph-list-animated">
          @for (pago of pagos(); track pago.id) {
            <div class="pago-row ph-card-interactive">
              <div class="pago-info">
                <div class="pago-tipo">
                  <mat-icon class="tipo-icon">{{ pago.tipo === 'ALQUILER' ? 'home' : 'apartment' }}</mat-icon>
                  <span>{{ pago.tipo === 'ALQUILER' ? ('Alquiler · ' + (asAlquiler(pago)?.periodo ?? '')) : ('Comunidad · ' + (asComunidad(pago)?.concepto ?? '')) }}</span>
                </div>
                @if (pago.fechaVencimiento) {
                  <div class="pago-fecha">Vence: {{ pago.fechaVencimiento | date:'dd/MM/yyyy' }}</div>
                }
              </div>
              <div class="pago-right">
                <span class="pago-importe">{{ pago.importe | currency:'EUR':'symbol':'1.2-2':'es' }}</span>
                <span class="estado-badge" [style.background]="estadoColor(pago.estado) + '22'" [style.color]="estadoColor(pago.estado)">
                  {{ pago.estado.replace('_', ' ') }}
                </span>
                @if (pago.tipo === 'ALQUILER' && (pago.estado === 'CONFIRMADO' || pago.estado === 'ENTREGADO_PROPIETARIO')) {
                  <button mat-icon-button title="Descargar recibo" (click)="descargar(pago.id, pago.tipo, pago)">
                    <mat-icon>download</mat-icon>
                  </button>
                }
              </div>
            </div>
          }
        </div>
      }
    </div>
  `,
  styles: [`
    .page-title { margin: 0 0 var(--ph-space-6); font-size: 1.5rem; font-weight: 700; }
    .loading { display: flex; justify-content: center; padding: var(--ph-space-10); }
    .empty-state { display: flex; flex-direction: column; align-items: center; gap: var(--ph-space-3); padding: var(--ph-space-10); color: var(--ph-gray-500); mat-icon { font-size: 3rem; width: 3rem; height: 3rem; } }
    .pagos-list { display: flex; flex-direction: column; gap: 0; border: 1px solid var(--ph-gray-200); border-radius: var(--ph-radius-md); overflow: hidden; }
    .pago-row { display: flex; justify-content: space-between; align-items: center; padding: var(--ph-space-3) var(--ph-space-4); background: white; border-bottom: 1px solid var(--ph-gray-100); &:last-child { border-bottom: none; } }
    .pago-info { display: flex; flex-direction: column; gap: 4px; }
    .pago-tipo { display: flex; align-items: center; gap: var(--ph-space-2); font-weight: 500; }
    .tipo-icon { font-size: 1rem; width: 1rem; height: 1rem; color: var(--ph-gray-500); }
    .pago-fecha { font-size: 0.8rem; color: var(--ph-gray-500); }
    .pago-right { display: flex; align-items: center; gap: var(--ph-space-3); }
    .pago-importe { font-weight: 700; }
    .estado-badge { padding: 2px 10px; border-radius: 999px; font-size: 0.75rem; font-weight: 600; white-space: nowrap; }
  `],
})
export class PagosPropietarioComponent implements OnInit {
  private readonly service = inject(PagosService);
  readonly cargando = signal(true);
  readonly pagos = signal<PagoItem[]>([]);

  ngOnInit() {
    forkJoin({
      alquiler: this.service.getPagosAlquiler(),
      comunidad: this.service.getPagosComunidad(),
    }).subscribe({
      next: ({ alquiler, comunidad }) => {
        const todos: PagoItem[] = [
          ...alquiler.map(p => p as PagoItem),
          ...comunidad.map(p => p as PagoItem),
        ].sort((a, b) => (a.fechaVencimiento ?? '') < (b.fechaVencimiento ?? '') ? -1 : 1);
        this.pagos.set(todos);
        this.cargando.set(false);
      },
      error: () => this.cargando.set(false),
    });
  }

  estadoColor(estado: string) { return ESTADO_COLOR[estado] ?? '#6b7280'; }
  asAlquiler(p: PagoItem) { return p.tipo === 'ALQUILER' ? p as PagoAlquiler : null; }
  asComunidad(p: PagoItem) { return p.tipo === 'COMUNIDAD' ? p as PagoComunidad : null; }

  descargar(id: string, tipo: string, pago: PagoItem) {
    if (tipo === 'ALQUILER') {
      this.service.descargarRecibo(id, `recibo-${id}.pdf`);
    }
  }
}
