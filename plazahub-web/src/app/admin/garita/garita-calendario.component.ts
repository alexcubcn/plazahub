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
import { lastValueFrom } from 'rxjs';
import {
  GaritaService,
  DiaGaritaDto,
  DisponibilidadGaritaDto,
} from '../services/garita.service';

interface CalendarDay {
  date: Date;
  dateStr: string;
  isToday: boolean;
  isPast: boolean;
  diaGarita: DiaGaritaDto | null;
  isCurrentMonth: boolean;
}

interface FranjaForm {
  horaInicio: string;
  horaFin: string;
}

@Component({
  selector: 'app-garita-calendario-admin',
  standalone: true,
  imports: [
    CommonModule, DatePipe, FormsModule,
    MatButtonModule, MatIconModule, MatCardModule,
    MatProgressSpinnerModule, MatSnackBarModule,
    MatFormFieldModule, MatInputModule, MatTooltipModule,
  ],
  template: `
    <div class="garita-hero">
      <div class="hero-overlay">
        <div class="hero-content">
          <div class="hero-text">
            <div class="hero-eyebrow">
              <mat-icon>meeting_room</mat-icon>
              <span>Administración</span>
            </div>
            <h1 class="hero-title">Garita</h1>
            <p class="hero-sub">Gestión de horarios y disponibilidad de acceso</p>
          </div>
          <button mat-flat-button [color]="modoRango() ? 'warn' : 'primary'" class="hero-btn" (click)="toggleModoRango()">
            <mat-icon>{{ modoRango() ? 'close' : 'date_range' }}</mat-icon>
            {{ modoRango() ? 'Cancelar rango' : 'Seleccionar rango' }}
          </button>
        </div>
      </div>
    </div>

    @if (modoRango()) {
      <div class="rango-hint">
        @if (!rangoInicio()) {
          <mat-icon>touch_app</mat-icon> Haz clic en el <strong>día de inicio</strong> del rango.
        } @else if (!rangoFin()) {
          <mat-icon>touch_app</mat-icon> Ahora selecciona el <strong>día de fin</strong> del rango.
        } @else {
          <mat-icon>check_circle</mat-icon>
          Rango seleccionado: <strong>{{ rangoInicio()!.date | date:'d MMM':'':'es' }}</strong>
          → <strong>{{ rangoFin()!.date | date:'d MMM':'':'es' }}</strong>
          ({{ diasEnRango().length }} días,
           {{ diasNuevosEnRango() }} sin configurar)
        }
      </div>
    }

    @if (cargando()) {
      <div class="spinner-wrap"><mat-spinner diameter="40" /></div>
    } @else {
      <div class="layout">
        <!-- Calendario -->
        <mat-card class="cal-card">
          <mat-card-content>
            <div class="cal-nav">
              <button mat-icon-button (click)="mesPrevio()"><mat-icon>chevron_left</mat-icon></button>
              <span class="mes-label">{{ mesLabel() }}</span>
              <button mat-icon-button (click)="mesSiguiente()"><mat-icon>chevron_right</mat-icon></button>
            </div>

            <div class="cal-grid">
              @for (d of diasSemana; track d) {
                <div class="cal-header-cell">{{ d }}</div>
              }
              @for (day of calendarDays(); track day.dateStr) {
                <div class="cal-cell"
                     [class.other-month]="!day.isCurrentMonth"
                     [class.today]="day.isToday"
                     [class.past]="day.isPast"
                     [class.habilitado]="!!day.diaGarita && !day.isPast"
                     [class.selected]="!modoRango() && diaSeleccionado()?.dateStr === day.dateStr"
                     [class.rango-inicio]="modoRango() && rangoInicio()?.dateStr === day.dateStr"
                     [class.rango-fin]="modoRango() && rangoFin()?.dateStr === day.dateStr"
                     [class.en-rango]="estaEnRango(day)"
                     [matTooltip]="day.diaGarita && !day.isPast ? totalVisitas(day.diaGarita) + ' visitas' : ''"
                     (click)="seleccionarDia(day)">
                  <span class="day-num">{{ day.date.getDate() }}</span>
                  @if (day.diaGarita && !day.isPast) {
                    <span class="visitas-badge">{{ totalVisitas(day.diaGarita) }}</span>
                  }
                </div>
              }
            </div>
          </mat-card-content>
        </mat-card>

        <!-- Panel de edición -->
        <mat-card class="panel-card">
          <!-- Modo rango: panel -->
          @if (modoRango()) {
            @if (!rangoInicio()) {
              <mat-card-content class="panel-empty">
                <mat-icon>date_range</mat-icon>
                <p>Selecciona el día de inicio en el calendario</p>
              </mat-card-content>
            } @else {
              <mat-card-content>
                <h3 class="panel-fecha">Franjas del rango</h3>
                <p class="panel-sub">
                  Se aplicarán a todos los días del rango <strong>sin configurar</strong>.
                </p>

                @for (f of franjasForm(); track $index; let i = $index) {
                  <div class="franja-form-row">
                    <mat-form-field appearance="outline" class="hora-field">
                      <mat-label>Inicio</mat-label>
                      <input matInput type="time" [(ngModel)]="franjasForm()[i].horaInicio" />
                    </mat-form-field>
                    <mat-form-field appearance="outline" class="hora-field">
                      <mat-label>Fin</mat-label>
                      <input matInput type="time" [(ngModel)]="franjasForm()[i].horaFin" />
                    </mat-form-field>
                    <button mat-icon-button color="warn" (click)="eliminarFranjaForm(i)"
                            [disabled]="franjasForm().length === 1">
                      <mat-icon>delete</mat-icon>
                    </button>
                  </div>
                }

                <button mat-stroked-button class="add-franja-btn" (click)="agregarFranjaForm()">
                  <mat-icon>add</mat-icon> Añadir franja
                </button>

                <div class="panel-actions">
                  <button mat-raised-button color="primary"
                          [disabled]="guardando() || !rangoFin() || diasNuevosEnRango() === 0"
                          (click)="guardarRango()">
                    @if (guardando()) { <mat-spinner diameter="18" /> }
                    @else {
                      Aplicar a {{ diasNuevosEnRango() }} día{{ diasNuevosEnRango() !== 1 ? 's' : '' }}
                    }
                  </button>
                </div>
              </mat-card-content>
            }

          <!-- Modo día individual: panel -->
          } @else {
            @if (!diaSeleccionado()) {
              <mat-card-content class="panel-empty">
                <mat-icon>touch_app</mat-icon>
                <p>Selecciona un día para gestionar su disponibilidad</p>
              </mat-card-content>
            } @else {
              <mat-card-content>
                <h3 class="panel-fecha">{{ diaSeleccionado()!.date | date:'EEEE d MMMM yyyy':'':'es' }}</h3>

                @if (diaSeleccionado()!.isPast) {
                  <p class="muted">Día pasado — solo lectura.</p>
                  @if (diaSeleccionado()!.diaGarita) {
                    @for (f of diaSeleccionado()!.diaGarita!.franjas; track f.id) {
                      <div class="franja-row readonly">
                        <mat-icon>schedule</mat-icon>
                        {{ f.horaInicio }} – {{ f.horaFin }}
                        <span class="badge">{{ f.numVisitas }} visitas</span>
                      </div>
                    }
                  } @else {
                    <p class="muted">Sin disponibilidad configurada.</p>
                  }
                } @else {
                  @for (f of franjasForm(); track $index; let i = $index) {
                    <div class="franja-form-row">
                      <mat-form-field appearance="outline" class="hora-field">
                        <mat-label>Inicio</mat-label>
                        <input matInput type="time" [(ngModel)]="franjasForm()[i].horaInicio" />
                      </mat-form-field>
                      <mat-form-field appearance="outline" class="hora-field">
                        <mat-label>Fin</mat-label>
                        <input matInput type="time" [(ngModel)]="franjasForm()[i].horaFin" />
                      </mat-form-field>
                      <button mat-icon-button color="warn" (click)="eliminarFranjaForm(i)"
                              [disabled]="franjasForm().length === 1">
                        <mat-icon>delete</mat-icon>
                      </button>
                    </div>
                  }

                  <button mat-stroked-button class="add-franja-btn" (click)="agregarFranjaForm()">
                    <mat-icon>add</mat-icon> Añadir franja
                  </button>

                  <div class="panel-actions">
                    @if (diaSeleccionado()!.diaGarita) {
                      <button mat-button color="warn" [disabled]="guardando()" (click)="eliminarDia()">
                        Eliminar día
                      </button>
                    }
                    <button mat-raised-button color="primary" [disabled]="guardando()" (click)="guardar()">
                      @if (guardando()) { <mat-spinner diameter="18" /> }
                      @else { {{ diaSeleccionado()!.diaGarita ? 'Actualizar' : 'Guardar disponibilidad' }} }
                    </button>
                  </div>
                }
              </mat-card-content>
            }
          }
        </mat-card>
      </div>
    }
  `,
  styles: [`
    /* ── Hero ── */
    .garita-hero {
      position: relative;
      border-radius: var(--ph-radius-lg);
      overflow: hidden;
      margin-bottom: var(--ph-space-6);
      min-height: 200px;
      background:
        linear-gradient(to right, rgba(13,33,55,0.82) 0%, rgba(13,33,55,0.82) 40%, rgba(13,33,55,0.45) 70%, rgba(13,33,55,0.3) 100%),
        url('/images/parking-hero.png') right center / cover no-repeat;
    }

    .hero-overlay {
      position: absolute; inset: 0;
      background: linear-gradient(to right, rgba(10,25,47,0.55) 0%, transparent 70%);
      display: flex; align-items: flex-end; padding: var(--ph-space-6);
    }

    .hero-content {
      width: 100%;
      display: flex; align-items: flex-end; justify-content: space-between; gap: var(--ph-space-4);
      flex-wrap: wrap;
    }

    .hero-eyebrow {
      display: flex; align-items: center; gap: var(--ph-space-1);
      font-size: 0.75rem; font-weight: 600; letter-spacing: 0.08em;
      text-transform: uppercase; color: rgba(255,255,255,0.65);
      margin-bottom: var(--ph-space-2);
      mat-icon { font-size: 14px; width: 14px; height: 14px; }
    }

    .hero-title {
      font-size: 2rem; font-weight: 800; color: #fff;
      margin: 0 0 var(--ph-space-1); letter-spacing: -0.02em;
      text-shadow: 0 2px 12px rgba(0,0,0,0.4);
    }

    .hero-sub {
      font-size: 0.9rem; color: rgba(255,255,255,0.72);
      margin: 0; font-weight: 400;
    }

    .hero-btn {
      flex-shrink: 0;
      background: rgba(255,255,255,0.15) !important;
      color: #fff !important;
      border: 1px solid rgba(255,255,255,0.3) !important;
      backdrop-filter: blur(8px);
      &:hover { background: rgba(255,255,255,0.25) !important; }
    }

    .spinner-wrap { display: flex; justify-content: center; padding: var(--ph-space-8); }

    .rango-hint {
      display: flex; align-items: center; gap: var(--ph-space-2);
      padding: var(--ph-space-3) var(--ph-space-4);
      background: #eff6ff; border: 1px solid #bfdbfe; border-radius: var(--ph-radius-md);
      font-size: 0.875rem; color: #1e40af; margin-bottom: var(--ph-space-4);
      mat-icon { font-size: 1.2rem; width: 1.2rem; height: 1.2rem; color: #3b82f6; }
    }

    .layout { display: grid; grid-template-columns: 1fr 340px; gap: var(--ph-space-4); align-items: start; }

    .cal-nav { display: flex; align-items: center; justify-content: space-between; margin-bottom: var(--ph-space-3); }
    .mes-label { font-weight: 600; font-size: 1rem; text-transform: capitalize; }

    .cal-grid { display: grid; grid-template-columns: repeat(7, 1fr); gap: 4px; }
    .cal-header-cell { text-align: center; font-size: 0.75rem; font-weight: 600; color: var(--ph-gray-500); padding: 4px 0; text-transform: uppercase; }

    .cal-cell {
      position: relative; aspect-ratio: 1; border-radius: var(--ph-radius-sm);
      display: flex; flex-direction: column; align-items: center; justify-content: center;
      cursor: pointer; border: 2px solid transparent; transition: all 0.12s;
      background: var(--ph-gray-50); user-select: none;
      &:hover:not(.past):not(.other-month) { border-color: var(--ph-primary); }
      &.other-month { opacity: 0.3; pointer-events: none; }
      &.past { opacity: 0.45; cursor: default; }
      &.today .day-num { font-weight: 700; color: var(--ph-primary); }
      &.habilitado { background: #d1fae5; }
      &.selected { border-color: var(--ph-primary); box-shadow: 0 0 0 2px var(--ph-primary-light); }
      &.rango-inicio, &.rango-fin { background: #10b981; border-color: #059669; .day-num { color: white; font-weight: 700; } .visitas-badge { background: white; color: #059669; } }
      &.en-rango { background: #a7f3d0; border-color: #6ee7b7; }
    }
    .day-num { font-size: 0.875rem; }
    .visitas-badge { font-size: 0.65rem; background: #059669; color: white; border-radius: 999px; padding: 1px 5px; line-height: 1.4; }

    .panel-empty { display: flex; flex-direction: column; align-items: center; gap: var(--ph-space-2); padding: var(--ph-space-8); color: var(--ph-gray-400); mat-icon { font-size: 2.5rem; width: 2.5rem; height: 2.5rem; } }
    .panel-fecha { font-size: 1rem; font-weight: 600; margin: 0 0 var(--ph-space-2); text-transform: capitalize; }
    .panel-sub { font-size: 0.8rem; color: var(--ph-gray-500); margin: 0 0 var(--ph-space-3); }
    .muted { color: var(--ph-gray-500); font-size: 0.875rem; }

    .franja-row { display: flex; align-items: center; gap: var(--ph-space-2); padding: var(--ph-space-2); background: var(--ph-gray-50); border-radius: var(--ph-radius-sm); margin-bottom: var(--ph-space-2); font-size: 0.875rem; }
    .badge { margin-left: auto; background: #d1fae5; color: #065f46; font-size: 0.75rem; padding: 2px 8px; border-radius: 999px; }

    .franja-form-row { display: flex; align-items: center; gap: var(--ph-space-2); margin-bottom: var(--ph-space-1); }
    .hora-field { flex: 1; }
    .add-franja-btn { width: 100%; margin-bottom: var(--ph-space-4); }
    .panel-actions { display: flex; justify-content: flex-end; gap: var(--ph-space-2); margin-top: var(--ph-space-2); }
  `],
})
export class GaritaCalendarioAdminComponent implements OnInit {
  private readonly garitaService = inject(GaritaService);
  private readonly snack = inject(MatSnackBar);

