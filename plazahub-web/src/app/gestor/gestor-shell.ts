import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { BreakpointObserver, Breakpoints } from '@angular/cdk/layout';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { AuthService } from '../core/services/auth.service';
import { FeatureService } from '../core/services/feature.service';
import { GestorService } from './services/gestor.service';

interface NavItem {
  label: string;
  icon: string;
  route: string;
}

@Component({
  selector: 'app-gestor-shell',
  standalone: true,
  imports: [
    CommonModule,
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    MatSidenavModule,
    MatToolbarModule,
    MatListModule,
    MatIconModule,
    MatButtonModule,
  ],
  template: `
    <mat-sidenav-container class="portal-container">
      <mat-sidenav
        #sidenav
        [mode]="sidenavMode()"
        [opened]="sidenavOpen()"
        class="portal-sidenav">

        <div class="sidenav-header">
          <mat-icon class="sidenav-logo">manage_accounts</mat-icon>
          <span class="sidenav-title">Portal Gestor</span>
        </div>

        <mat-nav-list>
          @for (item of navItems; track item.route) {
            <a mat-list-item
               [routerLink]="item.route"
               routerLinkActive="nav-active"
               (click)="closeSidenavOnMobile()">
              <mat-icon matListItemIcon>{{ item.icon }}</mat-icon>
              <span matListItemTitle>{{ item.label }}</span>
            </a>
          }
          @if (featureService.isActive('FLEX')) {
            <a mat-list-item
               routerLink="flex"
               routerLinkActive="nav-active"
               (click)="closeSidenavOnMobile()">
              <mat-icon matListItemIcon>local_parking</mat-icon>
              <span matListItemTitle>Parking Flex</span>
            </a>
          }
        </mat-nav-list>

        <div class="sidenav-footer">
          <a mat-button routerLink="/auth/change-password" class="change-pwd-btn">
            <mat-icon>lock</mat-icon> Cambiar contraseña
          </a>
          <button mat-button (click)="logout()" class="logout-btn">
            <mat-icon>logout</mat-icon> Cerrar sesión
          </button>
        </div>
      </mat-sidenav>

      <mat-sidenav-content class="portal-content">
        <mat-toolbar class="portal-toolbar" color="primary">
          <button mat-icon-button (click)="sidenav.toggle()">
            <mat-icon>menu</mat-icon>
          </button>
          <span class="toolbar-title">Aparkio — Gestor</span>
        </mat-toolbar>

        <div class="page-wrapper">
          <router-outlet />
        </div>
      </mat-sidenav-content>
    </mat-sidenav-container>
  `,
  styles: [`
    .portal-container { height: 100vh; }

    .portal-sidenav {
      width: 240px;
      background: var(--ph-surface);
      border-right: 1px solid var(--ph-gray-200);
    }

    .sidenav-header {
      display: flex;
      align-items: center;
      gap: var(--ph-space-2);
      padding: var(--ph-space-4) var(--ph-space-4);
      border-bottom: 1px solid var(--ph-gray-200);
    }

    .sidenav-logo { color: var(--ph-primary); }
    .sidenav-title { font-weight: 700; font-size: 1rem; color: var(--ph-text-primary); }

    .nav-active {
      background: color-mix(in srgb, var(--ph-primary) 10%, white) !important;
      color: var(--ph-primary) !important;
      position: relative;
    }
    .nav-active::after {
      content: '';
      position: absolute; left: 0; top: 50%;
      transform: translateY(-50%) scaleY(1);
      width: 3px; height: 70%;
      background: var(--ph-primary);
      border-radius: 0 2px 2px 0;
      animation: ph-nav-bar 150ms var(--ph-easing-out);
    }
    @keyframes ph-nav-bar {
      from { transform: translateY(-50%) scaleY(0); }
      to   { transform: translateY(-50%) scaleY(1); }
    }

    .sidenav-footer {
      position: absolute;
      bottom: 0;
      width: 100%;
      padding: var(--ph-space-3);
      border-top: 1px solid var(--ph-gray-200);
    }

    .change-pwd-btn, .logout-btn { width: 100%; color: var(--ph-gray-600); }

    .portal-toolbar {
      position: sticky;
      top: 0;
      z-index: 100;
    }

    .toolbar-title { font-size: 1rem; font-weight: 600; }

    .page-wrapper {
      padding: var(--ph-space-6);
      max-width: 1200px;
    }
  `],
})
export class GestorShellComponent implements OnInit {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly breakpoints = inject(BreakpointObserver);
  readonly featureService = inject(FeatureService);
  readonly gestorService = inject(GestorService);

  readonly sidenavMode = signal<'side' | 'over'>('side');
  readonly sidenavOpen = signal(true);

  readonly navItems: NavItem[] = [
    { label: 'Dashboard',           icon: 'dashboard',      route: 'dashboard'   },
    { label: 'Turno',               icon: 'schedule',       route: 'turno'       },
    { label: 'Historial de turnos', icon: 'history',        route: 'turnos'      },
    { label: 'Plazas delegadas',    icon: 'local_parking',  route: 'plazas'      },
    { label: 'Cobros en garita',    icon: 'payments',       route: 'cobros'      },
    { label: 'Solicitudes',         icon: 'assignment',     route: 'solicitudes' },
    { label: 'Incidencias',         icon: 'report_problem', route: 'incidencias' },
    { label: 'Garita',              icon: 'meeting_room',      route: 'garita'      },
    { label: 'Comunicados',         icon: 'campaign',       route: 'comunicados' },
  ];

  constructor() {
    this.breakpoints.observe([Breakpoints.Handset])
      .subscribe(result => {
        if (result.matches) {
          this.sidenavMode.set('over');
          this.sidenavOpen.set(false);
        } else {
          this.sidenavMode.set('side');
          this.sidenavOpen.set(true);
        }
      });
  }

  ngOnInit(): void {
    this.gestorService.cargarTurnoActivo();
  }

  closeSidenavOnMobile(): void {
    if (this.sidenavMode() === 'over') this.sidenavOpen.set(false);
  }

  logout(): void {
    this.auth.logout().subscribe();
  }
}
