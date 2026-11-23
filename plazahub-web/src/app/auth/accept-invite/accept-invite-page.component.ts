import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, AbstractControl } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { AuthService } from '../../core/services/auth.service';
import { InvitationDetails, LoginResponse } from '../../core/models/auth.models';

@Component({
  selector: 'app-accept-invite-page',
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
    <div class="invite-container">
      <div class="invite-card">
        <h1>Aparkio</h1>

        @if (loadingValidation()) {
          <div class="centered"><mat-spinner /></div>
        } @else if (validationError()) {
          <div class="error-state">
            <mat-icon color="warn">error_outline</mat-icon>
            <h2>Invitación no válida</h2>
            <p>{{ validationError() }}</p>
          </div>
        } @else if (invitation()) {
          <h2>Completa tu registro</h2>
          <p class="subtitle">Invitado como <strong>{{ invitation()!.rolDestino }}</strong></p>

          <form [formGroup]="form" (ngSubmit)="onSubmit()">
            <mat-form-field appearance="outline">
              <mat-label>Correo electrónico</mat-label>
              <input matInput [value]="invitation()!.emailDestino" readonly />
            </mat-form-field>

            <mat-form-field appearance="outline">
              <mat-label>Nombre completo</mat-label>
              <input matInput formControlName="fullName" />
              <mat-error>El nombre es obligatorio.</mat-error>
            </mat-form-field>

            <mat-form-field appearance="outline">
              <mat-label>Contraseña</mat-label>
              <input matInput [type]="showPwd ? 'text' : 'password'" formControlName="password" />
              <button mat-icon-button matSuffix type="button" (click)="showPwd = !showPwd">
                <mat-icon>{{ showPwd ? 'visibility_off' : 'visibility' }}</mat-icon>
              </button>
              <mat-error>Mínimo 8 caracteres, una mayúscula y un número.</mat-error>
            </mat-form-field>

            <mat-form-field appearance="outline">
              <mat-label>Confirmar contraseña</mat-label>
              <input matInput [type]="showPwd ? 'text' : 'password'" formControlName="confirmPassword" />
              <mat-error>Las contraseñas no coinciden.</mat-error>
            </mat-form-field>

            @if (errorMessage()) {
              <div class="error-message">{{ errorMessage() }}</div>
            }

            <button mat-flat-button color="primary" type="submit"
                    [disabled]="form.invalid || loading()">
              @if (loading()) {
                <mat-spinner diameter="20" />
              } @else {
                Activar mi cuenta
              }
            </button>
          </form>
        }
      </div>
    </div>
  `,
  styles: [`
    .invite-container {
      display: flex; align-items: center; justify-content: center;
      min-height: 100vh; background: #f5f5f5;
    }
    .invite-card {
      background: white; padding: 40px; border-radius: 8px;
      box-shadow: 0 2px 12px rgba(0,0,0,0.1); width: 100%; max-width: 420px;
    }
    h1 { color: #1E3A5F; margin: 0 0 4px; }
    h2 { color: #333; font-size: 20px; margin: 0 0 8px; }
    .subtitle { color: #666; margin: 0 0 20px; }
    form { display: flex; flex-direction: column; gap: 8px; }
    button[type=submit] { margin-top: 8px; height: 44px; }
    .error-message { color: #d32f2f; font-size: 14px; padding: 8px 0; }
    .error-state { text-align: center; padding: 16px 0; }
    .centered { display: flex; justify-content: center; padding: 32px 0; }
  `],
})
export class AcceptInvitePageComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly fb = inject(FormBuilder);

  readonly invitation = signal<InvitationDetails | null>(null);
  readonly loadingValidation = signal(true);
  readonly validationError = signal('');
  readonly loading = signal(false);
  readonly errorMessage = signal('');

  showPwd = false;
  private token = '';

  readonly form = this.fb.group(
    {
      fullName: ['', Validators.required],
      password: ['', [Validators.required, Validators.minLength(8)]],
      confirmPassword: ['', Validators.required],
    },
    { validators: this.passwordsMatch }
  );

  ngOnInit(): void {
    this.token = this.route.snapshot.paramMap.get('token') ?? '';
    this.http
      .get<{ success: boolean; data: InvitationDetails }>(
        `/api/v1/invitations/validate/${this.token}`
      )
      .subscribe({
        next: (res) => {
          this.invitation.set(res.data);
          this.loadingValidation.set(false);
        },
        error: (err) => {
          this.validationError.set(err?.error?.error ?? 'Invitación no válida.');
          this.loadingValidation.set(false);
        },
      });
  }

  onSubmit(): void {
    if (this.form.invalid) return;
    this.loading.set(true);
    this.errorMessage.set('');

    const { fullName, password, confirmPassword } = this.form.getRawValue();
    this.http
      .post<{ success: boolean; data: LoginResponse }>('/api/v1/invitations/accept', {
        token: this.token,
        fullName,
        password,
        confirmPassword,
      })
      .subscribe({
        next: (res) => {
          localStorage.setItem('parkinghub_access_token', res.data.accessToken);
          this.auth.currentUser$.next(res.data.user);
          this.router.navigate([this.auth.getRolePortal()]);
        },
        error: (err) => {
          this.loading.set(false);
          this.errorMessage.set(err?.error?.error ?? 'Error al activar la cuenta.');
        },
      });
  }

  private passwordsMatch(group: AbstractControl) {
    const pwd = group.get('password')?.value;
    const confirm = group.get('confirmPassword')?.value;
    return pwd === confirm ? null : { passwordMismatch: true };
  }
}
