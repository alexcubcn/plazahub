import { Component, Input } from '@angular/core';

const ESTADO_CONFIG: Record<string, { label: string; cssVar: string }> = {
  DISPONIBLE:    { label: 'Disponible',    cssVar: '--ph-estado-disponible' },
  ALQUILADA:     { label: 'Alquilada',     cssVar: '--ph-estado-alquilada' },
  EN_VENTA:      { label: 'En venta',      cssVar: '--ph-estado-en-venta' },
  USO_PROPIO:    { label: 'Uso propio',    cssVar: '--ph-estado-uso-propio' },
  OCUPADA_FLEX:  { label: 'Ocupada (flex)',cssVar: '--ph-estado-ocupada-flex' },
  MANTENIMIENTO: { label: 'Mantenimiento', cssVar: '--ph-estado-mantenimiento' },
};

@Component({
  selector: 'app-status-badge',
  standalone: true,
  template: `
    <span class="badge" [style.--badge-color]="color">{{ label }}</span>
  `,
  styles: [`
    .badge {
      display: inline-block;
      padding: 2px 10px;
      border-radius: var(--ph-radius-sm);
      font-size: 12px;
      font-weight: 600;
      background: color-mix(in srgb, var(--badge-color) 15%, white);
      color: var(--badge-color);
      border: 1px solid color-mix(in srgb, var(--badge-color) 30%, white);
      white-space: nowrap;
    }
  `]
})
export class StatusBadgeComponent {
  @Input({ required: true }) estado!: string;

  get config() { return ESTADO_CONFIG[this.estado?.toUpperCase()]; }
  get label() { return this.config?.label ?? this.estado; }
  get color() { return this.config ? `var(${this.config.cssVar})` : 'var(--ph-gray-500)'; }
}
