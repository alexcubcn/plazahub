import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, AbstractControl } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

@Component({
  selector: 'app-reset-password',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatIconModule,
    MatProgressSpinnerModule,
  ],
  template: `
    <div class="auth-container">
      <div class="auth-card">
        <div class="auth-header">
          <h1>Aparkio</h1>
          <h2>Nueva contraseña</h2>
          <p class="subtitle">Elige una contraseña segura para tu cuenta.</p>
        </div>

        @if (!token) {
          <div class="error-state">
            <mat-icon color="warn">error_outline</mat-icon>
            <p>El enlace no es válido. Solicita uno nuevo.</p>
            <a routerLink="/auth/forgot-password" mat-button color="primary">Solicitar enlace</a>
          </div>
        } @else if (success()) {
          <div class="success-state">
            <mat-icon color="primary">check_circle</mat-icon>
            <p>Contraseña actualizada correctamente. Ya puedes iniciar sesión.</p>
            <a routerLink="/auth/login" mat-flat-button color="primary" class="login-btn">
              Ir al inicio de sesión
            </a>
          </div>
        } @else {
          <form [formGroup]="form" (ngSubmit)="onSubmit()" novalidate>
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Nueva contraseña</mat-label>
              <input matInput [type]="showPwd ? 'text' : 'password'" formControlName="newPassword" />
              <button mat-icon-button matSuffix type="button" (click)="showPwd = !showPwd">
                <mat-icon>{{ showPwd ? 'visibility_off' : 'visibility' }}</mat-icon>
              </button>
              <mat-error>Mínimo 8 caracteres, una mayúscula y un número.</mat-error>
            </mat-form-field>

            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Confirmar contraseña</mat-label>
              <input matInput [type]="showPwd ? 'text' : 'password'" formControlName="confirmPassword" />
              <mat-error>Las contraseñas no coinciden.</mat-error>
            </mat-form-field>

            @if (errorMessage()) {
              <div class="error-banner">
                <mat-icon>error_outline</mat-icon>
                {{ errorMessage() }}
              </div>
            }

            <button mat-flat-button color="primary" type="submit" class="submit-btn"
                    [disabled]="form.invalid || loading()">
              @if (loading()) {
                <mat-spinner diameter="20" />
              } @else {
                Cambiar contraseña
              }
            </button>
          </form>
        }
      </div>
    </div>
  `,
  styles: [`
    .auth-container {
      display: flex; align-items: center; justify-content: center;
      min-height: 100vh; background: #F8FAFC;
    }
    .auth-card {
      background: white; padding: 44px 40px; border-radius: 20px;
      box-shadow: 0 8px 40px rgba(13,33,55,0.10); width: 100%; max-width: 420px;
    }
    .auth-header { margin-bottom: 28px; }
    h1 { color: #1E3A5F; margin: 0 0 4px; font-size: 1.5rem; font-weight: 800; }
    h2 { color: #0D2137; font-size: 1.3rem; font-weight: 700; margin: 0 0 8px; }
    .subtitle { color: #6B7280; font-size: 0.875rem; margin: 0; }
    form { display: flex; flex-direction: column; gap: 8px; }
    .full-width { width: 100%; }
    .error-banner {
      display: flex; align-items: center; gap: 8px;
      padding: 10px 14px; background: #FEF2F2;
      border: 1px solid #FECACA; border-radius: 8px;
      color: #DC2626; font-size: 0.875rem;
      mat-icon { font-size: 18px; width: 18px; height: 18px; flex-shrink: 0; }
    }
    .submit-btn { width: 100%; height: 48px; font-size: 1rem; font-weight: 700; border-radius: 12px !important; margin-top: 4px; }
    .login-btn { margin-top: 16px; width: 100%; height: 48px; }
    .success-state, .error-state {
      text-align: center; padding: 16px 0;
      mat-icon { font-size: 48px; width: 48px; height: 48px; }
      p { color: #374151; margin: 12px 0 16px; }
    }
  `],
})
export class ResetPasswordComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly route = inject(ActivatedRoute);
  private readonly fb = inject(FormBuilder);

  token = '';
  showPwd = false;
  readonly loading = signal(false);
  readonly success = signal(false);
  readonly errorMessage = signal('');

  readonly form = this.fb.group(
    {
      newPassword: ['', [Validators.required, Validators.minLength(8)]],
      confirmPassword: ['', Validators.required],
    },
    { validators: this.passwordsMatch }
  );

  ngOnInit(): void {
    this.token = this.route.snapshot.queryParamMap.get('token') ?? '';
  }

  onSubmit(): void {
    if (this.form.invalid) return;
    this.loading.set(true);
    this.errorMessage.set('');

    const { newPassword, confirmPassword } = this.form.getRawValue();
    this.http.post('/api/v1/auth/reset-password', {
      token: this.token,
      newPassword,
      confirmPassword,
    }).subscribe({
      next: () => {
        this.loading.set(false);
        this.success.set(true);
      },
      error: (err) => {
        this.loading.set(false);
        this.errorMessage.set(err?.error?.error ?? 'El enlace ha expirado o no es válido.');
      },
    });
  }

  private passwordsMatch(group: AbstractControl) {
    const pwd = group.get('newPassword')?.value;
    const confirm = group.get('confirmPassword')?.value;
    return pwd === confirm ? null : { passwordMismatch: true };
  }
}
