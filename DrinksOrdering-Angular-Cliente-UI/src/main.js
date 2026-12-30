"use strict";
exports.__esModule = true;
var common_1 = require("@angular/common");
var es_AR_1 = require("@angular/common/locales/es-AR");
var core_1 = require("@angular/core");
var platform_browser_1 = require("@angular/platform-browser");
var http_1 = require("@angular/common/http");
var app_component_1 = require("./app/app.component");
var admin_component_1 = require("./app/admin/admin.component");
var auth_interceptor_1 = require("./app/core/auth.interceptor");
// Sin esto, el formato de moneda 'es-AR' falla y corta el dibujado.
common_1.registerLocaleData(es_AR_1["default"]);
var root = location.pathname.startsWith('/admin') ? admin_component_1.AdminComponent : app_component_1.AppComponent;
platform_browser_1.bootstrapApplication(root, {
    providers: [
        { provide: core_1.LOCALE_ID, useValue: 'es-AR' },
        http_1.provideHttpClient(http_1.withInterceptors([auth_interceptor_1.authInterceptor]))
    ]
})["catch"](function (err) { return console.error(err); });
