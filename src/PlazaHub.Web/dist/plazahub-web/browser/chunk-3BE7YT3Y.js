import {
  GaleriaComponent,
  MatDivider,
  MatDividerModule
} from "./chunk-ULTVLH2T.js";
import {
  MatCard,
  MatCardContent,
  MatCardHeader,
  MatCardModule,
  MatCardTitle,
  MatProgressSpinner,
  MatProgressSpinnerModule,
  SpotService
} from "./chunk-NU63CLPY.js";
import {
  ParkingService
} from "./chunk-YQ5NDMRJ.js";
import {
  ActivatedRoute,
  MatAnchor,
  MatButtonModule,
  Meta,
  Router,
  RouterLink,
  Title
} from "./chunk-EJCJ4KR2.js";
import {
  inject,
  ɵsetClassDebugInfo,
  ɵɵStandaloneFeature,
  ɵɵadvance,
  ɵɵconditional,
  ɵɵdefineComponent,
  ɵɵelement,
  ɵɵelementEnd,
  ɵɵelementStart,
  ɵɵnextContext,
  ɵɵproperty,
  ɵɵtemplate,
  ɵɵtext,
  ɵɵtextInterpolate,
  ɵɵtextInterpolate1,
  ɵɵtextInterpolate2
} from "./chunk-CHPTYGZ4.js";

