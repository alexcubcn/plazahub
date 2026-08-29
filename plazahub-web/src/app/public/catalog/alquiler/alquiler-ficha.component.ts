import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Meta, Title } from '@angular/platform-browser';
import { SpotService, Spot } from '../../../core/services/spot.service';
import { ParkingService } from '../../../core/services/parking.service';
import { GaleriaComponent } from '../../../shared/galeria.component';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDividerModule } from '@angular/material/divider';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-alquiler-ficha',
  standalone: true,
  imports: [GaleriaComponent, MatButtonModule, MatProgressSpinnerModule, MatDividerModule, MatCardModule, RouterLink],
  template: `
    @if (loading) {
      <div class="spinner-wrapper"><mat-spinner diameter="48" /></div>
    } @else if (error) {
      <div class="error-state">
        <span class="material-icons">error_outline</span>
        <h2>Plaza no disponible</h2>
        <p>La plaza que buscas no existe o no está disponible para alquilar.</p>
        <a mat-raised-button color="primary" routerLink="/plazas/alquiler">Ver plazas en alquiler</a>
      </div>
    } @else if (spot) {
      <div class="ficha">
        <a mat-button routerLink="/plazas/alquiler" class="back-link">← Volver al listado</a>
        <app-galeria [fotos]="spot.fotos" />
        <mat-divider class="divider" />
        <div class="detalle">
          <h1>Plaza {{ spot.numero }}</h1>
          <p><strong>Planta:</strong> {{ spot.planta }}</p>
          @if (spot.largoCm && spot.anchoCm) {
            <p><strong>Dimensiones:</strong> {{ spot.largoCm / 100 }}m × {{ spot.anchoCm / 100 }}m</p>
          }
          @if (spot.tiposVehiculo.length) {
            <p><strong>Tipos de vehículo:</strong> {{ spot.tiposVehiculo.join(', ') }}</p>
          }
          @if (spot.descripcion) {
            <p>{{ spot.descripcion }}</p>
          }
          @if (parkingInfo?.alturaMaximaMetros != null || parkingInfo?.anchoMaximoMetros != null) {
            <div class="parking-restrictions">
              <span class="material-icons restrict-icon">straighten</span>
              <span>Acceso:
                @if (parkingInfo?.alturaMaximaMetros != null) {
                  altura máx. <strong>{{ parkingInfo!.alturaMaximaMetros }} m</strong>
                }
                @if (parkingInfo?.alturaMaximaMetros != null && parkingInfo?.anchoMaximoMetros != null) { · }
                @if (parkingInfo?.anchoMaximoMetros != null) {
                  ancho máx. <strong>{{ parkingInfo!.anchoMaximoMetros }} m</strong>
                }
              </span>
            </div>
          }
        </div>
        <mat-divider class="divider" />
        <mat-card class="formulario-placeholder">
          <mat-card-header><mat-card-title>Solicitar alquiler</mat-card-title></mat-card-header>
          <mat-card-content>
            <p class="proximamente">Próximamente — el formulario de solicitud de alquiler estará disponible en breve.</p>
          </mat-card-content>
        </mat-card>
      </div>
    }
  `,
  styles: [`
    .spinner-wrapper, .error-state { display: flex; flex-direction: column; align-items: center; justify-content: center; padding: 64px; gap: 16px; text-align: center; }
    .error-state .material-icons { font-size: 64px; color: #bdbdbd; }
    .ficha { max-width: 720px; }
    .back-link { margin-bottom: 16px; display: inline-flex; }
    .detalle { margin: 16px 0; }
    .detalle h1 { margin-top: 0; }
    .divider { margin: 16px 0; }
    .formulario-placeholder { background: #f9fbe7; }
    .proximamente { color: #757575; font-style: italic; }
    .parking-restrictions { display: inline-flex; align-items: center; gap: 6px; background: #fff8e1; border: 1px solid #ffe082; border-radius: 6px; padding: 6px 12px; font-size: 0.88rem; color: #795548; margin-top: 8px; }
    .restrict-icon { font-size: 1rem; color: #f57c00; }
  `]
})
export class AlquilerFichaComponent implements OnInit {
  private readonly spotService = inject(SpotService);
  private readonly parking = inject(ParkingService);
  private readonly route = inject(ActivatedRoute);
  private readonly title = inject(Title);
  private readonly meta = inject(Meta);

  spot?: Spot;
  loading = true;
  error = false;
  parkingInfo = this.parking.info;

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id')!;
    this.spotService.getSpot(id).subscribe({
      next: spot => {
        if (spot.estado !== 'DISPONIBLE') { this.error = true; this.loading = false; return; }
        this.spot = spot;
        this.loading = false;
        const parkingName = this.parking.info?.slug ?? 'ParkingHub';
        this.title.setTitle(`Plaza ${spot.numero} en alquiler — ${parkingName}`);
        this.meta.updateTag({ property: 'og:title', content: `Plaza ${spot.numero} en alquiler — ${parkingName}` });
        this.meta.updateTag({ property: 'og:description', content: `Plaza de parking en alquiler. Planta ${spot.planta}.` });
        const ogImage = spot.fotos?.[0] ?? spot.fotoUrl;
        if (ogImage) this.meta.updateTag({ property: 'og:image', content: ogImage });
      },
      error: () => { this.error = true; this.loading = false; }
    });
  }
}
