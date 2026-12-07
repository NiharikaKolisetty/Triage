import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { environment } from '../../environments/environment';
import { AuthResponse, UserRole } from './auth.models';
import { AuthService } from './auth.service';

const STORAGE_KEY = 'triage.session';
const LOGIN_URL = `${environment.apiBaseUrl}/api/Auth/login`;

function loginResponse(expiresAt: string): AuthResponse {
  return {
    accessToken: 'token-123',
    expiresAt,
    user: { userId: 1, name: 'Alice', email: 'alice@gmail.com', role: UserRole.Customer, departmentId: null },
  };
}

function createService(): { service: AuthService; http: HttpTestingController } {
  TestBed.configureTestingModule({
    providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
  });
  return { service: TestBed.inject(AuthService), http: TestBed.inject(HttpTestingController) };
}

describe('AuthService', () => {
  beforeEach(() => localStorage.clear());

  it('stores the session in localStorage after login', () => {
    // Arrange
    const { service, http } = createService();
    const expiresAt = new Date(Date.now() + 60_000).toISOString();

    // Act
    service.login({ email: 'alice@gmail.com', password: 'Str0ng!Pass1' }).subscribe();
    http.expectOne(LOGIN_URL).flush(loginResponse(expiresAt));

    // Assert
    expect(service.isLoggedIn()).toBe(true);
    expect(service.token()).toBe('token-123');
    expect(service.user()?.email).toBe('alice@gmail.com');
    expect(localStorage.getItem(STORAGE_KEY)).toContain('token-123');
  });

  it('clears the session on logout', () => {
    // Arrange
    const { service, http } = createService();
    service.login({ email: 'alice@gmail.com', password: 'Str0ng!Pass1' }).subscribe();
    http.expectOne(LOGIN_URL).flush(loginResponse(new Date(Date.now() + 60_000).toISOString()));

    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);

    // Act
    service.logout();

    // Assert
    expect(service.isLoggedIn()).toBe(false);
    expect(service.token()).toBeNull();
    expect(localStorage.getItem(STORAGE_KEY)).toBeNull();
    expect(navigate).toHaveBeenCalledWith(['/login'], { queryParams: {} });
  });

  it('restores a valid session from localStorage on startup', () => {
    // Arrange
    const session = loginResponse(new Date(Date.now() + 60_000).toISOString());
    localStorage.setItem(STORAGE_KEY, JSON.stringify(session));

    // Act
    const { service } = createService();

    // Assert
    expect(service.isLoggedIn()).toBe(true);
    expect(service.user()?.name).toBe('Alice');
  });

  it('ignores and removes an expired session from localStorage', () => {
    // Arrange
    const session = loginResponse(new Date(Date.now() - 60_000).toISOString());
    localStorage.setItem(STORAGE_KEY, JSON.stringify(session));

    // Act
    const { service } = createService();

    // Assert
    expect(service.isLoggedIn()).toBe(false);
    expect(localStorage.getItem(STORAGE_KEY)).toBeNull();
  });

  it('ignores corrupted data in localStorage', () => {
    // Arrange
    localStorage.setItem(STORAGE_KEY, '{not valid json');

    // Act
    const { service } = createService();

    // Assert
    expect(service.isLoggedIn()).toBe(false);
  });
});
