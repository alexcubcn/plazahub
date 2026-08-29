import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, ActivatedRoute } from '@angular/router';
import { forkJoin } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { map, catchError } from 'rxjs/operators';
import { of } from 'rxjs';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

interface PropietarioDetalle {
  id: string;
  parkingId: string;
  userId?: string;
  nombreCompleto: string;
  nif: string;
  telefono: string;
  email: string;
  iban?: string;
  direccion?: string;
  notas?: string;
  numPlazas: number;
  tieneCuenta: boolean;
  createdAt: string;
}

interface PlazaResumen {
  id: string;
  numeroPlaza: string;
  estado: string;
  flexHabilitada: boolean;
  delegadaAGestor: boolean;
}

const ESTADO_LABELS: Record<string, string> = {
  DISPONIBLE: 'Disponible', EN_VENTA: 'En venta', ALQUILADA: 'Alquilada',
  USO_PROPIO: 'Uso propio', OCUPADA_FLEX: 'Flex', MANTENIMIENTO: 'Mantenimiento',
};

@Component({
  selector: 'app-propietario-ficha',
  standalone: true,
  imports: [
    CommonModule, RouterLink, MatCardModule, MatButtonModule,
    MatIconModule, MatChipsModule, MatProgressSpinnerModule,
  ],
  template: `
    <div class="ficha-header">
      <a mat-button [routerLink]="['/admin/propietarios']" class="back-btn">
        <mat-icon>arrow_back</mat-icon> Propietarios
      </a>
    </div>

    @if (cargando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else if (noEncontrado()) {
      <div class="not-found">
        <mat-icon>person_off</mat-icon>
        <p>Propietario no encontrado.</p>
        <a mat-stroked-button [routerLink]="['/admin/propietarios']">Volver al listado</a>
      </div>
    } @else if (propietario()) {
      <div class="ficha-layout">

        <mat-card class="datos-card">
          <mat-card-header>
            <mat-icon mat-card-avatar>person</mat-icon>
            <mat-card-title>{{ propietario()!.nombreCompleto }}</mat-card-title>
            <mat-card-subtitle>{{ propietario()!.email }}</mat-card-subtitle>
          </mat-card-header>
          <mat-card-content>
            <dl class="data-list">
              <dt>NIF</dt><dd>{{ propietario()!.nif || '—' }}</dd>
              <dt>Teléfono</dt><dd>{{ propietario()!.telefono || '—' }}</dd>
              <dt>Dirección</dt><dd>{{ propietario()!.direccion || '—' }}</dd>
              <dt>IBAN</dt><dd>{{ propietario()!.iban || '—' }}</dd>
              @if (propietario()!.notas) {
                <dt>Notas</dt><dd>{{ propietario()!.notas }}</dd>
              }
            </dl>
            <div class="chips-row">
              @if (propietario()!.tieneCuenta) {
                <mat-chip class="cuenta-chip">
                  <mat-icon matChipAvatar>check_circle</mat-icon> Con cuenta
                </mat-chip>
              } @else {
                <mat-chip class="sin-cuenta-chip">Sin cuenta</mat-chip>
              }
              <mat-chip class="plazas-chip">{{ propietario()!.numPlazas }} plazas</mat-chip>
            </div>
          </mat-card-content>
          <mat-card-actions>
            <a mat-stroked-button [routerLink]="['/admin/plazas']" [queryParams]="{ propietarioId: propietario()!.id }">
              <mat-icon>garage</mat-icon> Ver plazas
            </a>
          </mat-card-actions>
        </mat-card>

        <mat-card class="plazas-card">
          <mat-card-header>
            <mat-card-title>Plazas asignadas</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            @if (plazas().length === 0) {
              <p class="empty-state">Sin plazas asignadas.</p>
            } @else {
              <div class="plazas-lista">
                @for (plaza of plazas(); track plaza.id) {
                  <div class="plaza-row">
                    <span class="plaza-numero">{{ plaza.numeroPlaza }}</span>
                    <mat-chip [class]="'estado-chip estado-' + plaza.estado.toLowerCase()">
                      {{ estadoLabel(plaza.estado) }}
                    </mat-chip>
                    <div class="plaza-flags">
                      @if (plaza.flexHabilitada) {
                        <mat-chip class="flag-chip">Flex</mat-chip>
                      }
                      @if (plaza.delegadaAGestor) {
                        <mat-chip class="flag-chip">Delegada</mat-chip>
                      }
                    </div>
                  </div>
                }
              </div>
            }
          </mat-card-content>
        </mat-card>

      </div>
    }
  `,
  styles: [`
    .ficha-header { margin-bottom: var(--ph-space-4); }
    .back-btn { color: var(--ph-gray-600); }
    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-8); }

    .not-found {
      display: flex; flex-direction: column; align-items: center; gap: var(--ph-space-3);
      padding: var(--ph-space-8); color: var(--ph-gray-500);
    }
    .not-found mat-icon { font-size: 3rem; width: 3rem; height: 3rem; }

    .ficha-layout { display: grid; grid-template-columns: 1fr 1fr; gap: var(--ph-space-5); align-items: start; }
    @media (max-width: 768px) { .ficha-layout { grid-template-columns: 1fr; } }

    .datos-card mat-card-content { padding: var(--ph-space-4) var(--ph-space-4) 0; }
    .data-list { display: grid; grid-template-columns: auto 1fr; gap: var(--ph-space-1) var(--ph-space-4); margin: 0 0 var(--ph-space-3); }
    .data-list dt { font-size: 0.75rem; color: var(--ph-gray-500); text-transform: uppercase; letter-spacing: .04em; align-self: start; padding-top: 2px; }
    .data-list dd { margin: 0; font-size: 0.9rem; }

    .chips-row { display: flex; gap: var(--ph-space-2); flex-wrap: wrap; margin-top: var(--ph-space-2); }
    .cuenta-chip { --mdc-chip-label-text-color: #16a34a; background: #dcfce7 !important; }
    .sin-cuenta-chip { --mdc-chip-label-text-color: var(--ph-gray-600); background: var(--ph-gray-100) !important; }
    .plazas-chip { --mdc-chip-label-text-color: var(--ph-primary); background: color-mix(in srgb, var(--ph-primary) 10%, white) !important; }

    .plazas-card mat-card-content { padding: var(--ph-space-4); }
    .plazas-lista { display: flex; flex-direction: column; gap: var(--ph-space-2); }
    .plaza-row { display: flex; align-items: center; gap: var(--ph-space-2); flex-wrap: wrap; padding: var(--ph-space-2) 0; border-bottom: 1px solid var(--ph-gray-100); }
    .plaza-row:last-child { border-bottom: none; }
    .plaza-numero { font-weight: 700; font-size: 1rem; min-width: 80px; }
    .plaza-flags { display: flex; gap: var(--ph-space-1); }

    .estado-chip { font-size: 0.75rem; }
    .estado-disponible { --mdc-chip-label-text-color: #16a34a; background: #dcfce7 !important; }
    .estado-alquilada { --mdc-chip-label-text-color: #1d4ed8; background: #dbeafe !important; }
    .estado-en_venta { --mdc-chip-label-text-color: #b45309; background: #fef3c7 !important; }
    .estado-mantenimiento { --mdc-chip-label-text-color: #dc2626; background: #fee2e2 !important; }
    .estado-uso_propio, .estado-ocupada_flex { --mdc-chip-label-text-color: #6b21a8; background: #f3e8ff !important; }
    .flag-chip { font-size: 0.7rem; --mdc-chip-label-text-color: var(--ph-gray-600); background: var(--ph-gray-100) !important; }
    .empty-state { color: var(--ph-gray-500); }
  `],
})
export class PropietarioFichaComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly route = inject(ActivatedRoute);

  readonly cargando = signal(true);
  readonly noEncontrado = signal(false);
  readonly propietario = signal<PropietarioDetalle | null>(null);
  readonly plazas = signal<PlazaResumen[]>([]);

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id')!;

    forkJoin({
      propietario: this.http.get<{ data: PropietarioDetalle }>(`/api/v1/propietarios/${id}`).pipe(
        map(r => r.data),
        catchError(() => of(null)),
      ),
      plazas: this.http.get<{ data: PlazaResumen[] }>(`/api/v1/spots?propietarioId=${id}`).pipe(
        map(r => r.data ?? []),
        catchError(() => of([])),
      ),
    }).subscribe(({ propietario, plazas }) => {
      if (!propietario) {
        this.noEncontrado.set(true);
      } else {
        this.propietario.set(propietario);
        this.plazas.set(plazas);
      }
      this.cargando.set(false);
    });
  }

  estadoLabel(e: string): string { return ESTADO_LABELS[e] ?? e; }
}