  readonly diasSemana = ['Lun', 'Mar', 'Mié', 'Jue', 'Vie', 'Sáb', 'Dom'];
  readonly cargando = signal(true);
  readonly guardando = signal(false);
  readonly disponibilidad = signal<DisponibilidadGaritaDto | null>(null);
  readonly diaSeleccionado = signal<CalendarDay | null>(null);
  readonly franjasForm = signal<FranjaForm[]>([]);
  readonly calendarDays = signal<CalendarDay[]>([]);

  // Modo rango
  readonly modoRango = signal(false);
  readonly rangoInicio = signal<CalendarDay | null>(null);
  readonly rangoFin = signal<CalendarDay | null>(null);

  readonly diasEnRango = computed(() => {
    const ini = this.rangoInicio();
    const fin = this.rangoFin();
    if (!ini || !fin) return ini ? [ini] : [];
    return this.calendarDays().filter(
      d => d.isCurrentMonth && !d.isPast && d.dateStr >= ini.dateStr && d.dateStr <= fin.dateStr
    );
  });

  readonly diasNuevosEnRango = computed(() =>
    this.diasEnRango().filter(d => !d.diaGarita).length
  );

  private mesActual = new Date();

  mesLabel(): string {
    return this.mesActual.toLocaleDateString('es', { month: 'long', year: 'numeric' });
  }

