import {
  HttpClient
} from "./chunk-EJCJ4KR2.js";
import {
  __async,
  firstValueFrom,
  inject,
  ɵɵdefineInjectable
} from "./chunk-CHPTYGZ4.js";

// src/environments/environment.ts
var environment = {
  production: false,
  apiUrl: "http://localhost:5001/api/v1"
};

// src/app/core/parking.service.ts
var ParkingService = class _ParkingService {
  constructor() {
    this.http = inject(HttpClient);
    this._info = null;
  }
  get info() {
    return this._info;
  }
  load() {
    return __async(this, null, function* () {
      const res = yield firstValueFrom(this.http.get(`${environment.apiUrl}/parkings/current`));
      this._info = res.data;
    });
  }
  static {
    this.\u0275fac = function ParkingService_Factory(__ngFactoryType__) {
      return new (__ngFactoryType__ || _ParkingService)();
    };
  }
  static {
    this.\u0275prov = /* @__PURE__ */ \u0275\u0275defineInjectable({ token: _ParkingService, factory: _ParkingService.\u0275fac, providedIn: "root" });
  }
};

export {
  environment,
  ParkingService
};
//# sourceMappingURL=chunk-YQ5NDMRJ.js.map
