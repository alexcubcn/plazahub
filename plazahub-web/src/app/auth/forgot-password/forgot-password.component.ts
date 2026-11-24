import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

@Component({
  selector: 'app-forgot-password',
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
          <h2>¿Olvidaste tu contraseña?</h2>
          <p class="subtitle">Introduce tu email y te enviaremos un enlace para restablecerla.</p>
        </div>

        @if (sent()) {
          <div class="success-state">
            <mat-icon color="primary">mark_email_read</mat-icon>
            <p>Si el email existe en el sistema, recibirás un enlace en breve.</p>
            <p class="hint">Revisa también tu carpeta de spam.</p>
            <a routerLink="/auth/login" mat-button color="primary">Volver al inicio de sesión</a>
          </div>
        } @else {
          <form [formGroup]="form" (ngSubmit)="onSubmit()" novalidate>
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Correo electrónico</mat-label>
              <mat-icon matPrefix>mail_outline</mat-icon>
              <input matInput type="email" formControlName="email"
                     autocomplete="email" placeholder="tu@email.com" />
              <mat-error>Introduce un correo válido.</mat-error>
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
                Enviar enlace
              }
            </button>
          </form>

          <div class="back-link">
            <a routerLink="/auth/login">
              <mat-icon>arrow_back</mat-icon>
              Volver al inicio de sesión
            </a>
          </div>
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
    .subtitle { color: #6B7280; font-size: 0.875rem; margin: 0; line-height: 1.5; }
    form { display: flex; flex-direction: column; gap: 8px; }
    .full-width { width: 100%; }
    .error-banner {
      display: flex; align-items: center; gap: 8px;
      padding: 10px 14px; background: #FEF2F2;
      border: 1px solid #FECACA; border-radius: 8px;
      color: #DC2626; font-size: 0.875rem;
      mat-icon { font-size: 18px; width: 18px; height: 18px; flex-shrink: 0; }
    }
    .submit-btn { width: 100%; height: 48px; font-size: 1rem; font-weight: 700; border-radius: 12px !important; }
    .back-link {
      margin-top: 20px; text-align: center;
      a {
        display: inline-flex; align-items: center; gap: 6px;
        color: #6B7280; text-decoration: none; font-size: 0.875rem;
        mat-icon { font-size: 16px; width: 16px; height: 16px; }
        &:hover { color: #1E5FAD; }
      }
    }
    .success-state {
      text-align: center; padding: 16px 0;
      mat-icon { font-size: 48px; width: 48px; height: 48px; }
      p { color: #374151; margin: 12px 0 4px; }
      .hint { color: #9CA3AF; font-size: 0.8rem; }
    }
  `],
})
export class ForgotPasswordComponent {
  private readonly http = inject(HttpClient);
  private readonly fb = inject(FormBuilder);

  readonly form = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
  });

  readonly loading = signal(false);
  readonly sent = signal(false);
  readonly errorMessage = signal('');

  onSubmit(): void {
    if (this.form.invalid) return;
    this.loading.set(true);
    this.errorMessage.set('');

    this.http.post('/api/v1/auth/forgot-password', {
      email: this.form.getRawValue().email,
    }).subscribe({
      next: () => {
        this.loading.set(false);
        this.sent.set(true);
      },
      error: () => {
        this.loading.set(false);
        this.sent.set(true); // show generic message even on unexpected errors
      },
    });
  }
}
