import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatDividerModule } from '@angular/material/divider';
import {
  GaritaService,
  DisponibilidadGaritaDto,
  DiaGaritaDto,
  FranjaGaritaDto,
  VisitaGaritaDto,
} from '../../admin/services/garita.service';

interface DiaCalendario {
  date: Date;
  dateStr: string;
  isToday: boolean;
  isPast: boolean;
  isCurrentMonth: boolean;
  diaGarita: DiaGaritaDto | null;
  habilitado: boolean;
  tieneVisita: boolean;
}

@Component({
  selector: 'app-garita-inquilino',
  standalone: true,
  imports: [
    CommonModule, DatePipe, FormsModule,
    MatButtonModule, MatIconModule, MatCardModule,
    MatProgressSpinnerModule, MatSnackBarModule,
    MatFormFieldModule, MatInputModule, MatTooltipModule, MatDividerModule,
  ],
  template: `
    <div class="section">
      <h1 class="page-title">Visitas a garita</h1>
      <p class="page-sub">Selecciona el día y franja en que planeas pasar a dejar el pago.</p>

      @if (cargando()) {
        <div class="loading"><mat-spinner diameter="40" /></div>
      } @else {

        <!-- Calendario -->
        <mat-card class="cal-card">
          <mat-card-content>
            <div class="cal-nav">
              <button mat-icon-button (click)="mesPrevio()"><mat-icon>chevron_left</mat-icon></button>
              <span class="mes-label">{{ mesLabel() }}</span>
              <button mat-icon-button (click)="mesSiguiente()"><mat-icon>chevron_right</mat-icon></button>
            </div>

            <div class="leyenda">
              <span class="ley-item"><span class="dot verde"></span> Disponible</span>
              <span class="ley-item"><span class="dot gris"></span> Sin disponibilidad</span>
              <span class="ley-item"><span class="dot azul"></span> Tu visita</span>
              <span class="ley-item"><span class="dot oscuro"></span> Fuera de límite</span>
            </div>

            <div class="cal-grid">
              @for (d of diasSemana; track d) {
                <div class="cal-hdr">{{ d }}</div>
              }
              @for (day of calendarDays(); track day.dateStr) {
                <div class="cal-cell"
                     [class.other-month]="!day.isCurrentMonth"
                     [class.today]="day.isToday"
                     [class.past]="day.isPast"
                     [class.disponible]="day.diaGarita && day.habilitado && !day.isPast"
                     [class.fuera-limite]="day.diaGarita && !day.habilitado && !day.isPast"
                     [class.con-visita]="day.tieneVisita"
                     [class.selected]="diaSeleccionado()?.dateStr === day.dateStr"
                     [matTooltip]="tooltipDia(day)"
                     (click)="seleccionarDia(day)">
                  {{ day.date.getDate() }}
                  @if (day.tieneVisita) { <span class="visita-dot"></span> }
                </div>
              }
            </div>
          </mat-card-content>
        </mat-card>

        <!-- Panel de franjas -->
        @if (diaSeleccionado()) {
          <mat-card class="franjas-card">
            <mat-card-content>
              <h3 class="franjas-title">{{ diaSeleccionado()!.date | date:'EEEE d MMMM':'':'es' }}</h3>

              @if (!diaSeleccionado()!.diaGarita) {
                <p class="muted">No hay disponibilidad en garita para este día.</p>
              } @else if (!diaSeleccionado()!.habilitado) {
                <p class="muted">Este día supera el límite de antelación permitido ({{ disponibilidad()?.maxDiasAntelacion }} días).</p>
              } @else {
                <p class="franjas-hint">Selecciona la franja en que planeas pasar:</p>
                <div class="franjas-list">
                  @for (f of diaSeleccionado()!.diaGarita!.franjas; track f.id) {
                    @if (!visitaExistente(f.id)) {
                      <button mat-stroked-button class="franja-btn"
                              [class.selected]="franjaSeleccionada()?.id === f.id"
                              (click)="franjaSeleccionada.set(f)">
                        <mat-icon>schedule</mat-icon>
                        {{ f.horaInicio }} – {{ f.horaFin }}
                      </button>
                    } @else {
                      <div class="franja-marcada">
                        <mat-icon>check_circle</mat-icon>
                        {{ f.horaInicio }} – {{ f.horaFin }}
                        <span class="ya-marcada">Ya marcada</span>
                        <button mat-button color="warn" (click)="cancelarVisitaFranja(f.id)">Cancelar</button>
                      </div>
                    }
                  }
                </div>

                @if (franjaSeleccionada()) {
                  <mat-divider class="divider" />
                  <mat-form-field appearance="outline" class="nota-field">
                    <mat-label>Nota opcional (ej: número de plaza)</mat-label>
                    <textarea matInput [(ngModel)]="nota" rows="2"></textarea>
                  </mat-form-field>
                  <div class="confirmar-actions">
                    <button mat-button (click)="franjaSeleccionada.set(null)">Cancelar</button>
                    <button mat-raised-button color="primary" [disabled]="marcando()"
                            (click)="marcarVisita()">
                      @if (marcando()) { <mat-spinner diameter="18" /> }
                      @else { Confirmar visita }
                    </button>
                  </div>
                }
              }
            </mat-card-content>
          </mat-card>
        }

        <!-- Mis visitas -->
        @if (misVisitas().length > 0) {
          <h2 class="section-title">Mis visitas</h2>
          <div class="visitas-list">
            @for (v of misVisitas(); track v.id) {
              <div class="visita-row" [class.cancelada]="v.estado === 'CANCELADA'">
                <mat-icon [class.verde]="v.estado === 'PROGRAMADA'">
                  {{ v.estado === 'PROGRAMADA' ? 'event' : 'event_busy' }}
                </mat-icon>
                <div class="visita-info">
                  <span class="visita-fecha">{{ v.fecha | date:'EEE d MMM':'':'es' }} · {{ v.horaInicio }}–{{ v.horaFin }}</span>
                  @if (v.nota) { <span class="visita-nota">{{ v.nota }}</span> }
                </div>
                <span class="visita-estado-badge" [class.cancelada]="v.estado === 'CANCELADA'">{{ v.estado }}</span>
                @if (v.estado === 'PROGRAMADA' && !esPasada(v.fecha)) {
                  <button mat-icon-button color="warn" (click)="cancelarVisita(v.id)"
                          matTooltip="Cancelar visita">
                    <mat-icon>close</mat-icon>
                  </button>
                }
              </div>
            }
          </div>
        }
      }
    </div>
  `,
  styles: [`
    .page-title { font-size: 1.5rem; font-weight: 700; margin: 0 0 4px; }
    .page-sub { color: var(--ph-gray-500); font-size: 0.9rem; margin: 0 0 var(--ph-space-5); }
    .loading { display: flex; justify-content: center; padding: var(--ph-space-10); }

    .cal-card { margin-bottom: var(--ph-space-4); }
    .cal-nav { display: flex; align-items: center; justify-content: space-between; margin-bottom: var(--ph-space-2); }
    .mes-label { font-weight: 600; text-transform: capitalize; }

    .leyenda { display: flex; gap: var(--ph-space-4); flex-wrap: wrap; font-size: 0.75rem; color: var(--ph-gray-600); margin-bottom: var(--ph-space-3); }
    .ley-item { display: flex; align-items: center; gap: 4px; }
    .dot { width: 10px; height: 10px; border-radius: 50%; display: inline-block; }
    .dot.verde { background: #10b981; }
    .dot.gris { background: var(--ph-gray-200); }
    .dot.azul { background: #3b82f6; }
    .dot.oscuro { background: var(--ph-gray-400); }

    .cal-grid { display: grid; grid-template-columns: repeat(7, 1fr); gap: 3px; }
    .cal-hdr { text-align: center; font-size: 0.72rem; font-weight: 600; color: var(--ph-gray-500); padding: 4px 0; text-transform: uppercase; }
    .cal-cell {
      position: relative; aspect-ratio: 1; border-radius: 6px;
      display: flex; align-items: center; justify-content: center;
      font-size: 0.85rem; cursor: default; border: 2px solid transparent;
      background: var(--ph-gray-50); color: var(--ph-gray-400);
      &.other-month { opacity: 0.2; }
      &.past { opacity: 0.4; }
      &.disponible { background: #d1fae5; color: #065f46; cursor: pointer; &:hover { border-color: #10b981; } }
      &.fuera-limite { background: var(--ph-gray-200); color: var(--ph-gray-500); cursor: not-allowed; }
      &.con-visita { border-color: #3b82f6; }
      &.selected { border-color: var(--ph-primary); box-shadow: 0 0 0 2px var(--ph-primary-light); }
      &.today { font-weight: 700; }
    }
    .visita-dot { position: absolute; bottom: 3px; width: 5px; height: 5px; border-radius: 50%; background: #3b82f6; }

    .franjas-card { margin-bottom: var(--ph-space-4); }
    .franjas-title { font-size: 1rem; font-weight: 600; margin: 0 0 var(--ph-space-3); text-transform: capitalize; }
    .franjas-hint { font-size: 0.875rem; color: var(--ph-gray-600); margin: 0 0 var(--ph-space-3); }
    .muted { color: var(--ph-gray-500); font-size: 0.875rem; }

    .franjas-list { display: flex; flex-direction: column; gap: var(--ph-space-2); margin-bottom: var(--ph-space-3); }
    .franja-btn { justify-content: flex-start; gap: var(--ph-space-2); &.selected { border-color: var(--ph-primary); color: var(--ph-primary); } }
    .franja-marcada { display: flex; align-items: center; gap: var(--ph-space-2); font-size: 0.875rem; padding: 8px 12px; background: #d1fae5; border-radius: var(--ph-radius-sm); mat-icon { color: #10b981; } }
    .ya-marcada { font-size: 0.75rem; color: #065f46; font-weight: 600; margin-left: 4px; flex: 1; }

    .divider { margin: var(--ph-space-3) 0; }
    .nota-field { width: 100%; }
    .confirmar-actions { display: flex; justify-content: flex-end; gap: var(--ph-space-2); margin-top: var(--ph-space-2); }

    .section-title { font-size: 1.1rem; font-weight: 600; margin: var(--ph-space-5) 0 var(--ph-space-3); }
    .visitas-list { display: flex; flex-direction: column; gap: var(--ph-space-2); }
    .visita-row { display: flex; align-items: center; gap: var(--ph-space-3); padding: var(--ph-space-3); background: white; border: 1px solid var(--ph-gray-200); border-radius: var(--ph-radius-md); &.cancelada { opacity: 0.6; } }
    .verde { color: #10b981; }
    .visita-info { flex: 1; display: flex; flex-direction: column; }
    .visita-fecha { font-weight: 600; font-size: 0.875rem; text-transform: capitalize; }
    .visita-nota { font-size: 0.8rem; color: var(--ph-gray-500); font-style: italic; }
    .visita-estado-badge { font-size: 0.72rem; font-weight: 700; padding: 2px 8px; border-radius: 999px; background: #d1fae5; color: #065f46; &.cancelada { background: var(--ph-gray-100); color: var(--ph-gray-500); } }
  `],
})
export class GaritaInquilinoComponent implements OnInit {
  private readonly garitaService = inject(GaritaService);
  private readonly snack = inject(MatSnackBar);

