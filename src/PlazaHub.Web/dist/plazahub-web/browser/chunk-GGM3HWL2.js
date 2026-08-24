import {
  FiltrosListadoComponent
} from "./chunk-HGCBOXQO.js";
import "./chunk-3ADBLD4Y.js";
import "./chunk-EHYJXXAJ.js";
import {
  MatCard,
  MatCardContent,
  MatCardModule,
  MatProgressSpinner,
  MatProgressSpinnerModule,
  SpotService
} from "./chunk-NU63CLPY.js";
import {
  ParkingService
} from "./chunk-YQ5NDMRJ.js";
import {
  ActivatedRoute,
  MatButtonModule,
  Meta,
  Router,
  Title
} from "./chunk-EJCJ4KR2.js";
import {
  EventEmitter,
  inject,
  ɵsetClassDebugInfo,
  ɵɵStandaloneFeature,
  ɵɵadvance,
  ɵɵconditional,
  ɵɵdefineComponent,
  ɵɵelement,
  ɵɵelementEnd,
  ɵɵelementStart,
  ɵɵgetCurrentView,
  ɵɵlistener,
  ɵɵnextContext,
  ɵɵproperty,
  ɵɵpropertyInterpolate1,
  ɵɵrepeater,
  ɵɵrepeaterCreate,
  ɵɵrepeaterTrackByIdentity,
  ɵɵresetView,
  ɵɵrestoreView,
  ɵɵsanitizeUrl,
  ɵɵtemplate,
  ɵɵtext,
  ɵɵtextInterpolate,
  ɵɵtextInterpolate1,
  ɵɵtextInterpolate2
} from "./chunk-CHPTYGZ4.js";

