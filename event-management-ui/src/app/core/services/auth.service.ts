import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';

import { AuthResponse, LoginRequest, RegisterRequest } from '../models/auth.models';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private readonly tokenKey = 'auth_token';
  private readonly roleKey = 'auth_role';
  private readonly authApiBaseUrl = 'https://localhost:5001/auth';
  private tokenExpiryTimer: ReturnType<typeof setTimeout> | null = null;

  constructor(
    private readonly http: HttpClient,
    private readonly router: Router
  ) {
    this.restoreSessionTimer();
  }

  login(payload: LoginRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${this.authApiBaseUrl}/login`, payload)
      .pipe(tap((response) => this.setSession(response.token, response.role)));
  }

  register(payload: RegisterRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${this.authApiBaseUrl}/register`, payload)
      .pipe(tap((response) => this.setSession(response.token, response.role)));
  }

  logout(reason: 'manual' | 'expired' | 'unauthorized' = 'manual'): void {
    localStorage.removeItem(this.tokenKey);
    localStorage.removeItem(this.roleKey);
    this.clearTokenExpiryTimer();

    const queryParams = reason === 'manual' ? undefined : { reason };
    void this.router.navigate(['/login'], { queryParams });
  }

  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  getValidToken(): string | null {
    const token = this.getToken();
    if (!token) {
      return null;
    }

    if (this.isTokenExpired(token)) {
      this.logout('expired');
      return null;
    }

    return token;
  }

  getValidTokenWithoutRedirect(): string | null {
    const token = this.getToken();
    if (!token) {
      return null;
    }

    if (this.isTokenExpired(token)) {
      return null;
    }

    return token;
  }

  getRole(): string | null {
    return localStorage.getItem(this.roleKey);
  }

  getUserId(): number | null {
    const token = this.getValidTokenWithoutRedirect();
    if (!token) {
      return null;
    }

    try {
      const payloadPart = this.decodeJwtPayloadPart(token);
      if (!payloadPart) {
        return null;
      }

      const payload = JSON.parse(payloadPart) as Record<string, unknown>;
      const rawId =
        payload['nameid'] ??
        payload['sub'] ??
        payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'];

      const parsed = Number(rawId);
      return Number.isFinite(parsed) ? parsed : null;
    } catch {
      return null;
    }
  }

  isOrganizer(): boolean {
    return this.getRole() === 'Organizer';
  }

  isAuthenticated(): boolean {
    return !!this.getValidTokenWithoutRedirect();
  }

  isTokenExpired(token: string): boolean {
    try {
      const payloadPart = this.decodeJwtPayloadPart(token);
      if (!payloadPart) {
        return true;
      }

      const payload = JSON.parse(payloadPart) as { exp?: number };
      if (!payload.exp) {
        return true;
      }

      return Date.now() >= payload.exp * 1000;
    } catch {
      return true;
    }
  }

  private setSession(token: string, role: string): void {
    localStorage.setItem(this.tokenKey, token);
    localStorage.setItem(this.roleKey, role);
    this.scheduleTokenExpiry(token);
  }

  private restoreSessionTimer(): void {
    const token = this.getToken();
    if (!token) {
      return;
    }

    if (this.isTokenExpired(token)) {
      localStorage.removeItem(this.tokenKey);
      localStorage.removeItem(this.roleKey);
      return;
    }

    this.scheduleTokenExpiry(token);
  }

  private scheduleTokenExpiry(token: string): void {
    this.clearTokenExpiryTimer();

    try {
      const payloadPart = this.decodeJwtPayloadPart(token);
      if (!payloadPart) {
        return;
      }

      const payload = JSON.parse(payloadPart) as { exp?: number };
      if (!payload.exp) {
        return;
      }

      const expiresAtMs = payload.exp * 1000;
      const ttlMs = Math.max(expiresAtMs - Date.now(), 0);

      this.tokenExpiryTimer = setTimeout(() => {
        this.logout('expired');
      }, ttlMs);
    } catch {
      this.logout('expired');
    }
  }

  private decodeJwtPayloadPart(token: string): string | null {
    const part = token.split('.')[1];
    if (!part) {
      return null;
    }

    const base64 = part.replace(/-/g, '+').replace(/_/g, '/');
    const padded = base64.padEnd(base64.length + ((4 - (base64.length % 4)) % 4), '=');

    return atob(padded);
  }

  private clearTokenExpiryTimer(): void {
    if (this.tokenExpiryTimer) {
      clearTimeout(this.tokenExpiryTimer);
      this.tokenExpiryTimer = null;
    }
  }
}
