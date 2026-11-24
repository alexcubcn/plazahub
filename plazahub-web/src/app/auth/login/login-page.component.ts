import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-login-page',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatIconModule,
    RouterLink,
  ],
  template: `
    <div class="auth-layout">

      <!-- Panel izquierdo — marca -->
      <div class="brand-panel">
        <div class="brand-content">
          <div class="brand-logo">
            <mat-icon class="logo-icon">local_parking</mat-icon>
          </div>
          <h1 class="brand-name">Aparkio</h1>
          <p class="brand-tagline">Gestión integral de comunidades de aparcamiento</p>

          <ul class="brand-features">
            <li>
              <mat-icon>check_circle</mat-icon>
              <span>Control total de plazas y propietarios</span>
            </li>
            <li>
              <mat-icon>check_circle</mat-icon>
              <span>Gestión de pagos y contratos</span>
            </li>
            <li>
              <mat-icon>check_circle</mat-icon>
              <span>Comunicación con la comunidad</span>
            </li>
          </ul>
        </div>
        <div class="brand-footer">© 2026 Aparkio</div>
      </div>

      <!-- Panel derecho — formulario -->
      <div class="form-panel">
        <div class="form-card">
          <div class="form-header">
            <h2 class="form-title">Bienvenido</h2>
            <p class="form-subtitle">Accede a tu cuenta para continuar</p>
          </div>

          <form [formGroup]="form" (ngSubmit)="onSubmit()" class="login-form" novalidate>

            <div class="field-wrap field-wrap--1">
              <mat-form-field appearance="outline" class="full-width">
                <mat-label>Correo electrónico</mat-label>
                <mat-icon matPrefix>mail_outline</mat-icon>
                <input matInput type="email" formControlName="email"
                       autocomplete="email" placeholder="tu@email.com" />
                <mat-error *ngIf="form.get('email')?.hasError('required')">
                  El correo es obligatorio.
                </mat-error>
                <mat-error *ngIf="form.get('email')?.hasError('email')">
                  Introduce un correo válido.
                </mat-error>
              </mat-form-field>
            </div>

            <div class="field-wrap field-wrap--2">
              <mat-form-field appearance="outline" class="full-width">
                <mat-label>Contraseña</mat-label>
                <mat-icon matPrefix>lock_outline</mat-icon>
                <input matInput [type]="showPassword ? 'text' : 'password'"
                       formControlName="password" autocomplete="current-password" />
                <button mat-icon-button matSuffix type="button"
                        (click)="showPassword = !showPassword" [attr.aria-label]="'Mostrar contraseña'">
                  <mat-icon>{{ showPassword ? 'visibility_off' : 'visibility' }}</mat-icon>
                </button>
                <mat-error *ngIf="form.get('password')?.hasError('required')">
                  La contraseña es obligatoria.
                </mat-error>
              </mat-form-field>
            </div>

            @if (errorMessage()) {
              <div class="error-banner field-wrap--3">
                <mat-icon>error_outline</mat-icon>
                {{ errorMessage() }}
              </div>
            }

            <div class="field-wrap field-wrap--3">
              <button mat-flat-button color="primary" type="submit" class="submit-btn"
                      [disabled]="form.invalid || loading()">
                @if (loading()) {
                  <span class="btn-loading">
                    <span class="spinner"></span>
                    Entrando…
                  </span>
                } @else {
                  <span class="btn-label">
                    Entrar
                    <mat-icon>arrow_forward</mat-icon>
                  </span>
                }
              </button>
            </div>

            <div class="forgot-link">
              <a routerLink="/auth/forgot-password">¿Olvidaste tu contraseña?</a>
            </div>

          </form>

          <div class="back-to-catalog">
            <a routerLink="/plazas/alquiler" class="catalog-link">
              <mat-icon>arrow_back</mat-icon>
              Ver plazas disponibles
            </a>
          </div>
        </div>
      </div>

    </div>
  `,
  styles: [`
    /* ── Layout split-screen ── */
    .auth-layout {
      display: flex;
      min-height: 100vh;
    }

    /* ── Panel izquierdo ── */
    .brand-panel {
      flex: 0 0 42%;
      display: flex;
      flex-direction: column;
      justify-content: space-between;
      padding: 48px 44px;
      position: relative;
      overflow: hidden;
      background:
        linear-gradient(to bottom, rgba(13,33,55,0.72) 0%, rgba(13,33,55,0.80) 100%),
        url('/images/parking-hero.png') right center / cover no-repeat;
      animation: slideInLeft 0.55s cubic-bezier(0.0, 0.0, 0.2, 1) both;
    }

    .brand-content {
      display: flex;
      flex-direction: column;
      gap: 20px;
    }

    .brand-logo {
      width: 56px; height: 56px;
      border-radius: 14px;
      background: rgba(255,255,255,0.12);
      border: 1px solid rgba(255,255,255,0.18);
      display: flex; align-items: center; justify-content: center;
      backdrop-filter: blur(8px);
    }

    .logo-icon {
      font-size: 28px; width: 28px; height: 28px;
      color: #fff;
    }

    .brand-name {
      font-size: 2.2rem;
      font-weight: 800;
      color: #fff;
      margin: 0;
      letter-spacing: -0.03em;
      line-height: 1.1;
    }

    .brand-tagline {
      font-size: 0.95rem;
      color: rgba(255,255,255,0.65);
      margin: 0;
      line-height: 1.5;
      max-width: 280px;
    }

    .brand-features {
      list-style: none;
      padding: 0; margin: 0;
      display: flex; flex-direction: column; gap: 12px;
      margin-top: 8px;
    }

    .brand-features li {
      display: flex;
      align-items: center;
      gap: 10px;
      font-size: 0.875rem;
      color: rgba(255,255,255,0.75);
    }

    .brand-features mat-icon {
      font-size: 18px; width: 18px; height: 18px;
      color: #4A84C8;
      flex-shrink: 0;
    }

    .brand-footer {
      font-size: 0.75rem;
      color: rgba(255,255,255,0.3);
      letter-spacing: 0.02em;
    }

    /* ── Panel derecho ── */
    .form-panel {
      flex: 1;
      display: flex;
      align-items: center;
      justify-content: center;
      background: #F8FAFC;
      padding: 48px 24px;
      animation: fadeInRight 0.6s 0.1s cubic-bezier(0.0, 0.0, 0.2, 1) both;
    }

    .form-card {
      width: 100%;
      max-width: 400px;
      background: #fff;
      border-radius: 20px;
      padding: 44px 40px;
      box-shadow: 0 8px 40px rgba(13,33,55,0.10), 0 2px 8px rgba(13,33,55,0.06);
      animation: cardFloat 0.65s 0.15s cubic-bezier(0.0, 0.0, 0.2, 1) both;
    }

    .form-header {
      margin-bottom: 32px;
    }

    .form-title {
      font-size: 1.6rem;
      font-weight: 700;
      color: #0D2137;
      margin: 0 0 6px;
      letter-spacing: -0.02em;
    }

    .form-subtitle {
      font-size: 0.875rem;
      color: #6B7280;
      margin: 0;
    }

    /* ── Formulario ── */
    .login-form {
      display: flex;
      flex-direction: column;
      gap: 4px;
    }

    .full-width { width: 100%; }

    /* Stagger de entrada por campo */
    .field-wrap {
      animation: fadeInUp 0.5s cubic-bezier(0.0, 0.0, 0.2, 1) both;
    }
    .field-wrap--1 { animation-delay: 0.25s; }
    .field-wrap--2 { animation-delay: 0.35s; }
    .field-wrap--3 { animation-delay: 0.45s; }

    /* Glow en focus de inputs */
    ::ng-deep .login-form .mat-mdc-form-field.mat-focused .mdc-notched-outline__leading,
    ::ng-deep .login-form .mat-mdc-form-field.mat-focused .mdc-notched-outline__notch,
    ::ng-deep .login-form .mat-mdc-form-field.mat-focused .mdc-notched-outline__trailing {
      border-color: #1E5FAD !important;
      border-width: 2px !important;
    }

    ::ng-deep .login-form .mat-mdc-form-field.mat-focused {
      filter: drop-shadow(0 0 6px rgba(30, 95, 173, 0.18));
    }

    /* Prefijos de icono */
    ::ng-deep .login-form .mat-mdc-form-field .mat-mdc-form-field-icon-prefix mat-icon {
      color: #9CA3AF;
      font-size: 20px;
      padding: 0 4px 0 0;
      transition: color 150ms ease;
    }
    ::ng-deep .login-form .mat-mdc-form-field.mat-focused .mat-mdc-form-field-icon-prefix mat-icon {
      color: #1E5FAD;
    }

    /* ── Error banner ── */
    .error-banner {
      display: flex;
      align-items: center;
      gap: 8px;
      padding: 10px 14px;
      background: #FEF2F2;
      border: 1px solid #FECACA;
      border-radius: 10px;
      color: #DC2626;
      font-size: 0.875rem;
      mat-icon { font-size: 18px; width: 18px; height: 18px; flex-shrink: 0; }
    }

    /* ── Botón submit ── */
    .submit-btn {
      width: 100%;
      height: 50px;
      font-size: 1rem;
      font-weight: 700;
      letter-spacing: 0.01em;
      border-radius: 12px !important;
      background: linear-gradient(135deg, #1E5FAD 0%, #0E3D7A 100%) !important;
      box-shadow: 0 4px 14px rgba(30, 95, 173, 0.35) !important;
      transition: transform 150ms ease, box-shadow 150ms ease !important;

      &:not([disabled]):hover {
        transform: translateY(-2px) !important;
        box-shadow: 0 8px 22px rgba(30, 95, 173, 0.45) !important;
      }
      &:not([disabled]):active {
        transform: translateY(0) !important;
      }
    }

    .btn-label {
      display: flex; align-items: center; justify-content: center; gap: 8px;
      mat-icon { font-size: 20px; width: 20px; height: 20px; }
    }

    .btn-loading {
      display: flex; align-items: center; justify-content: center; gap: 10px;
    }

    .spinner {
      width: 18px; height: 18px;
      border: 2px solid rgba(255,255,255,0.3);
      border-top-color: #fff;
      border-radius: 50%;
      animation: spin 0.75s linear infinite;
    }

    /* ── Keyframes ── */
    @keyframes slideInLeft {
      from { transform: translateX(-60px); opacity: 0; }
      to   { transform: translateX(0);     opacity: 1; }
    }

    @keyframes fadeInRight {
      from { transform: translateX(40px); opacity: 0; }
      to   { transform: translateX(0);    opacity: 1; }
    }

    @keyframes cardFloat {
      from { transform: translateY(24px); opacity: 0; }
      to   { transform: translateY(0);    opacity: 1; }
    }

    @keyframes fadeInUp {
      from { transform: translateY(16px); opacity: 0; }
      to   { transform: translateY(0);    opacity: 1; }
    }

    @keyframes spin {
      to { transform: rotate(360deg); }
    }

    /* ── Enlace olvidé contraseña ── */
    .forgot-link {
      text-align: center;
      margin-top: 4px;
      a {
        font-size: 0.8rem;
        color: #6B7280;
        text-decoration: none;
        &:hover { color: #1E5FAD; text-decoration: underline; }
      }
    }

    /* ── Enlace volver al catálogo ── */
    .back-to-catalog {
      margin-top: 24px;
      text-align: center;
    }

    .catalog-link {
      display: inline-flex;
      align-items: center;
      gap: 6px;
      font-size: 0.875rem;
      color: #6B7280;
      text-decoration: none;
      transition: color 150ms ease;

      mat-icon { font-size: 16px; width: 16px; height: 16px; }

      &:hover {
        color: #1E5FAD;
        text-decoration: none;
      }
    }

    /* ── Responsive ── */
    @media (max-width: 768px) {
      .auth-layout { flex-direction: column; }
      .brand-panel {
        flex: 0 0 auto;
        min-height: 180px;
        padding: 32px 28px 24px;
        animation: none;
      }
      .brand-features { display: none; }
      .brand-tagline { display: none; }
      .brand-name { font-size: 1.6rem; }
      .form-panel { animation: none; padding: 32px 16px; }
      .form-card { padding: 32px 24px; border-radius: 16px; }
    }
  `],
})
export class LoginPageComponent implements OnInit {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder);

  readonly form = this.fb.group({
    email:    ['', [Validators.required, Validators.email]],
    password: ['', Validators.required],
  });

  showPassword = false;
  readonly loading  = signal(false);
  readonly errorMessage = signal('');

  ngOnInit(): void {
    if (this.auth.isAuthenticated()) {
      this.router.navigate([this.auth.getRolePortal()]);
    }
  }

  onSubmit(): void {
    if (this.form.invalid) return;
    this.loading.set(true);
    this.errorMessage.set('');

    const { email, password } = this.form.getRawValue();
    this.auth.login(email!, password!).pipe(
      finalize(() => this.loading.set(false))
    ).subscribe({
      next:  () => this.router.navigate([this.auth.getRolePortal()]),
      error: (err) => {
        this.errorMessage.set(err?.error?.error ?? 'Error al iniciar sesión.');
      },
    });
  }
}