  ngOnInit() { this.cargar(); }

  cargar() {
    this.cargando.set(true);
    this.garitaService.getDisponibilidad().subscribe({
      next: d => {
        this.disponibilidad.set(d);
        this.generarCalendario();
        this.cargando.set(false);
      },
      error: () => this.cargando.set(false),
    });
  }

  mesPrevio() {
    this.mesActual = new Date(this.mesActual.getFullYear(), this.mesActual.getMonth() - 1, 1);
    this.generarCalendario();
  }
  mesSiguiente() {
    this.mesActual = new Date(this.mesActual.getFullYear(), this.mesActual.getMonth() + 1, 1);
    this.generarCalendario();
  }

  private generarCalendario() {
    const hoy = new Date(); hoy.setHours(0, 0, 0, 0);
    const year = this.mesActual.getFullYear();
    const month = this.mesActual.getMonth();
    const primerDia = new Date(year, month, 1);
    const ultimoDia = new Date(year, month + 1, 0);

    let startDow = primerDia.getDay() - 1;
    if (startDow < 0) startDow = 6;

    const days: CalendarDay[] = [];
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

  private buildDay(date: Date, hoy: Date, isCurrentMonth: boolean): CalendarDay {
    const dateStr = date.toISOString().split('T')[0];
    const diaGarita = (this.disponibilidad()?.dias ?? []).find(d => d.fecha === dateStr) ?? null;
    return { date, dateStr, isCurrentMonth, isToday: date.getTime() === hoy.getTime(), isPast: date < hoy, diaGarita };
  }

  toggleModoRango() {
    this.modoRango.update(v => !v);
    this.rangoInicio.set(null);
    this.rangoFin.set(null);
    this.diaSeleccionado.set(null);
    if (!this.modoRango()) return;
    this.franjasForm.set([{ horaInicio: '09:00', horaFin: '13:00' }]);
  }

  seleccionarDia(day: CalendarDay) {
    if (!day.isCurrentMonth) return;

    if (this.modoRango()) {
      if (day.isPast) return;
      const ini = this.rangoInicio();
      if (!ini || this.rangoFin()) {
        this.rangoInicio.set(day);
        this.rangoFin.set(null);
      } else {
        if (day.dateStr >= ini.dateStr) {
          this.rangoFin.set(day);
        } else {
          this.rangoFin.set(ini);
          this.rangoInicio.set(day);
        }
      }
      return;
    }

    this.diaSeleccionado.set(day);
    if (day.diaGarita) {
      this.franjasForm.set(day.diaGarita.franjas.map(f => ({ horaInicio: f.horaInicio, horaFin: f.horaFin })));
    } else {
      this.franjasForm.set([{ horaInicio: '09:00', horaFin: '13:00' }]);
    }
  }

  estaEnRango(day: CalendarDay): boolean {
    const ini = this.rangoInicio();
    const fin = this.rangoFin();
    if (!this.modoRango() || !ini || !fin) return false;
    return day.dateStr > ini.dateStr && day.dateStr < fin.dateStr;
  }

  agregarFranjaForm() {
    this.franjasForm.update(fs => [...fs, { horaInicio: '16:00', horaFin: '20:00' }]);
  }

  eliminarFranjaForm(i: number) {
    this.franjasForm.update(fs => fs.filter((_, idx) => idx !== i));
  }

  totalVisitas(dia: DiaGaritaDto): number {
    return dia.franjas.reduce((acc, f) => acc + f.numVisitas, 0);
  }

  guardar() {
    const dia = this.diaSeleccionado();
    if (!dia) return;
    this.guardando.set(true);
    const franjas = this.franjasForm().map(f => ({ horaInicio: f.horaInicio, horaFin: f.horaFin }));
    const obs = dia.diaGarita
      ? this.garitaService.actualizarFranjas(dia.diaGarita.id, { franjas })
      : this.garitaService.crearDia({ fecha: dia.dateStr, franjas });

    obs.subscribe({
      next: () => {
        this.guardando.set(false);
        this.snack.open('Disponibilidad guardada', 'OK', { duration: 2000 });
        this.diaSeleccionado.set(null);
        this.cargar();
      },
      error: () => {
        this.guardando.set(false);
        this.snack.open('Error al guardar', 'OK', { duration: 4000 });
      },
    });
  }

  async guardarRango() {
    const ini = this.rangoInicio();
    const fin = this.rangoFin();
    if (!ini || !fin) return;

    this.guardando.set(true);
    const franjas = this.franjasForm().map(f => ({ horaInicio: f.horaInicio, horaFin: f.horaFin }));
    const diasNuevos = this.diasEnRango().filter(d => !d.diaGarita);

    let creados = 0;
    let errores = 0;
    for (const dia of diasNuevos) {
      try {
        await lastValueFrom(this.garitaService.crearDia({ fecha: dia.dateStr, franjas }));
        creados++;
      } catch {
        errores++;
      }
    }

    this.guardando.set(false);
    const msg = errores > 0
      ? `${creados} días guardados, ${errores} con error`
      : `${creados} día${creados !== 1 ? 's' : ''} guardados`;
    this.snack.open(msg, 'OK', { duration: 3000 });
    this.rangoInicio.set(null);
    this.rangoFin.set(null);
    this.modoRango.set(false);
    this.cargar();
  }

  eliminarDia() {
    const dia = this.diaSeleccionado();
    if (!dia?.diaGarita) return;
    this.guardando.set(true);
    this.garitaService.eliminarDia(dia.diaGarita.id).subscribe({
      next: () => {
        this.guardando.set(false);
        this.snack.open('Día eliminado', 'OK', { duration: 2000 });
        this.diaSeleccionado.set(null);
        this.cargar();
      },
      error: () => {
        this.guardando.set(false);
        this.snack.open('Error al eliminar', 'OK', { duration: 4000 });
      },
    });
  }
}