  readonly diasSemana = ['Lun', 'Mar', 'Mié', 'Jue', 'Vie', 'Sáb', 'Dom'];
  readonly cargando = signal(true);
  readonly marcando = signal(false);
  readonly disponibilidad = signal<DisponibilidadGaritaDto | null>(null);
  readonly misVisitas = signal<VisitaGaritaDto[]>([]);
  readonly diaSeleccionado = signal<DiaCalendario | null>(null);
  readonly franjaSeleccionada = signal<FranjaGaritaDto | null>(null);
  readonly calendarDays = signal<DiaCalendario[]>([]);
  nota = '';

  private mesActual = new Date();

  mesLabel(): string {
    return this.mesActual.toLocaleDateString('es', { month: 'long', year: 'numeric' });
  }

  ngOnInit() { this.cargar(); }

  cargar() {
    this.cargando.set(true);
    this.garitaService.getDisponibilidad().subscribe(d => {
      this.disponibilidad.set(d);
      this.garitaService.getMisVisitas().subscribe(v => {
        this.misVisitas.set(v);
        this.generarCalendario();
        this.cargando.set(false);
      });
    });
  }

  mesPrevio() { this.mesActual = new Date(this.mesActual.getFullYear(), this.mesActual.getMonth() - 1, 1); this.generarCalendario(); }
  mesSiguiente() { this.mesActual = new Date(this.mesActual.getFullYear(), this.mesActual.getMonth() + 1, 1); this.generarCalendario(); }

