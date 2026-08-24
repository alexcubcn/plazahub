import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Meta, Title } from '@angular/platform-browser';
import { forkJoin } from 'rxjs';
import { catchError, of } from 'rxjs';
import { SpotService, Spot, AnuncioVenta } from '../../../core/spot.service';
import { ParkingService } from '../../../core/parking.service';
import { GaleriaComponent } from '../../../shared/galeria.component';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDividerModule } from '@angular/material/divider';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';

@Component({
  selector: 'app-comprar-ficha',
  standalone: true,
  imports: [
    GaleriaComponent, MatButtonModule, MatProgressSpinnerModule,
    MatDividerModule, MatCardModule, MatFormFieldModule, MatInputModule,
    ReactiveFormsModule, RouterLink
  ],
  template: `
    @if (loading) {
      <div class="spinner-wrapper"><mat-spinner diameter="48" /></div>
    } @else if (error) {
      <div class="error-state">
        <span class="material-icons">error_outline</span>
        <h2>Plaza no disponible</h2>
        <p>La plaza que buscas no existe o no está disponible para comprar.</p>
        <a mat-raised-button color="primary" routerLink="/plazas/comprar">Ver plazas en venta</a>
      </div>
    } @else if (spot) {
      <div class="ficha">
        <a mat-button routerLink="/plazas/comprar" class="back-link">← Volver al listado</a>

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
          @if (anuncio) {
            <p class="precio">
              @if (anuncio.visibilidadPrecio === 'PUBLICO' && anuncio.precioVenta != null) {
                {{ formatPrecio(anuncio.precioVenta) }}
              } @else {
                Consultar precio
              }
            </p>
          }
          @if (spot.descripcion) {
            <p>{{ spot.descripcion }}</p>
          }
        </div>
        <mat-divider class="divider" />

        <mat-card class="formulario-card">
          <mat-card-header>
            <mat-card-title>Contactar sobre esta plaza</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            @if (enviado) {
              <div class="exito">
                <span class="material-icons">check_circle</span>
                <p>Tu consulta ha sido enviada. El propietario se pondrá en contacto contigo.</p>
              </div>
            } @else {
              <form [formGroup]="form" (ngSubmit)="enviar()" class="form">
                <mat-form-field appearance="outline">
                  <mat-label>Nombre</mat-label>
                  <input matInput formControlName="nombre" />
                  @if (form.get('nombre')?.invalid && form.get('nombre')?.touched) {
                    <mat-error>El nombre es obligatorio</mat-error>
                  }
                </mat-form-field>

                <mat-form-field appearance="outline">
                  <mat-label>Email</mat-label>
                  <input matInput type="email" formControlName="email" />
                  @if (form.get('email')?.invalid && form.get('email')?.touched) {
                    <mat-error>Introduce un email válido</mat-error>
                  }
                </mat-form-field>

                <mat-form-field appearance="outline">
                  <mat-label>Teléfono</mat-label>
                  <input matInput formControlName="telefono" />
                  @if (form.get('telefono')?.invalid && form.get('telefono')?.touched) {
                    <mat-error>El teléfono es obligatorio</mat-error>
                  }
                </mat-form-field>

                <mat-form-field appearance="outline">
                  <mat-label>Mensaje (opcional)</mat-label>
                  <textarea matInput formControlName="mensaje" rows="3"></textarea>
                </mat-form-field>

                @if (submitError) {
                  <p class="submit-error">Ha ocurrido un error. Inténtalo de nuevo más tarde.</p>
                }

                <button mat-raised-button color="primary" type="submit" [disabled]="enviando">
                  @if (enviando) { Enviando... } @else { Enviar consulta }
                </button>
              </form>
            }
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
    .precio { font-size: 1.4rem; font-weight: 600; color: #2e7d32; }
    .divider { margin: 16px 0; }
    .form { display: flex; flex-direction: column; gap: 8px; }
    .form mat-form-field { width: 100%; }
    .exito { display: flex; align-items: center; gap: 12px; color: #2e7d32; padding: 16px 0; }
    .exito .material-icons { font-size: 36px; }
    .submit-error { color: #c62828; font-size: 0.9rem; }
  `]
})
export class ComprarFichaComponent implements OnInit {
  private readonly spotService = inject(SpotService);
  private readonly parking = inject(ParkingService);
  private readonly route = inject(ActivatedRoute);
  private readonly fb = inject(FormBuilder);
  private readonly title = inject(Title);
  private readonly meta = inject(Meta);

  spot?: Spot;
  anuncio?: AnuncioVenta;
  loading = true;
  error = false;
  enviando = false;
  enviado = false;
  submitError = false;

  form = this.fb.group({
    nombre: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    telefono: ['', Validators.required],
    mensaje: ['']
  });

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id')!;

    forkJoin({
      spot: this.spotService.getSpot(id).pipe(catchError(() => of(null))),
      anuncio: this.spotService.getAnuncioVenta(id).pipe(catchError(() => of(null)))
    }).subscribe(({ spot, anuncio }) => {
      if (!spot || spot.estado !== 'EN_VENTA') {
        this.error = true;
        this.loading = false;
        return;
      }
      this.spot = spot;
      this.anuncio = anuncio ?? undefined;
      this.loading = false;

      const parkingName = this.parking.info?.slug ?? 'PlazaHub';
      this.title.setTitle(`Plaza ${spot.numero} en venta — ${parkingName}`);
      this.meta.updateTag({ property: 'og:title', content: `Plaza ${spot.numero} en venta — ${parkingName}` });
      this.meta.updateTag({ property: 'og:description', content: `Plaza de parking en venta. Planta ${spot.planta}.` });
      const ogImage = spot.fotos?.[0] ?? spot.fotoUrl;
      if (ogImage) {
        this.meta.updateTag({ property: 'og:image', content: ogImage });
      }
    });
  }

  enviar(): void {
    if (this.form.invalid || !this.anuncio) {
      this.form.markAllAsTouched();
      return;
    }

    this.enviando = true;
    this.submitError = false;
    const { nombre, email, telefono, mensaje } = this.form.value;

    this.spotService.enviarContactoInteres(this.anuncio.id, {
      nombre: nombre!,
      email: email!,
      telefono: telefono!,
      mensaje: mensaje ?? undefined
    }).subscribe({
      next: () => { this.enviado = true; this.enviando = false; },
      error: () => { this.submitError = true; this.enviando = false; }
    });
  }

  formatPrecio(precio: number): string {
    return new Intl.NumberFormat('es-ES', { style: 'currency', currency: 'EUR', maximumFractionDigits: 0 })
      .format(precio);
  }
}
