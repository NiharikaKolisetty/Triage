import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { environment } from '../../environments/environment';
import { UserRole } from './auth.models';
import { authInterceptor } from './auth.interceptor';

const API = `${environment.apiBaseUrl}/api/Auth`;

function setup(session: { expiresAt: string } | null): { http: HttpClient; controller: HttpTestingController; router: Router } {
  localStorage.clear();
  if (session) {
    localStorage.setItem(
      'triage.session',
      JSON.stringify({
        accessToken: 'token-123',
        expiresAt: session.expiresAt,
        user: { userId: 1, name: 'Alice', email: 'alice@gmail.com', role: UserRole.Customer, departmentId: null },
      }),
    );
  }

  TestBed.configureTestingModule({
    providers: [
      provideRouter([]),
      provideHttpClient(withInterceptors([authInterceptor])),
      provideHttpClientTesting(),
    ],
  });

  return {
    http: TestBed.inject(HttpClient),
    controller: TestBed.inject(HttpTestingController),
    router: TestBed.inject(Router),
  };
}

const inOneMinute = () => new Date(Date.now() + 60_000).toISOString();

describe('authInterceptor', () => {
  it('adds the Bearer token to protected API calls', () => {
    // Arrange
    const { http, controller } = setup({ expiresAt: inOneMinute() });

    // Act
    http.get(`${API}/users/1`).subscribe();

    // Assert
    const req = controller.expectOne(`${API}/users/1`);
    expect(req.request.headers.get('Authorization')).toBe('Bearer token-123');
    req.flush({});
  });

  it('does not add the token to public endpoints like login', () => {
    // Arrange
    const { http, controller } = setup({ expiresAt: inOneMinute() });

    // Act
    http.post(`${API}/login`, {}).subscribe();

    // Assert
    const req = controller.expectOne(`${API}/login`);
    expect(req.request.headers.has('Authorization')).toBe(false);
    req.flush({});
  });

  it('never sends the token to other websites', () => {
    // Arrange
    const { http, controller } = setup({ expiresAt: inOneMinute() });

    // Act
    http.get('https://example.com/api/data').subscribe();

    // Assert
    const req = controller.expectOne('https://example.com/api/data');
    expect(req.request.headers.has('Authorization')).toBe(false);
    req.flush({});
  });

  it('logs out and redirects to login when a protected call returns 401', () => {
    // Arrange
    const { http, controller, router } = setup({ expiresAt: inOneMinute() });
    const navigate = vi.spyOn(router, 'navigate').mockResolvedValue(true);

    // Act
    http.get(`${API}/users/1`).subscribe({ error: () => undefined });
    controller.expectOne(`${API}/users/1`).flush({}, { status: 401, statusText: 'Unauthorized' });

    // Assert
    expect(localStorage.getItem('triage.session')).toBeNull();
    expect(navigate).toHaveBeenCalledWith(['/login'], { queryParams: { sessionExpired: 'true' } });
  });

  it('does not log out when login itself returns 401 (wrong password)', () => {
    // Arrange
    const { http, controller, router } = setup(null);
    const navigate = vi.spyOn(router, 'navigate').mockResolvedValue(true);

    // Act
    http.post(`${API}/login`, {}).subscribe({ error: () => undefined });
    controller.expectOne(`${API}/login`).flush({ message: 'Invalid email or password.' }, { status: 401, statusText: 'Unauthorized' });

    // Assert
    expect(navigate).not.toHaveBeenCalled();
  });
});