  private generarCalendario() {
    const hoy = new Date(); hoy.setHours(0, 0, 0, 0);
    const year = this.mesActual.getFullYear();
    const month = this.mesActual.getMonth();
    const primerDia = new Date(year, month, 1);
    const ultimoDia = new Date(year, month + 1, 0);

    let startDow = primerDia.getDay() - 1;
    if (startDow < 0) startDow = 6;

    const days: DiaCalendario[] = [];
    for (let i = startDow; i > 0; i--)
      days.push(this.buildDay(new Date(year, month, 1 - i), hoy, false));
    for (let d = 1; d <= ultimoDia.getDate(); d++)
      days.push(this.buildDay(new Date(year, month, d), hoy, true));
    const rem = 7 - (days.length % 7);
    if (rem < 7)
      for (let i = 1; i <= rem; i++)
        days.push(this.buildDay(new Date(year, month + 1, i), hoy, false));

    this.calendarDays.set(days);
  }

  private buildDay(date: Date, hoy: Date, isCurrentMonth: boolean): DiaCalendario {
    const dateStr = date.toISOString().split('T')[0];
    const dias = this.disponibilidad()?.dias ?? [];
    const diaGarita = dias.find(d => d.fecha === dateStr) ?? null;
    const tieneVisita = this.misVisitas().some(v =>
      v.fecha === dateStr && v.estado === 'PROGRAMADA');
    return { date, dateStr, isCurrentMonth, isToday: date.getTime() === hoy.getTime(), isPast: date < hoy, diaGarita, habilitado: diaGarita?.habilitado ?? false, tieneVisita };
  }