// src/app/shared/spot-card-alquiler.component.ts
function SpotCardAlquilerComponent_Conditional_2_Template(rf, ctx) {
  if (rf & 1) {
    \u0275\u0275element(0, "img", 2);
  }
  if (rf & 2) {
    const ctx_r0 = \u0275\u0275nextContext();
    \u0275\u0275propertyInterpolate1("alt", "Plaza ", ctx_r0.spot.numero, "");
    \u0275\u0275property("src", ctx_r0.spot.fotoUrl, \u0275\u0275sanitizeUrl);
  }
}
function SpotCardAlquilerComponent_Conditional_3_Template(rf, ctx) {
  if (rf & 1) {
    \u0275\u0275elementStart(0, "div", 3)(1, "span", 9);
    \u0275\u0275text(2, "local_parking");
    \u0275\u0275elementEnd()();
  }
}
function SpotCardAlquilerComponent_For_11_Template(rf, ctx) {
  if (rf & 1) {
    \u0275\u0275elementStart(0, "span", 7);
    \u0275\u0275text(1);
    \u0275\u0275elementEnd();
  }
  if (rf & 2) {
    const tipo_r2 = ctx.$implicit;
    const ctx_r0 = \u0275\u0275nextContext();
    \u0275\u0275property("title", tipo_r2);
    \u0275\u0275advance();
    \u0275\u0275textInterpolate(ctx_r0.vehicleIcon(tipo_r2));
  }
}
function SpotCardAlquilerComponent_Conditional_12_Template(rf, ctx) {
  if (rf & 1) {
    \u0275\u0275elementStart(0, "p", 8);
    \u0275\u0275text(1);
    \u0275\u0275elementEnd();
  }
  if (rf & 2) {
    const ctx_r0 = \u0275\u0275nextContext();
    \u0275\u0275advance();
    \u0275\u0275textInterpolate2("", ctx_r0.spot.largo, "m \xD7 ", ctx_r0.spot.ancho, "m");
  }
}
var VEHICLE_ICONS = {
  COCHE: "directions_car",
  MOTO: "two_wheeler",
  FURGONETA: "airport_shuttle",
  CAMIONETA: "local_shipping"
};
var SpotCardAlquilerComponent = class _SpotCardAlquilerComponent {
  constructor() {
    this.clicked = new EventEmitter();
  }
  vehicleIcon(tipo) {
    return VEHICLE_ICONS[tipo] ?? "directions_car";
  }
  static {
    this.\u0275fac = function SpotCardAlquilerComponent_Factory(__ngFactoryType__) {
      return new (__ngFactoryType__ || _SpotCardAlquilerComponent)();
    };
  }
  static {
    this.\u0275cmp = /* @__PURE__ */ \u0275\u0275defineComponent({ type: _SpotCardAlquilerComponent, selectors: [["app-spot-card-alquiler"]], inputs: { spot: "spot" }, outputs: { clicked: "clicked" }, standalone: true, features: [\u0275\u0275StandaloneFeature], decls: 13, vars: 4, consts: [[1, "spot-card", 3, "click"], [1, "foto-wrapper"], [1, "foto", 3, "src", "alt"], [1, "foto-placeholder"], [1, "numero"], [1, "planta"], [1, "vehiculos"], [1, "material-icons", "vehiculo-icon", 3, "title"], [1, "dimensiones"], [1, "material-icons"]], template: function SpotCardAlquilerComponent_Template(rf, ctx) {
      if (rf & 1) {
        \u0275\u0275elementStart(0, "mat-card", 0);
        \u0275\u0275listener("click", function SpotCardAlquilerComponent_Template_mat_card_click_0_listener() {
          return ctx.clicked.emit(ctx.spot.id);
        });
        \u0275\u0275elementStart(1, "div", 1);
        \u0275\u0275template(2, SpotCardAlquilerComponent_Conditional_2_Template, 1, 3, "img", 2)(3, SpotCardAlquilerComponent_Conditional_3_Template, 3, 0, "div", 3);
        \u0275\u0275elementEnd();
        \u0275\u0275elementStart(4, "mat-card-content")(5, "h3", 4);
        \u0275\u0275text(6);
        \u0275\u0275elementEnd();
        \u0275\u0275elementStart(7, "p", 5);
        \u0275\u0275text(8);
        \u0275\u0275elementEnd();
        \u0275\u0275elementStart(9, "div", 6);
        \u0275\u0275repeaterCreate(10, SpotCardAlquilerComponent_For_11_Template, 2, 2, "span", 7, \u0275\u0275repeaterTrackByIdentity);
        \u0275\u0275elementEnd();
        \u0275\u0275template(12, SpotCardAlquilerComponent_Conditional_12_Template, 2, 2, "p", 8);
        \u0275\u0275elementEnd()();
      }
      if (rf & 2) {
        \u0275\u0275advance(2);
        \u0275\u0275conditional(ctx.spot.fotoUrl ? 2 : 3);
        \u0275\u0275advance(4);
        \u0275\u0275textInterpolate1("Plaza ", ctx.spot.numero, "");
        \u0275\u0275advance(2);
        \u0275\u0275textInterpolate1("Planta ", ctx.spot.planta, "");
        \u0275\u0275advance(2);
        \u0275\u0275repeater(ctx.spot.tiposVehiculo);
        \u0275\u0275advance(2);
        \u0275\u0275conditional(ctx.spot.largo && ctx.spot.ancho ? 12 : -1);
      }
    }, dependencies: [MatCardModule, MatCard, MatCardContent, MatButtonModule], styles: ["\n\n.spot-card[_ngcontent-%COMP%] {\n  cursor: pointer;\n  transition: box-shadow 0.2s;\n}\n.spot-card[_ngcontent-%COMP%]:hover {\n  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);\n}\n.foto-wrapper[_ngcontent-%COMP%] {\n  height: 160px;\n  overflow: hidden;\n  border-radius: 4px 4px 0 0;\n}\n.foto[_ngcontent-%COMP%] {\n  width: 100%;\n  height: 100%;\n  object-fit: cover;\n}\n.foto-placeholder[_ngcontent-%COMP%] {\n  width: 100%;\n  height: 100%;\n  display: flex;\n  align-items: center;\n  justify-content: center;\n  background: #f5f5f5;\n  color: #bdbdbd;\n}\n.foto-placeholder[_ngcontent-%COMP%]   .material-icons[_ngcontent-%COMP%] {\n  font-size: 48px;\n}\n.numero[_ngcontent-%COMP%] {\n  margin: 0 0 4px;\n  font-size: 1.1rem;\n  font-weight: 500;\n}\n.planta[_ngcontent-%COMP%] {\n  margin: 0 0 8px;\n  color: #757575;\n  font-size: 0.9rem;\n}\n.vehiculos[_ngcontent-%COMP%] {\n  display: flex;\n  gap: 4px;\n  margin-bottom: 8px;\n}\n.vehiculo-icon[_ngcontent-%COMP%] {\n  font-size: 20px;\n  color: #1976d2;\n}\n.dimensiones[_ngcontent-%COMP%] {\n  margin: 0;\n  font-size: 0.85rem;\n  color: #757575;\n}\n/*# sourceMappingURL=spot-card-alquiler.component.css.map */"] });
  }
};
(() => {
  (typeof ngDevMode === "undefined" || ngDevMode) && \u0275setClassDebugInfo(SpotCardAlquilerComponent, { className: "SpotCardAlquilerComponent" });
})();

