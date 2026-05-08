import { importProvidersFrom } from '@angular/core';
import { bootstrapApplication } from '@angular/platform-browser';
import { provideAnimations } from '@angular/platform-browser/animations';
import { provideHttpClient, withInterceptorsFromDi } from '@angular/common/http';
import { HTTP_INTERCEPTORS } from '@angular/common/http';
import { provideRouter, RouteReuseStrategy } from '@angular/router';
import { JwtModule } from '@auth0/angular-jwt';
import { ToastrModule } from 'ngx-toastr';
import { DatePipe } from '@angular/common';

import { AppComponent } from './app/app.component';
import { routes } from './app/app.routes';
import { ParamAwareReuseStrategy } from './app/route-reuse-strategy';

import { AuthGuard } from './guards/auth.guard';
import { AuthService } from './services/auth/auth.service';
import { TokenInterceptor } from './helpers/token.interceptor';
import { ChatService } from './services/chat/chat.service';
import { UserService } from './services/shared/user.service';
import { QuickBooksTokenService } from './services/quickbooks/quickbooks-token.service';
import { QuickBooksService } from './services/quickbooks/quickbooks.service';

export function tokenGetter() {
  return localStorage.getItem('access_token');
}

bootstrapApplication(AppComponent, {
  providers: [
    provideRouter(routes),
    provideAnimations(),
    provideHttpClient(withInterceptorsFromDi()),
    importProvidersFrom(
      JwtModule.forRoot({
        config: {
          tokenGetter,
          allowedDomains: ['localhost:7046'],
          disallowedRoutes: [
            'http://localhost:7114/api/auth',
            'https://localhost:7114/api/auth',
          ],
        },
      }),
      ToastrModule.forRoot({
        timeOut: 3000,
        positionClass: 'toast-bottom-right',
        preventDuplicates: true,
      }),
    ),
    AuthService,
    AuthGuard,
    UserService,
    ChatService,
    QuickBooksService,
    QuickBooksTokenService,
    DatePipe,
    {
      provide: HTTP_INTERCEPTORS,
      useClass: TokenInterceptor,
      multi: true,
    },
    {
      provide: RouteReuseStrategy,
      useClass: ParamAwareReuseStrategy,
    },
  ],
}).catch(err => console.error(err));
