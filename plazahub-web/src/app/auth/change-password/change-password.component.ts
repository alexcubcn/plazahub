import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, AbstractControl } from '@angular/forms';
import { Location } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

@Component({
  selector: 'app-change-password',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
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
          <button mat-icon-button (click)="goBack()" class="back-btn">
            <mat-icon>arrow_back</mat-icon>
          </button>
          <div>
            <h2>Cambiar contraseña</h2>
            <p class="subtitle">Introduce tu contraseña actual y la nueva.</p>
          </div>
        </div>

        @if (success()) {
          <div class="success-state">
            <mat-icon color="primary">check_circle</mat-icon>
            <p>Contraseña actualizada correctamente.</p>
            <button mat-flat-button color="primary" (click)="goBack()">Volver</button>
          </div>
        } @else {
          <form [formGroup]="form" (ngSubmit)="onSubmit()" novalidate>
            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Contraseña actual</mat-label>
              <input matInput [type]="showCurrent ? 'text' : 'password'"
                     formControlName="currentPassword" autocomplete="current-password" />
              <button mat-icon-button matSuffix type="button" (click)="showCurrent = !showCurrent">
                <mat-icon>{{ showCurrent ? 'visibility_off' : 'visibility' }}</mat-icon>
              </button>
              <mat-error>La contraseña actual es obligatoria.</mat-error>
            </mat-form-field>

            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Nueva contraseña</mat-label>
              <input matInput [type]="showNew ? 'text' : 'password'"
                     formControlName="newPassword" autocomplete="new-password" />
              <button mat-icon-button matSuffix type="button" (click)="showNew = !showNew">
                <mat-icon>{{ showNew ? 'visibility_off' : 'visibility' }}</mat-icon>
              </button>
              <mat-error>Mínimo 8 caracteres, una mayúscula y un número.</mat-error>
            </mat-form-field>

            <mat-form-field appearance="outline" class="full-width">
              <mat-label>Confirmar nueva contraseña</mat-label>
              <input matInput [type]="showNew ? 'text' : 'password'"
                     formControlName="confirmPassword" autocomplete="new-password" />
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
      box-shadow: 0 8px 40px rgba(13,33,55,0.10); width: 100%; max-width: 440px;
    }
    .auth-header {
      display: flex; align-items: flex-start; gap: 8px; margin-bottom: 28px;
    }
    .back-btn { flex-shrink: 0; margin-top: -4px; }
    h2 { color: #0D2137; font-size: 1.3rem; font-weight: 700; margin: 0 0 6px; }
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
    .success-state {
      text-align: center; padding: 16px 0;
      mat-icon { font-size: 48px; width: 48px; height: 48px; }
      p { color: #374151; margin: 12px 0 16px; }
      button { width: 100%; height: 48px; }
    }
  `],
})
export class ChangePasswordComponent {
  private readonly http = inject(HttpClient);
  private readonly location = inject(Location);
  private readonly fb = inject(FormBuilder);

  showCurrent = false;
  showNew = false;
  readonly loading = signal(false);
  readonly success = signal(false);
  readonly errorMessage = signal('');

  readonly form = this.fb.group(
    {
      currentPassword: ['', Validators.required],
      newPassword: ['', [Validators.required, Validators.minLength(8)]],
      confirmPassword: ['', Validators.required],
    },
    { validators: this.passwordsMatch }
  );

  goBack(): void {
    this.location.back();
  }

  onSubmit(): void {
    if (this.form.invalid) return;
    this.loading.set(true);
    this.errorMessage.set('');

    const { currentPassword, newPassword, confirmPassword } = this.form.getRawValue();
    this.http.post('/api/v1/auth/change-password', {
      currentPassword,
      newPassword,
      confirmPassword,
    }).subscribe({
      next: () => {
        this.loading.set(false);
        this.success.set(true);
      },
      error: (err) => {
        this.loading.set(false);
        this.errorMessage.set(err?.error?.error ?? 'Error al cambiar la contraseña.');
      },
    });
  }

  private passwordsMatch(group: AbstractControl) {
    const pwd = group.get('newPassword')?.value;
    const confirm = group.get('confirmPassword')?.value;
    return pwd === confirm ? null : { passwordMismatch: true };
  }
}
