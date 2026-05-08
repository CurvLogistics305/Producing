import { Injectable } from '@angular/core';
import { JwtToken } from 'src/models/global/auth/jwt-token';
import { JwtHelperService } from '@auth0/angular-jwt';

@Injectable({
  providedIn: 'root'
})
export class JwtService {
  private decodedToken: JwtToken | null = null;

  getToken(): string | null {
    return localStorage.getItem('token');
  }

  getRefreshToken(): string | null {
    return localStorage.getItem('refreshToken');
  }

  saveToken(token: string): void {
    localStorage.setItem('token', token);
    this.decodedToken = null;
  }

  saveRefreshToken(refreshToken: string): void {
    localStorage.setItem('refreshToken', refreshToken);
  }

  purgeAuth(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('refreshToken');
    this.decodedToken = null;
  }

  isAuthenticated(): boolean {
    const token = this.getToken();
    const refreshToken = this.getRefreshToken();

    if (!token || !refreshToken) {
      return false;
    }

    try {
      const helper = new JwtHelperService();
      return !helper.isTokenExpired(token);
    } catch {
      // malformed / corrupted token
      return false;
    }
  }

  decodeToken(): JwtToken | null {
    if (this.decodedToken) {
      return this.decodedToken;
    }

    const token = this.getToken();
    if (!token) return null;

    try {
      const helper = new JwtHelperService();
      this.decodedToken = helper.decodeToken(token) as JwtToken;
      return this.decodedToken;
    } catch (error) {
      console.error('Error decoding token:', error);
      return null;
    }
  }

  getUserId(): string | null {
    const decodedToken = this.decodeToken();
    return decodedToken?.uid ?? null;
  }

  hasRole(role: string): boolean {
    const decodedToken = this.decodeToken();
    if (!decodedToken) return false;

    // Support: role, roles, single string, array
    const tokenRoles =
      decodedToken.role ??
      [];

    const rolesArray = Array.isArray(tokenRoles)
      ? tokenRoles
      : [tokenRoles];

    return rolesArray.some(
      r => r?.toString().toLowerCase() === role.toLowerCase()
    );
  }
}

  // saveToken(token: string): void {
  //   localStorage.setItem('token', token);
  //   this.decodeToken(); // Decode the token whenever we save it
  // }

    // isAuthenticated(): boolean {
  //   const token = this.getToken();
  //   const helper = new JwtHelperService();
  //   return token ? !helper.isTokenExpired(token) : false;
  // }

      // decodeToken(): JwtToken | null {
  //   const token = this.getToken();

  //   if (token) {
  //     const helper = new JwtHelperService();
  //     try {
  //       const decoded = helper.decodeToken(token) as JwtToken;
  //       this.decodedToken = decoded;
  //       return decoded;
  //     } catch (error) {
  //       console.error('Error decoding token:', error);
  //       return null;
  //     }
  //   }
  //   return null;
  // }

  // hasRole(role: string): boolean {
  //   const decodedToken = this.decodeToken();
  //   const roles = decodedToken?.role;

  //   if (roles && Array.isArray(roles)) {
  //     const normalizedRole = role.toLowerCase();
  //     return roles.some((r) => r.toLowerCase() === normalizedRole);
  //   }

  //   return false;
  // }