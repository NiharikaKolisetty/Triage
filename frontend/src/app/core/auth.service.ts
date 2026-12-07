import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { environment } from '../../environments/environment';
import {
  AuthResponse,
  ForgotPasswordRequest,
  ForgotPasswordResponse,
  LoginRequest,
  MessageResponse,
  RegisterRequest,
  ResetPasswordRequest,
  Session,
  User,
} from './auth.models';

const STORAGE_KEY = 'triage.session';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly baseUrl = `${environment.apiBaseUrl}/api/Auth`;

  private readonly session = signal<Session | null>(this.loadSession());

  readonly user = computed<User | null>(() => this.session()?.user ?? null);
  readonly token = computed<string | null>(() => this.session()?.accessToken ?? null);
  readonly expiresAt = computed<string | null>(() => this.session()?.expiresAt ?? null);

  /** Checked at call time, so it notices when the token has expired. */
  isLoggedIn(): boolean {
    const current = this.session();
    return current !== null && new Date(current.expiresAt).getTime() > Date.now();
  }

  login(request: LoginRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${this.baseUrl}/login`, request)
      .pipe(tap((response) => this.saveSession(response)));
  }

  register(request: RegisterRequest): Observable<User> {
    return this.http.post<User>(`${this.baseUrl}/register`, request);
  }

  forgotPassword(request: ForgotPasswordRequest): Observable<ForgotPasswordResponse> {
    return this.http.post<ForgotPasswordResponse>(`${this.baseUrl}/forgot-password`, request);
  }

  resetPassword(request: ResetPasswordRequest): Observable<MessageResponse> {
    return this.http.post<MessageResponse>(`${this.baseUrl}/reset-password`, request);
  }

  getUser(userId: number): Observable<User> {
    return this.http.get<User>(`${this.baseUrl}/users/${userId}`);
  }

  logout(options: { sessionExpired?: boolean } = {}): void {
    this.clearSession();
    void this.router.navigate(['/login'], {
      queryParams: options.sessionExpired ? { sessionExpired: 'true' } : {},
    });
  }

  private saveSession(response: AuthResponse): void {
    const session: Session = {
      accessToken: response.accessToken,
      expiresAt: response.expiresAt,
      user: response.user,
    };
    this.session.set(session);
    try {
      localStorage.setItem(STORAGE_KEY, JSON.stringify(session));
    } catch {
      // Storage can be blocked (private mode, quota). The in-memory session still works.
    }
  }

  private clearSession(): void {
    this.session.set(null);
    try {
      localStorage.removeItem(STORAGE_KEY);
    } catch {
      // ignore
    }
  }

  private loadSession(): Session | null {
    try {
      const raw = localStorage.getItem(STORAGE_KEY);
      if (!raw) {
        return null;
      }

      const parsed: unknown = JSON.parse(raw);
      if (!this.isSession(parsed) || new Date(parsed.expiresAt).getTime() <= Date.now()) {
        localStorage.removeItem(STORAGE_KEY);
        return null;
      }

      return parsed;
    } catch {
      return null;
    }
  }

  private isSession(value: unknown): value is Session {
    if (typeof value !== 'object' || value === null) {
      return false;
    }
    const candidate = value as Partial<Session>;
    return (
      typeof candidate.accessToken === 'string' &&
      typeof candidate.expiresAt === 'string' &&
      typeof candidate.user === 'object' &&
      candidate.user !== null
    );
  }
}
