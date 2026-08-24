import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Meta, Title } from '@angular/platform-browser';
import { SpotService, Spot } from '../../../core/spot.service';
import { ParkingService } from '../../../core/parking.service';
import { SpotCardAlquilerComponent } from '../../../shared/spot-card-alquiler.component';
import { FiltrosListadoComponent } from '../../../shared/filtros-listado.component';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

@Component({
  selector: 'app-alquiler-listado',
  standalone: true,
  imports: [SpotCardAlquilerComponent, FiltrosListadoComponent, MatProgressSpinnerModule],
  template: `
    <h1 class="page-title">Plazas en alquiler</h1>
    <app-filtros-listado />

    @if (loading) {
      <div class="spinner-wrapper">
        <mat-spinner diameter="48" />
      </div>
    } @else if (spots.length === 0) {
      <p class="empty-msg">No hay plazas disponibles en este momento.</p>
    } @else {
      <div class="grid">
        @for (spot of spots; track spot.id) {
          <app-spot-card-alquiler [spot]="spot" (clicked)="verDetalle($event)" />
        }
      </div>
    }
  `,
  styles: [`
    .page-title { margin-bottom: 8px; }
    .grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(240px, 1fr)); gap: 16px; }
    .spinner-wrapper { display: flex; justify-content: center; padding: 48px; }
    .empty-msg { color: #757575; font-size: 1.1rem; text-align: center; padding: 48px 0; }
  `]
})
export class AlquilerListadoComponent implements OnInit {
  private readonly spotService = inject(SpotService);
  private readonly parking = inject(ParkingService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly title = inject(Title);
  private readonly meta = inject(Meta);

  spots: Spot[] = [];
  loading = true;

  ngOnInit(): void {
    const parkingName = this.parking.info?.slug ?? 'PlazaHub';
    this.title.setTitle(`Plazas en alquiler — ${parkingName}`);
    this.meta.updateTag({ property: 'og:title', content: `Plazas en alquiler — ${parkingName}` });
    this.meta.updateTag({ property: 'og:description', content: `Descubre plazas de parking disponibles para alquilar en ${parkingName}.` });

    this.route.queryParams.subscribe(params => {
      this.loading = true;
      const tipoVehiculo = params['tipoVehiculo'];
      const planta = params['planta'] !== undefined ? Number(params['planta']) : undefined;
      this.spotService.getSpots('DISPONIBLE', { tipoVehiculo, planta }).subscribe({
        next: spots => { this.spots = spots; this.loading = false; },
        error: () => { this.spots = []; this.loading = false; }
      });
    });
  }

  verDetalle(id: string): void {
    this.router.navigate(['/plazas/alquiler', id]);
  }
}
