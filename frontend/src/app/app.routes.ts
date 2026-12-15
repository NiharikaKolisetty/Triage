import { Routes } from '@angular/router';
import { ForgotPassword } from './auth/forgot-password';
import { Login } from './auth/login';
import { Register } from './auth/register';
import { ResetPassword } from './auth/reset-password';
import { Home } from './auth/home';
import { authGuard } from './auth/auth.guard';

export const routes: Routes = [
  { path: 'login', component: Login },
  { path: 'register', component: Register },
  { path: 'forgot-password', component: ForgotPassword },
  { path: 'reset-password', component: ResetPassword },
  { path: 'home', component: Home, canActivate: [authGuard] },
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: '**', redirectTo: 'login' }
];