import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, Router, RouterStateSnapshot, UrlTree, provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { UserRole } from './auth.models';
import { authGuard, guestGuard } from './auth.guard';

function seedSession(expiresAt: string): void {
  localStorage.setItem(
    'triage.session',
    JSON.stringify({
      accessToken: 'token-123',
      expiresAt,
      user: { userId: 1, name: 'Alice', email: 'alice@gmail.com', role: UserRole.Customer, departmentId: null },
    }),
  );
}

function run(guard: typeof authGuard, url = '/home'): boolean | UrlTree {
  return TestBed.runInInjectionContext(() =>
    guard({} as ActivatedRouteSnapshot, { url } as RouterStateSnapshot),
  ) as boolean | UrlTree;
}

describe('route guards', () => {
  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({ providers: [provideRouter([]), provideHttpClient()] });
  });

  it('authGuard lets a logged-in user through', () => {
    // Arrange
    seedSession(new Date(Date.now() + 60_000).toISOString());

    // Act
    const result = run(authGuard);

    // Assert
    expect(result).toBe(true);
  });

  it('authGuard redirects an anonymous user to login and remembers the page', () => {
    // Arrange (no session)
    const router = TestBed.inject(Router);

    // Act
    const result = run(authGuard, '/home');

    // Assert
    expect(router.serializeUrl(result as UrlTree)).toBe('/login?returnUrl=%2Fhome');
  });

  it('guestGuard lets an anonymous user see the login page', () => {
    // Act
    const result = run(guestGuard);

    // Assert
    expect(result).toBe(true);
  });

  it('guestGuard sends a logged-in user to home', () => {
    // Arrange
    seedSession(new Date(Date.now() + 60_000).toISOString());
    const router = TestBed.inject(Router);

    // Act
    const result = run(guestGuard);

    // Assert
    expect(router.serializeUrl(result as UrlTree)).toBe('/home');
  });
});
