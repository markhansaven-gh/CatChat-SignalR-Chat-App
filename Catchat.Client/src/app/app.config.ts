import { ApplicationConfig } from '@angular/core';
import { provideRouter } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http'; // 1. Add withInterceptors
import { routes } from './app.routes';
import { authInterceptor } from '../interceptors/auth.interceptor'; // 2. Import your interceptor

export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(routes),
    provideHttpClient(withInterceptors([authInterceptor])) // 3. Register it here
  ]
};