// src/app/public/catalog/alquiler/alquiler-listado.component.ts
var _forTrack0 = ($index, $item) => $item.id;
function AlquilerListadoComponent_Conditional_3_Template(rf, ctx) {
  if (rf & 1) {
    \u0275\u0275elementStart(0, "div", 1);
    \u0275\u0275element(1, "mat-spinner", 4);
    \u0275\u0275elementEnd();
  }
}
function AlquilerListadoComponent_Conditional_4_Template(rf, ctx) {
  if (rf & 1) {
    \u0275\u0275elementStart(0, "p", 2);
    \u0275\u0275text(1, "No hay plazas disponibles en este momento.");
    \u0275\u0275elementEnd();
  }
}
function AlquilerListadoComponent_Conditional_5_For_2_Template(rf, ctx) {
  if (rf & 1) {
    const _r1 = \u0275\u0275getCurrentView();
    \u0275\u0275elementStart(0, "app-spot-card-alquiler", 6);
    \u0275\u0275listener("clicked", function AlquilerListadoComponent_Conditional_5_For_2_Template_app_spot_card_alquiler_clicked_0_listener($event) {
      \u0275\u0275restoreView(_r1);
      const ctx_r1 = \u0275\u0275nextContext(2);
      return \u0275\u0275resetView(ctx_r1.verDetalle($event));
    });
    \u0275\u0275elementEnd();
  }
  if (rf & 2) {
    const spot_r3 = ctx.$implicit;
    \u0275\u0275property("spot", spot_r3);
  }
}
function AlquilerListadoComponent_Conditional_5_Template(rf, ctx) {
  if (rf & 1) {
    \u0275\u0275elementStart(0, "div", 3);
    \u0275\u0275repeaterCreate(1, AlquilerListadoComponent_Conditional_5_For_2_Template, 1, 1, "app-spot-card-alquiler", 5, _forTrack0);
    \u0275\u0275elementEnd();
  }
  if (rf & 2) {
    const ctx_r1 = \u0275\u0275nextContext();
    \u0275\u0275advance();
    \u0275\u0275repeater(ctx_r1.spots);
  }
}
var AlquilerListadoComponent = class _AlquilerListadoComponent {
  constructor() {
    this.spotService = inject(SpotService);
    this.parking = inject(ParkingService);
    this.route = inject(ActivatedRoute);
    this.router = inject(Router);
    this.title = inject(Title);
    this.meta = inject(Meta);
    this.spots = [];
    this.loading = true;
  }
  ngOnInit() {
    const parkingName = this.parking.info?.slug ?? "PlazaHub";
    this.title.setTitle(`Plazas en alquiler \u2014 ${parkingName}`);
    this.meta.updateTag({ property: "og:title", content: `Plazas en alquiler \u2014 ${parkingName}` });
    this.meta.updateTag({ property: "og:description", content: `Descubre plazas de parking disponibles para alquilar en ${parkingName}.` });
    this.route.queryParams.subscribe((params) => {
      this.loading = true;
      const tipoVehiculo = params["tipoVehiculo"];
      const planta = params["planta"] !== void 0 ? Number(params["planta"]) : void 0;
      this.spotService.getSpots("DISPONIBLE", { tipoVehiculo, planta }).subscribe({
        next: (spots) => {
          this.spots = spots;
          this.loading = false;
        },
        error: () => {
          this.spots = [];
          this.loading = false;
        }
      });
    });
  }
  verDetalle(id) {
    this.router.navigate(["/plazas/alquiler", id]);
  }
  static {
    this.\u0275fac = function AlquilerListadoComponent_Factory(__ngFactoryType__) {
      return new (__ngFactoryType__ || _AlquilerListadoComponent)();
    };
  }
  static {
    this.\u0275cmp = /* @__PURE__ */ \u0275\u0275defineComponent({ type: _AlquilerListadoComponent, selectors: [["app-alquiler-listado"]], standalone: true, features: [\u0275\u0275StandaloneFeature], decls: 6, vars: 1, consts: [[1, "page-title"], [1, "spinner-wrapper"], [1, "empty-msg"], [1, "grid"], ["diameter", "48"], [3, "spot"], [3, "clicked", "spot"]], template: function AlquilerListadoComponent_Template(rf, ctx) {
      if (rf & 1) {
        \u0275\u0275elementStart(0, "h1", 0);
        \u0275\u0275text(1, "Plazas en alquiler");
        \u0275\u0275elementEnd();
        \u0275\u0275element(2, "app-filtros-listado");
        \u0275\u0275template(3, AlquilerListadoComponent_Conditional_3_Template, 2, 0, "div", 1)(4, AlquilerListadoComponent_Conditional_4_Template, 2, 0, "p", 2)(5, AlquilerListadoComponent_Conditional_5_Template, 3, 0, "div", 3);
      }
      if (rf & 2) {
        \u0275\u0275advance(3);
        \u0275\u0275conditional(ctx.loading ? 3 : ctx.spots.length === 0 ? 4 : 5);
      }
    }, dependencies: [SpotCardAlquilerComponent, FiltrosListadoComponent, MatProgressSpinnerModule, MatProgressSpinner], styles: ["\n\n.page-title[_ngcontent-%COMP%] {\n  margin-bottom: 8px;\n}\n.grid[_ngcontent-%COMP%] {\n  display: grid;\n  grid-template-columns: repeat(auto-fill, minmax(240px, 1fr));\n  gap: 16px;\n}\n.spinner-wrapper[_ngcontent-%COMP%] {\n  display: flex;\n  justify-content: center;\n  padding: 48px;\n}\n.empty-msg[_ngcontent-%COMP%] {\n  color: #757575;\n  font-size: 1.1rem;\n  text-align: center;\n  padding: 48px 0;\n}\n/*# sourceMappingURL=alquiler-listado.component.css.map */"] });
  }
};
(() => {
  (typeof ngDevMode === "undefined" || ngDevMode) && \u0275setClassDebugInfo(AlquilerListadoComponent, { className: "AlquilerListadoComponent" });
})();
export {
  AlquilerListadoComponent
};
//# sourceMappingURL=chunk-GGM3HWL2.js.map
