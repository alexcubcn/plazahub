import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Meta, Title } from '@angular/platform-browser';
import { SpotService, Spot } from '../../../core/spot.service';
import { ParkingService } from '../../../core/parking.service';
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
          <p class="planta"><strong>Planta:</strong> {{ spot.planta }}</p>
          @if (spot.largo && spot.ancho) {
            <p><strong>Dimensiones:</strong> {{ spot.largo }}m × {{ spot.ancho }}m</p>
          }
          @if (spot.tiposVehiculo.length) {
            <p><strong>Tipos de vehículo:</strong> {{ spot.tiposVehiculo.join(', ') }}</p>
          }
          @if (spot.descripcion) {
            <p>{{ spot.descripcion }}</p>
          }
        </div>
        <mat-divider class="divider" />

        <mat-card class="formulario-placeholder">
          <mat-card-header>
            <mat-card-title>Solicitar alquiler</mat-card-title>
          </mat-card-header>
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
  `]
})
export class AlquilerFichaComponent implements OnInit {
  private readonly spotService = inject(SpotService);
  private readonly parking = inject(ParkingService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly title = inject(Title);
  private readonly meta = inject(Meta);

  spot?: Spot;
  loading = true;
  error = false;

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id')!;
    this.spotService.getSpot(id).subscribe({
      next: spot => {
        if (spot.estado !== 'DISPONIBLE') {
          this.error = true;
          this.loading = false;
          return;
        }
        this.spot = spot;
        this.loading = false;

        const parkingName = this.parking.info?.slug ?? 'PlazaHub';
        this.title.setTitle(`Plaza ${spot.numero} en alquiler — ${parkingName}`);
        this.meta.updateTag({ property: 'og:title', content: `Plaza ${spot.numero} en alquiler — ${parkingName}` });
        this.meta.updateTag({ property: 'og:description', content: `Plaza de parking en alquiler. Planta ${spot.planta}.` });
        const ogImage = spot.fotos?.[0] ?? spot.fotoUrl;
        if (ogImage) {
          this.meta.updateTag({ property: 'og:image', content: ogImage });
        }
      },
      error: () => { this.error = true; this.loading = false; }
    });
  }
}
