import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, Router, Params } from '@angular/router';
import { Meta, Title } from '@angular/platform-browser';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { skip } from 'rxjs/operators';
import { SpotService, Spot } from '../../../core/services/spot.service';
import { ParkingService } from '../../../core/services/parking.service';
import { SpotCardAlquilerComponent } from '../../../shared/spot-card-alquiler.component';
import { FiltrosListadoComponent } from '../../../shared/filtros-listado.component';
import { EmptyStateComponent } from '../../../shared/empty-state.component';
import { PageHeaderComponent } from '../../../shared/page-header.component';

@Component({
  selector: 'app-alquiler-listado',
  standalone: true,
  imports: [SpotCardAlquilerComponent, FiltrosListadoComponent, MatProgressSpinnerModule, EmptyStateComponent, PageHeaderComponent],
  template: `
    <app-page-header title="Plazas en alquiler" />
    <app-filtros-listado />

    @if (parkingInfo?.alturaMaximaMetros != null || parkingInfo?.anchoMaximoMetros != null) {
      <div class="parking-restrictions">
        <span class="material-icons restrict-icon">straighten</span>
        <span>Restricciones de acceso:
          @if (parkingInfo?.alturaMaximaMetros != null) {
            <strong>Altura máx. {{ parkingInfo!.alturaMaximaMetros }} m</strong>
          }
          @if (parkingInfo?.alturaMaximaMetros != null && parkingInfo?.anchoMaximoMetros != null) { · }
          @if (parkingInfo?.anchoMaximoMetros != null) {
            <strong>Ancho máx. {{ parkingInfo!.anchoMaximoMetros }} m</strong>
          }
        </span>
      </div>
    }

    @if (loading) {
      <div class="spinner-wrapper"><mat-spinner diameter="48" /></div>
    } @else if (spots.length === 0) {
      <app-empty-state
        icon="local_parking"
        title="No hay plazas disponibles"
        message="En este momento no hay plazas en alquiler. Vuelve a consultar próximamente."
      />
    } @else {
      <div class="grid">
        @for (spot of spots; track spot.id) {
          <app-spot-card-alquiler [spot]="spot" (clicked)="verDetalle($event)" />
        }
      </div>
    }
  `,
  styles: [`
    .grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(260px, 1fr)); gap: var(--ph-space-6); }
    .spinner-wrapper { display: flex; justify-content: center; padding: var(--ph-space-12); }
    .parking-restrictions { display: flex; align-items: center; gap: 8px; background: #fff8e1; border: 1px solid #ffe082; border-radius: 8px; padding: 10px 16px; margin-bottom: var(--ph-space-4); font-size: 0.9rem; color: #795548; }
    .restrict-icon { font-size: 1.1rem; color: #f57c00; }
  `]
})
export class AlquilerListadoComponent implements OnInit {
  private readonly spotService = inject(SpotService);
  private readonly parking = inject(ParkingService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly title = inject(Title);
  private readonly meta = inject(Meta);

  spots: Spot[] = [];
  loading = true;
  parkingInfo = this.parking.info;

  ngOnInit(): void {
    const parkingName = this.parking.info?.slug ?? 'ParkingHub';
    this.title.setTitle(`Plazas en alquiler — ${parkingName}`);
    this.meta.updateTag({ property: 'og:title', content: `Plazas en alquiler — ${parkingName}` });
    this.meta.updateTag({ property: 'og:description', content: `Descubre plazas de parking disponibles para alquilar en ${parkingName}.` });

    this.cargarSpots(this.route.snapshot.queryParams);
    this.route.queryParams.pipe(skip(1)).subscribe(params => this.cargarSpots(params));
  }

  private cargarSpots(params: Params): void {
    this.loading = true;
    const tipoVehiculo = params['tipoVehiculo'];
    const planta = params['planta'] !== undefined ? Number(params['planta']) : undefined;
    this.spotService.getSpots('DISPONIBLE', { tipoVehiculo, planta }).subscribe({
      next: spots => { this.spots = spots; this.loading = false; this.cdr.detectChanges(); },
      error: () => { this.spots = []; this.loading = false; this.cdr.detectChanges(); }
    });
  }

  verDetalle(id: string): void {
    this.router.navigate(['/plazas/alquiler', id]);
  }
}
