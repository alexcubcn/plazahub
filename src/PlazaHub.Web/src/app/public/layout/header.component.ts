import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { TitleCasePipe } from '@angular/common';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { ParkingService } from '../../core/parking.service';
import { FeatureService } from '../../core/feature.service';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, TitleCasePipe, MatToolbarModule, MatButtonModule],
  template: `
    <mat-toolbar color="primary">
      <span class="brand" routerLink="/plazas/alquiler">
        {{ parking.info?.slug | titlecase }}
      </span>
      <span class="spacer"></span>
      <a mat-button routerLink="/plazas/alquiler" routerLinkActive="active-link">Alquiler</a>
      <a mat-button routerLink="/plazas/comprar" routerLinkActive="active-link">Comprar</a>
      @if (feature.isActive('FLEX')) {
        <a mat-button routerLink="/aparcar-ahora" routerLinkActive="active-link">Aparcar ahora</a>
      }
    </mat-toolbar>
  `,
  styles: [`
    .brand { font-weight: 600; cursor: pointer; font-size: 1.1rem; }
    .spacer { flex: 1 1 auto; }
    .active-link { background: rgba(255,255,255,0.15); border-radius: 4px; }
  `]
})
export class HeaderComponent {
  readonly parking = inject(ParkingService);
  readonly feature = inject(FeatureService);
}
