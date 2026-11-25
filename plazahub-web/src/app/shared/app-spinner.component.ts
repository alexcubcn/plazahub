import { Component, input, numberAttribute } from '@angular/core';

@Component({
  selector: 'app-spinner',
  standalone: true,
  template: `
    <span class="spinner-host" [style.width.px]="diameter()" [style.height.px]="diameter()" role="progressbar" aria-label="Cargando">
      <svg viewBox="0 0 100 100" xmlns="http://www.w3.org/2000/svg" aria-hidden="true">
        <defs>
          <clipPath [attr.id]="clipId">
            <rect x="8" y="18" width="84" height="73" />
          </clipPath>
        </defs>

        <!-- Garage frame -->
        <rect x="5" y="15" width="90" height="78" fill="none" stroke="currentColor" stroke-width="3.5" rx="1.5"/>

        <!-- Interior clipped (door + car) -->
        <g [attr.clip-path]="'url(#' + clipId + ')'">

          <!-- Door (slides up) -->
          <g class="ph-door">
            <rect x="8" y="18" width="84" height="73" fill="currentColor" opacity="0.07"/>
            <rect x="8" y="26" width="84" height="2" fill="currentColor" opacity="0.45"/>
            <rect x="8" y="38" width="84" height="2" fill="currentColor" opacity="0.45"/>
            <rect x="8" y="50" width="84" height="2" fill="currentColor" opacity="0.45"/>
            <rect x="8" y="62" width="84" height="2" fill="currentColor" opacity="0.45"/>
            <rect x="8" y="74" width="84" height="2" fill="currentColor" opacity="0.45"/>
          </g>

          <!-- Car (enters from left) -->
          <g class="ph-car">
            <!-- Body -->
            <rect x="-46" y="67" width="46" height="13" rx="3.5" fill="currentColor"/>
            <!-- Cabin -->
            <rect x="-42" y="58" width="28" height="11" rx="2.5" fill="currentColor"/>
            <!-- Windshield -->
            <rect x="-40" y="59.5" width="10" height="8" rx="1.5" fill="white" opacity="0.28"/>
            <!-- Rear wheel -->
            <circle cx="-36" cy="81" r="5.5" fill="currentColor" opacity="0.7"/>
            <circle cx="-36" cy="81" r="2" fill="white" opacity="0.45"/>
            <!-- Front wheel -->
            <circle cx="-8"  cy="81" r="5.5" fill="currentColor" opacity="0.7"/>
            <circle cx="-8"  cy="81" r="2"   fill="white" opacity="0.45"/>
          </g>
        </g>
      </svg>
    </span>
  `,
  styles: [`
    :host { display: inline-flex; }

    .spinner-host {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      flex-shrink: 0;
    }

    svg {
      width: 100%;
      height: 100%;
      color: var(--ph-primary, #1E5FAD);
    }

    .ph-door {
      transform-box: fill-box;
      transform-origin: center top;
      animation: ph-door-open 3s cubic-bezier(.4, 0, .2, 1) infinite;
    }

    .ph-car {
      transform-box: fill-box;
      transform-origin: left center;
      animation: ph-car-enter 3s cubic-bezier(.4, 0, .2, 1) infinite;
    }

    @keyframes ph-door-open {
      0%,  15% { transform: translateY(0%);     }
      35%, 65% { transform: translateY(-106%);  }
      82%, 100%{ transform: translateY(0%);     }
    }

    @keyframes ph-car-enter {
      0%,   33% { transform: translateX(0%);    }
      63%       { transform: translateX(220%);  }
      63.01%,
      100%      { transform: translateX(0%);    }
    }
  `],
})
export class AppSpinnerComponent {
  readonly diameter = input(40, { transform: numberAttribute });
  readonly clipId = `ph-gc-${Math.random().toString(36).slice(2, 8)}`;
}
