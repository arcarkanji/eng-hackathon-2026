import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthSession, LoginRequest, LoginResponse } from '../models/login.models';

const SESSION_KEY = 'askhr.session';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${environment.apiBaseUrl}/auth/login`, request)
      .pipe(tap((response) => this.saveSession(response)));
  }

  logout(): void {
    sessionStorage.removeItem(SESSION_KEY);
    void this.router.navigate(['/login']);
  }

  getSession(): AuthSession | null {
    const raw = sessionStorage.getItem(SESSION_KEY);
    if (!raw) {
      return null;
    }

    try {
      const session = JSON.parse(raw) as AuthSession;
      if (new Date(session.expiresAt) <= new Date()) {
        sessionStorage.removeItem(SESSION_KEY);
        return null;
      }
      return session;
    } catch {
      sessionStorage.removeItem(SESSION_KEY);
      return null;
    }
  }

  getAccessToken(): string | null {
    return this.getSession()?.accessToken ?? null;
  }

  isAuthenticated(): boolean {
    return this.getSession() !== null;
  }

  private saveSession(response: LoginResponse): void {
    const session: AuthSession = {
      accessToken: response.accessToken,
      expiresAt: response.expiresAt,
      displayName: response.displayName,
      employeeId: response.employeeId
    };
    sessionStorage.setItem(SESSION_KEY, JSON.stringify(session));
  }
}
