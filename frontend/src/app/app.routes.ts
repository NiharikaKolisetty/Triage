import { Routes } from '@angular/router';
import { ForgotPassword } from './auth/forgot-password';
import { Login } from './auth/login';
import { Register } from './auth/register';
import { ResetPassword } from './auth/reset-password';

export const routes: Routes = [
  { path: 'login', component: Login },
  { path: 'register', component: Register },
  { path: 'forgot-password', component: ForgotPassword },
  { path: 'reset-password', component: ResetPassword },
  { path: '', redirectTo: 'login', pathMatch: 'full' }
];