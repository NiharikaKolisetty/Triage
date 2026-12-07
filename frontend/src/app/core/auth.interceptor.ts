import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { environment } from '../../environments/environment';
import { AuthService } from './auth.service';

/** Endpoints that never need a token (and where a 401 just means "wrong credentials"). */
const PUBLIC_PATHS = ['/login', '/register', '/forgot-password', '/reset-password'];

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);

  // Only talk to our own API: never send the token to other sites.
  const isApiCall = req.url.startsWith(`${environment.apiBaseUrl}/api/`);
  const isPublic = PUBLIC_PATHS.some((path) => req.url.endsWith(path));

  const token = auth.token();
  const shouldAttach = isApiCall && !isPublic && token !== null && auth.isLoggedIn();
  const request = shouldAttach
    ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
    : req;

  return next(request).pipe(
    catchError((error: unknown) => {
      if (
        error instanceof HttpErrorResponse &&
        error.status === 401 &&
        isApiCall &&
        !isPublic
      ) {
        // Token expired or rejected: clear it and send the user to the login page.
        auth.logout({ sessionExpired: true });
      }
      return throwError(() => error);
    }),
  );
};
