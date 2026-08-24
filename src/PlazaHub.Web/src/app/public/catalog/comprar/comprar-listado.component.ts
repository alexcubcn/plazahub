import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { forkJoin, of } from 'rxjs';
import { switchMap, catchError } from 'rxjs/operators';
import { Meta, Title } from '@angular/platform-browser';
import { SpotService, Spot, AnuncioVenta } from '../../../core/spot.service';
import { ParkingService } from '../../../core/parking.service';
import { SpotCardComprarComponent } from '../../../shared/spot-card-comprar.component';
import { FiltrosListadoComponent } from '../../../shared/filtros-listado.component';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

interface SpotConAnuncio { spot: Spot; anuncio?: AnuncioVenta; }

@Component({
  selector: 'app-comprar-listado',
  standalone: true,
  imports: [SpotCardComprarComponent, FiltrosListadoComponent, MatProgressSpinnerModule],
  template: `
    <h1 class="page-title">Plazas en venta</h1>
    <app-filtros-listado />

    @if (loading) {
      <div class="spinner-wrapper">
        <mat-spinner diameter="48" />
      </div>
    } @else if (items.length === 0) {
      <p class="empty-msg">No hay plazas en venta en este momento.</p>
    } @else {
      <div class="grid">
        @for (item of items; track item.spot.id) {
          <app-spot-card-comprar [spot]="item.spot" [anuncio]="item.anuncio" (clicked)="verDetalle($event)" />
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
export class ComprarListadoComponent implements OnInit {
  private readonly spotService = inject(SpotService);
  private readonly parking = inject(ParkingService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly title = inject(Title);
  private readonly meta = inject(Meta);

  items: SpotConAnuncio[] = [];
  loading = true;

  ngOnInit(): void {
    const parkingName = this.parking.info?.slug ?? 'PlazaHub';
    this.title.setTitle(`Plazas en venta — ${parkingName}`);
    this.meta.updateTag({ property: 'og:title', content: `Plazas en venta — ${parkingName}` });
    this.meta.updateTag({ property: 'og:description', content: `Encuentra plazas de parking en venta en ${parkingName}.` });

    this.route.queryParams.subscribe(params => {
      this.loading = true;
      const tipoVehiculo = params['tipoVehiculo'];
      const planta = params['planta'] !== undefined ? Number(params['planta']) : undefined;

      this.spotService.getSpots('EN_VENTA', { tipoVehiculo, planta }).pipe(
        switchMap(spots =>
          spots.length === 0
            ? of([])
            : forkJoin(
                spots.map(spot =>
                  this.spotService.getAnuncioVenta(spot.id).pipe(
                    catchError(() => of(undefined)),
                    switchMap(anuncio => of({ spot, anuncio }))
                  )
                )
              )
        )
      ).subscribe({
        next: items => { this.items = items as SpotConAnuncio[]; this.loading = false; },
        error: () => { this.items = []; this.loading = false; }
      });
    });
  }

  verDetalle(id: string): void {
    this.router.navigate(['/plazas/comprar', id]);
  }
}
