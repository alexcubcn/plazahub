import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, Router, Params } from '@angular/router';
import { Meta, Title } from '@angular/platform-browser';
import { skip } from 'rxjs/operators';
import { SpotService, Spot } from '../../../core/services/spot.service';
import { ParkingService } from '../../../core/services/parking.service';
import { SpotCardAlquilerComponent } from '../../../shared/spot-card-alquiler.component';
import { FiltrosListadoComponent } from '../../../shared/filtros-listado.component';
import { EmptyStateComponent } from '../../../shared/empty-state.component';
import { SkeletonCardComponent } from '../../../shared/skeleton-card.component';

@Component({
  selector: 'app-alquiler-listado',
  standalone: true,
  imports: [SpotCardAlquilerComponent, FiltrosListadoComponent, EmptyStateComponent, SkeletonCardComponent],
  template: `
    <div class="hero">
      <h1 class="hero-title">Encuentra tu plaza de parking</h1>
      <p class="hero-subtitle">Alquiler mensual · Sin permanencia mínima · Pago flexible</p>
    </div>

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
      <app-skeleton-card [count]="6" />
    } @else if (spots.length === 0) {
      <app-empty-state
        icon="local_parking"
        title="No hay plazas disponibles"
        message="En este momento no hay plazas en alquiler. Vuelve a consultar próximamente."
      />
    } @else {
      <div class="grid ph-list-animated">
        @for (spot of spots; track spot.id; let i = $index) {
          <app-spot-card-alquiler
            [spot]="spot"
            (clicked)="verDetalle($event)"
            [style.animation-delay]="'calc(min(' + i + ' * 60ms, 300ms))'"
          />
        }
      </div>
    }
  `,
  styles: [`
    .hero {
      position: relative;
      overflow: hidden;
      border-radius: var(--ph-radius-lg);
      padding: var(--ph-space-10) var(--ph-space-8);
      margin-bottom: var(--ph-space-6);
      animation: ph-fade-slide-in 400ms var(--ph-easing-out) both;
      background:
        linear-gradient(to right, rgba(13,33,55,0.88) 0%, rgba(13,33,55,0.88) 45%, rgba(13,33,55,0.45) 75%, rgba(13,33,55,0.3) 100%),
        url('/images/parking-hero.png') right center / cover no-repeat;
    }
    .hero-title {
      font-size: 32px;
      font-weight: 800;
      color: #fff;
      margin: 0 0 var(--ph-space-2);
      letter-spacing: -0.02em;
      text-shadow: 0 2px 12px rgba(0,0,0,0.3);
    }
    .hero-subtitle {
      font-size: 1rem;
      color: rgba(255,255,255,0.65);
      margin: 0;
    }
    .grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(260px, 1fr)); gap: var(--ph-space-6); }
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
    const parkingName = this.parking.info?.slug ?? 'Aparkio';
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