// src/app/public/catalog/alquiler/alquiler-ficha.component.ts
function AlquilerFichaComponent_Conditional_0_Template(rf, ctx) {
  if (rf & 1) {
    \u0275\u0275elementStart(0, "div", 0);
    \u0275\u0275element(1, "mat-spinner", 3);
    \u0275\u0275elementEnd();
  }
}
function AlquilerFichaComponent_Conditional_1_Template(rf, ctx) {
  if (rf & 1) {
    \u0275\u0275elementStart(0, "div", 1)(1, "span", 4);
    \u0275\u0275text(2, "error_outline");
    \u0275\u0275elementEnd();
    \u0275\u0275elementStart(3, "h2");
    \u0275\u0275text(4, "Plaza no disponible");
    \u0275\u0275elementEnd();
    \u0275\u0275elementStart(5, "p");
    \u0275\u0275text(6, "La plaza que buscas no existe o no est\xE1 disponible para alquilar.");
    \u0275\u0275elementEnd();
    \u0275\u0275elementStart(7, "a", 5);
    \u0275\u0275text(8, "Ver plazas en alquiler");
    \u0275\u0275elementEnd()();
  }
}
function AlquilerFichaComponent_Conditional_2_Conditional_12_Template(rf, ctx) {
  if (rf & 1) {
    \u0275\u0275elementStart(0, "p")(1, "strong");
    \u0275\u0275text(2, "Dimensiones:");
    \u0275\u0275elementEnd();
    \u0275\u0275text(3);
    \u0275\u0275elementEnd();
  }
  if (rf & 2) {
    const ctx_r0 = \u0275\u0275nextContext(2);
    \u0275\u0275advance(3);
    \u0275\u0275textInterpolate2(" ", ctx_r0.spot.largo, "m \xD7 ", ctx_r0.spot.ancho, "m");
  }
}
function AlquilerFichaComponent_Conditional_2_Conditional_13_Template(rf, ctx) {
  if (rf & 1) {
    \u0275\u0275elementStart(0, "p")(1, "strong");
    \u0275\u0275text(2, "Tipos de veh\xEDculo:");
    \u0275\u0275elementEnd();
    \u0275\u0275text(3);
    \u0275\u0275elementEnd();
  }
  if (rf & 2) {
    const ctx_r0 = \u0275\u0275nextContext(2);
    \u0275\u0275advance(3);
    \u0275\u0275textInterpolate1(" ", ctx_r0.spot.tiposVehiculo.join(", "), "");
  }
}
function AlquilerFichaComponent_Conditional_2_Conditional_14_Template(rf, ctx) {
  if (rf & 1) {
    \u0275\u0275elementStart(0, "p");
    \u0275\u0275text(1);
    \u0275\u0275elementEnd();
  }
  if (rf & 2) {
    const ctx_r0 = \u0275\u0275nextContext(2);
    \u0275\u0275advance();
    \u0275\u0275textInterpolate(ctx_r0.spot.descripcion);
  }
}
function AlquilerFichaComponent_Conditional_2_Template(rf, ctx) {
  if (rf & 1) {
    \u0275\u0275elementStart(0, "div", 2)(1, "a", 6);
    \u0275\u0275text(2, "\u2190 Volver al listado");
    \u0275\u0275elementEnd();
    \u0275\u0275element(3, "app-galeria", 7)(4, "mat-divider", 8);
    \u0275\u0275elementStart(5, "div", 9)(6, "h1");
    \u0275\u0275text(7);
    \u0275\u0275elementEnd();
    \u0275\u0275elementStart(8, "p", 10)(9, "strong");
    \u0275\u0275text(10, "Planta:");
    \u0275\u0275elementEnd();
    \u0275\u0275text(11);
    \u0275\u0275elementEnd();
    \u0275\u0275template(12, AlquilerFichaComponent_Conditional_2_Conditional_12_Template, 4, 2, "p")(13, AlquilerFichaComponent_Conditional_2_Conditional_13_Template, 4, 1, "p")(14, AlquilerFichaComponent_Conditional_2_Conditional_14_Template, 2, 1, "p");
    \u0275\u0275elementEnd();
    \u0275\u0275element(15, "mat-divider", 8);
    \u0275\u0275elementStart(16, "mat-card", 11)(17, "mat-card-header")(18, "mat-card-title");
    \u0275\u0275text(19, "Solicitar alquiler");
    \u0275\u0275elementEnd()();
    \u0275\u0275elementStart(20, "mat-card-content")(21, "p", 12);
    \u0275\u0275text(22, "Pr\xF3ximamente \u2014 el formulario de solicitud de alquiler estar\xE1 disponible en breve.");
    \u0275\u0275elementEnd()()()();
  }
  if (rf & 2) {
    const ctx_r0 = \u0275\u0275nextContext();
    \u0275\u0275advance(3);
    \u0275\u0275property("fotos", ctx_r0.spot.fotos);
    \u0275\u0275advance(4);
    \u0275\u0275textInterpolate1("Plaza ", ctx_r0.spot.numero, "");
    \u0275\u0275advance(4);
    \u0275\u0275textInterpolate1(" ", ctx_r0.spot.planta, "");
    \u0275\u0275advance();
    \u0275\u0275conditional(ctx_r0.spot.largo && ctx_r0.spot.ancho ? 12 : -1);
    \u0275\u0275advance();
    \u0275\u0275conditional(ctx_r0.spot.tiposVehiculo.length ? 13 : -1);
    \u0275\u0275advance();
    \u0275\u0275conditional(ctx_r0.spot.descripcion ? 14 : -1);
  }
}
var AlquilerFichaComponent = class _AlquilerFichaComponent {
  constructor() {
    this.spotService = inject(SpotService);
    this.parking = inject(ParkingService);
    this.route = inject(ActivatedRoute);
    this.router = inject(Router);
    this.title = inject(Title);
    this.meta = inject(Meta);
    this.loading = true;
    this.error = false;
  }
  ngOnInit() {
    const id = this.route.snapshot.paramMap.get("id");
    this.spotService.getSpot(id).subscribe({
      next: (spot) => {
        if (spot.estado !== "DISPONIBLE") {
          this.error = true;
          this.loading = false;
          return;
        }
        this.spot = spot;
        this.loading = false;
        const parkingName = this.parking.info?.slug ?? "PlazaHub";
        this.title.setTitle(`Plaza ${spot.numero} en alquiler \u2014 ${parkingName}`);
        this.meta.updateTag({ property: "og:title", content: `Plaza ${spot.numero} en alquiler \u2014 ${parkingName}` });
        this.meta.updateTag({ property: "og:description", content: `Plaza de parking en alquiler. Planta ${spot.planta}.` });
        const ogImage = spot.fotos?.[0] ?? spot.fotoUrl;
        if (ogImage) {
          this.meta.updateTag({ property: "og:image", content: ogImage });
        }
      },
      error: () => {
        this.error = true;
        this.loading = false;
      }
    });
  }
  static {
    this.\u0275fac = function AlquilerFichaComponent_Factory(__ngFactoryType__) {
      return new (__ngFactoryType__ || _AlquilerFichaComponent)();
    };
  }
  static {
    this.\u0275cmp = /* @__PURE__ */ \u0275\u0275defineComponent({ type: _AlquilerFichaComponent, selectors: [["app-alquiler-ficha"]], standalone: true, features: [\u0275\u0275StandaloneFeature], decls: 3, vars: 1, consts: [[1, "spinner-wrapper"], [1, "error-state"], [1, "ficha"], ["diameter", "48"], [1, "material-icons"], ["mat-raised-button", "", "color", "primary", "routerLink", "/plazas/alquiler"], ["mat-button", "", "routerLink", "/plazas/alquiler", 1, "back-link"], [3, "fotos"], [1, "divider"], [1, "detalle"], [1, "planta"], [1, "formulario-placeholder"], [1, "proximamente"]], template: function AlquilerFichaComponent_Template(rf, ctx) {
      if (rf & 1) {
        \u0275\u0275template(0, AlquilerFichaComponent_Conditional_0_Template, 2, 0, "div", 0)(1, AlquilerFichaComponent_Conditional_1_Template, 9, 0, "div", 1)(2, AlquilerFichaComponent_Conditional_2_Template, 23, 6, "div", 2);
      }
      if (rf & 2) {
        \u0275\u0275conditional(ctx.loading ? 0 : ctx.error ? 1 : ctx.spot ? 2 : -1);
      }
    }, dependencies: [GaleriaComponent, MatButtonModule, MatAnchor, MatProgressSpinnerModule, MatProgressSpinner, MatDividerModule, MatDivider, MatCardModule, MatCard, MatCardContent, MatCardHeader, MatCardTitle, RouterLink], styles: ["\n\n.spinner-wrapper[_ngcontent-%COMP%], \n.error-state[_ngcontent-%COMP%] {\n  display: flex;\n  flex-direction: column;\n  align-items: center;\n  justify-content: center;\n  padding: 64px;\n  gap: 16px;\n  text-align: center;\n}\n.error-state[_ngcontent-%COMP%]   .material-icons[_ngcontent-%COMP%] {\n  font-size: 64px;\n  color: #bdbdbd;\n}\n.ficha[_ngcontent-%COMP%] {\n  max-width: 720px;\n}\n.back-link[_ngcontent-%COMP%] {\n  margin-bottom: 16px;\n  display: inline-flex;\n}\n.detalle[_ngcontent-%COMP%] {\n  margin: 16px 0;\n}\n.detalle[_ngcontent-%COMP%]   h1[_ngcontent-%COMP%] {\n  margin-top: 0;\n}\n.divider[_ngcontent-%COMP%] {\n  margin: 16px 0;\n}\n.formulario-placeholder[_ngcontent-%COMP%] {\n  background: #f9fbe7;\n}\n.proximamente[_ngcontent-%COMP%] {\n  color: #757575;\n  font-style: italic;\n}\n/*# sourceMappingURL=alquiler-ficha.component.css.map */"] });
  }
};
(() => {
  (typeof ngDevMode === "undefined" || ngDevMode) && \u0275setClassDebugInfo(AlquilerFichaComponent, { className: "AlquilerFichaComponent" });
})();
export {
  AlquilerFichaComponent
};
//# sourceMappingURL=chunk-3BE7YT3Y.js.map
