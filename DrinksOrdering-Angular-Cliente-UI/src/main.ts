import { registerLocaleData } from '@angular/common';
import localeEsAr from '@angular/common/locales/es-AR';
import { LOCALE_ID } from '@angular/core';
import { bootstrapApplication } from '@angular/platform-browser';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { AppComponent } from './app/app.component';
import { AdminComponent } from './app/admin/admin.component';
import { authInterceptor } from './app/core/auth.interceptor';

// Sin esto, el formato de moneda 'es-AR' falla y corta el dibujado.
registerLocaleData(localeEsAr);

const root = location.pathname.startsWith('/admin') ? AdminComponent : AppComponent;

bootstrapApplication(root, {
  providers: [
    { provide: LOCALE_ID, useValue: 'es-AR' },
    provideHttpClient(withInterceptors([authInterceptor]))
  ]
}).catch((err: unknown) => console.error(err));
