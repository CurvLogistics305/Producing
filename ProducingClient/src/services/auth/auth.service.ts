import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, catchError, map, of, tap, throwError } from 'rxjs';
import { JwtService } from './jwt.service';
import { Router } from '@angular/router';
import { ApiService } from '../global/api.service';
import { AuthResponse } from 'src/models/global/auth/auth-response';
import { JwtHelperService } from '@auth0/angular-jwt';
import { ToastrService } from 'ngx-toastr';

const PUBLIC_ROUTES = ['/login', '/forgot-password', '/reset-password'];

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private isAuthenticatedSubject = new BehaviorSubject<boolean>(this.jwtService.isAuthenticated());
  isAuthenticated$ = this.isAuthenticatedSubject.asObservable();

  constructor(private apiService: ApiService, private jwtService: JwtService, private router: Router, private toastr: ToastrService) {
    // this.isAuthenticated$
    //   .subscribe(isAuth => {
    //     if (!isAuth && this.jwtService.getToken()) {
    //       this.logoutWithMessage();
    //     }
    //   });
  }

  validateSession(): void {
    this.apiService.get('auth/session/ping').subscribe({
      next: () => {
        // session is valid
      },
      error: () => {
        // interceptor will handle logout if needed
      }
    });
  }

  tryRestoreSession(): Observable<boolean> {
    const token = this.getToken();
    const refreshToken = this.getRefreshToken();

    if (!refreshToken) {
      return of(false);
    }

    // Token valid → session ok
    if (token) {
      try {
        const helper = new JwtHelperService();
        if (!helper.isTokenExpired(token)) {
          this.isAuthenticatedSubject.next(true);
          return of(true);
        }
      } catch {
        // malformed token → try refresh
      }
    }

    // Token expired or invalid → try refresh
    return this.refreshToken().pipe(
      map(() => true),
      catchError(() => of(false))
    );
  }

  login(email: string, password: string): Observable<any> {
    return this.apiService.post<any, { email: string, password: string }>('auth/login', { email, password }).pipe(
      tap((res) => this.handleAuthSuccess(res)),
      catchError((error) => throwError(error))
    );
  }

  logout(): void {
    this.jwtService.purgeAuth();
    this.isAuthenticatedSubject.next(false);
    this.router.navigate(['/login']);
  }

  forgotPassword(email: string): Observable<any> {
    const clientBaseUrl = window.location.origin;
    return this.apiService.post<any, { email: string, clientBaseUrl: string }>('auth/forgot-password', { email, clientBaseUrl }).pipe(
      tap(() => console.log(`Forgot password request sent for email: ${email}`)),
      catchError((error) => {
        console.error('Forgot password request failed:', error);
        return throwError(error);
      })
    );
  }

  resetPassword(token: string, email: string, newPassword: string): Observable<any> {
    return this.apiService.post<any, { token: string, email: string, newPassword: string }>(
      'auth/reset-password', // Endpoint to call the ProducingAPI
      { token, email, newPassword }
    ).pipe(
      tap(() => console.log(`Password reset request sent for email: ${email}`)),
      catchError((error) => {
        console.error('Password reset request failed:', error);
        return throwError(error);
      })
    );
  }

  getToken(): string | null {
    return this.jwtService.getToken();
  }

  getRefreshToken(): string | null {
    return this.jwtService.getRefreshToken();
  }

  saveToken(token: string): void {
    this.jwtService.saveToken(token);
  }

  saveRefreshToken(refreshToken: string): void {
    this.jwtService.saveRefreshToken(refreshToken);
  }

  // refreshToken(refreshToken: string): Observable<any> {
  //   return this.apiService.post<any, { refreshToken: string }>('auth/refresh-token', { refreshToken }).pipe(
  //     tap((res) => this.handleAuthSuccess(res)),
  //     catchError((error) => {
  //       this.logout();
  //       return throwError(error);
  //     })
  //   );
  // }
  refreshToken(): Observable<AuthResponse> {
    const refreshToken = this.getRefreshToken();

    if (!refreshToken) {
      this.logoutWithMessage();
      return throwError(() => new Error('Missing refresh token'));
    }

    return this.apiService
      .post<AuthResponse, { token: string; refreshToken: string }>(
        'auth/refresh-token',
        {
          token: localStorage.getItem('token') ?? '',
          refreshToken
        }
      )
      .pipe(
        tap((res) => this.handleRefreshSuccess(res)),
        catchError((error) => {
          this.logoutWithMessage();
          return throwError(() => error);
        })
      );
  }

  private handleAuthSuccess(res: any): void {
    if (res && res.token) {
      this.jwtService.saveToken(res.token);
      this.jwtService.saveRefreshToken(res.refreshToken);
      this.isAuthenticatedSubject.next(true);
      this.router.navigate(['/home']);
    } else {
      this.isAuthenticatedSubject.next(false);
    }
  }

  private handleRefreshSuccess(res: AuthResponse): void {
    if (res?.token) {
      this.jwtService.saveToken(res.token);
      this.jwtService.saveRefreshToken(res.refreshToken);
      this.isAuthenticatedSubject.next(true);
    } else {
      this.isAuthenticatedSubject.next(false);
    }
  }

  // private logoutWithMessage(): void {
  //   this.jwtService.purgeAuth();
  //   this.isAuthenticatedSubject.next(false);
  //   this.router.navigate(['/login']);
  // }
  private logoutWithMessage(): void {
    this.jwtService.purgeAuth();
    this.isAuthenticatedSubject.next(false);

    if (PUBLIC_ROUTES.some(route => window.location.pathname.startsWith(route))) return;

    this.toastr.warning('Your session has expired. Please log in again.');
    this.router.navigate(['/login']);
  }

  isAuthenticated(): boolean {
    return this.jwtService.isAuthenticated();
  }

  hasRole(role: string): boolean {
    return this.jwtService.hasRole(role);
  }

  getRolesFromToken(): string[] {
    const decodedToken = this.jwtService.decodeToken();
    return decodedToken?.role || [];
  }
}