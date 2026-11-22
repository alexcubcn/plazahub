import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { catchError, of } from 'rxjs';
import { Meta, Title } from '@angular/platform-browser';
import { SpotService, Spot } from '../../../core/services/spot.service';
import { ParkingService } from '../../../core/services/parking.service';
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
          <p><strong>Planta:</strong> {{ spot.planta }}</p>
          @if (spot.largoCm && spot.anchoCm) {
            <p><strong>Dimensiones:</strong> {{ spot.largoCm / 100 }}m × {{ spot.anchoCm / 100 }}m</p>
          }
          @if (spot.tiposVehiculo.length) {
            <p><strong>Tipos de vehículo:</strong> {{ spot.tiposVehiculo.join(', ') }}</p>
          }
          <p class="precio">
            @if (spot.visibilidadPrecio === 'PUBLICO' && spot.precioVenta != null) {
              {{ formatPrecio(spot.precioVenta) }}
            } @else {
              Consultar precio
            }
          </p>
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
        <mat-card class="formulario-card">
          <mat-card-header><mat-card-title>Contactar sobre esta plaza</mat-card-title></mat-card-header>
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
                <button mat-raised-button color="primary" type="submit" [disabled]="enviando || !spot.anuncioId">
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
    .ficha { max-width: 720px; margin: 0 auto; }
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
    button[type="submit"] { color: white !important; }
    button[type="submit"]:disabled { color: rgba(255,255,255,0.75) !important; }
    .parking-restrictions { display: inline-flex; align-items: center; gap: 6px; background: #fff8e1; border: 1px solid #ffe082; border-radius: 6px; padding: 6px 12px; font-size: 0.88rem; color: #795548; margin-top: 8px; }
    .restrict-icon { font-size: 1rem; color: #f57c00; }
  `]
})
export class ComprarFichaComponent implements OnInit {
  private readonly spotService = inject(SpotService);
  private readonly parking = inject(ParkingService);
  private readonly route = inject(ActivatedRoute);
  private readonly fb = inject(FormBuilder);
  private readonly title = inject(Title);
  private readonly meta = inject(Meta);

  private readonly cdr = inject(ChangeDetectorRef);

  spot?: Spot;
  loading = true;
  error = false;
  enviando = false;
  enviado = false;
  submitError = false;
  parkingInfo = this.parking.info;

  form = this.fb.group({
    nombre: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    telefono: ['', Validators.required],
    mensaje: ['']
  });

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id')!;
    this.spotService.getSpot(id).pipe(catchError(() => of(null))).subscribe(spot => {
      if (!spot || spot.estado !== 'EN_VENTA') { this.error = true; this.loading = false; this.cdr.detectChanges(); return; }
      this.spot = spot;
      this.loading = false;
      this.cdr.detectChanges();
      const parkingName = this.parking.info?.slug ?? 'Aparkio';
      this.title.setTitle(`Plaza ${spot.numero} en venta — ${parkingName}`);
      this.meta.updateTag({ property: 'og:title', content: `Plaza ${spot.numero} en venta — ${parkingName}` });
      this.meta.updateTag({ property: 'og:description', content: `Plaza de parking en venta. Planta ${spot.planta}.` });
      const ogImage = spot.fotos?.[0] ?? spot.fotoUrl;
      if (ogImage) this.meta.updateTag({ property: 'og:image', content: ogImage });
    });
  }

  enviar(): void {
    if (this.form.invalid || !this.spot?.anuncioId) { this.form.markAllAsTouched(); return; }
    this.enviando = true;
    this.submitError = false;
    const { nombre, email, telefono, mensaje } = this.form.value;
    this.spotService.enviarContactoInteres(this.spot.anuncioId, {
      nombre: nombre!, email: email!, telefono: telefono!, mensaje: mensaje ?? undefined
    }).subscribe({
      next: () => { this.enviado = true; this.enviando = false; this.cdr.detectChanges(); },
      error: () => { this.submitError = true; this.enviando = false; this.cdr.detectChanges(); }
    });
  }

  formatPrecio(precio: number): string {
    return new Intl.NumberFormat('es-ES', { style: 'currency', currency: 'EUR', maximumFractionDigits: 0 }).format(precio);
  }
}
