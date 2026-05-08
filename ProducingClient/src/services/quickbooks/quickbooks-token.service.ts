import { Injectable } from '@angular/core';
import { Observable, of } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { ApiService } from '../global/api.service';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class QuickBooksTokenService {
  private readonly QUICKBOOKS_TOKEN_KEY = 'quickBooksToken';
  private readonly QUICKBOOKS_REALM_ID_KEY = 'quickBooksRealmId';
  private readonly QUICKBOOKS_REFRESH_TOKEN_KEY = 'quickBooksRefreshToken';

  constructor(private apiService: ApiService) { }

  setToken(token: string): void {
    localStorage.setItem(this.QUICKBOOKS_TOKEN_KEY, token);
  }

  getToken(): string | null {
    return localStorage.getItem(this.QUICKBOOKS_TOKEN_KEY);
  }

  setRealmId(realmId: string): void {
    localStorage.setItem(this.QUICKBOOKS_REALM_ID_KEY, realmId);
  }

  getRealmId(): string | null {
    return localStorage.getItem(this.QUICKBOOKS_REALM_ID_KEY);
  }

  setRefreshToken(refreshToken: string): void {
    localStorage.setItem(this.QUICKBOOKS_REFRESH_TOKEN_KEY, refreshToken);
  }

  getRefreshToken(): string | null {
    return localStorage.getItem(this.QUICKBOOKS_REFRESH_TOKEN_KEY);
  }

  clearToken(): void {
    localStorage.removeItem(this.QUICKBOOKS_TOKEN_KEY);
    localStorage.removeItem(this.QUICKBOOKS_REALM_ID_KEY);
    localStorage.removeItem(this.QUICKBOOKS_REFRESH_TOKEN_KEY);
  }

  validateToken(accessToken: string): Observable<boolean> {
    return this.apiService.get<{ valid: boolean }>(`quickbooks/validate-token?accessToken=${accessToken}`).pipe(
      map(response => response.valid),
      catchError(error => {
        console.error('Token validation error', error);
        return of(false);
      })
    );
  }

  refreshToken(refreshToken: string): Observable<{ accessToken: string }> {
    return this.apiService.post<{ accessToken: string }, { refreshToken: string }>(
      `quickbooks/refresh-token`,
      { refreshToken }
    ).pipe(
      map(response => {
        this.setToken(response.accessToken);
        return response;
      })
    );
  }
}