  seleccionarDia(day: DiaCalendario) {
    if (!day.isCurrentMonth || day.isPast) return;
    this.diaSeleccionado.set(day);
    this.franjaSeleccionada.set(null);
    this.nota = '';
  }

  tooltipDia(day: DiaCalendario): string {
    if (!day.diaGarita) return 'Sin disponibilidad';
    if (!day.habilitado) return `Fuera del límite de ${this.disponibilidad()?.maxDiasAntelacion} días`;
    return 'Disponible';
  }

  visitaExistente(franjaId: string): boolean {
    return this.misVisitas().some(v => v.franjaGaritaId === franjaId && v.estado === 'PROGRAMADA');
  }

  esPasada(fecha: string): boolean {
    return new Date(fecha) < new Date();
  }

  marcarVisita() {
    const franja = this.franjaSeleccionada();
    if (!franja) return;
    this.marcando.set(true);
    this.garitaService.marcarVisita({ franjaGaritaId: franja.id, nota: this.nota || undefined }).subscribe({
      next: () => {
        this.snack.open('Visita registrada. El gestor ha sido notificado.', 'OK', { duration: 3000 });
        this.franjaSeleccionada.set(null);
        this.nota = '';
        this.marcando.set(false);
        this.cargar();
      },
      error: (err) => {
        this.marcando.set(false);
        const msg = err?.error?.error ?? 'Error al registrar la visita';
        this.snack.open(msg, 'OK', { duration: 4000 });
      },
    });
  }

  cancelarVisita(id: string) {
    this.garitaService.cancelarVisita(id).subscribe({
      next: () => { this.snack.open('Visita cancelada', 'OK', { duration: 2000 }); this.cargar(); },
      error: () => this.snack.open('Error al cancelar', 'OK', { duration: 4000 }),
    });
  }

  cancelarVisitaFranja(franjaId: string) {
    const visita = this.misVisitas().find(v => v.franjaGaritaId === franjaId && v.estado === 'PROGRAMADA');
    if (visita) this.cancelarVisita(visita.id);
  }
}
