import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { readClaims } from './home';

export const authGuard: CanActivateFn = () => {
  const claims = readClaims();

  // exp is in seconds; Date.now() is in milliseconds
  if (claims && claims.exp * 1000 > Date.now()) return true;

  return inject(Router).createUrlTree(['/login']);
};