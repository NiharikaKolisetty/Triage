import { Component, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from './auth.service';

@Component({
  selector: 'app-home',
  template: `
    <main class="flex min-h-screen items-center justify-center bg-slate-100 p-4">
      <section class="w-full max-w-sm space-y-3 rounded-xl bg-white p-6 shadow-lg">
        @switch (role) {
          @case ('Admin') {
            <h1 class="text-2xl font-bold text-purple-700">Hello admin</h1>
          }
          @case ('Agent') {
            <h1 class="text-2xl font-bold text-green-700">Hello agent</h1>
          }
          @case ('Customer') {
            <h1 class="text-2xl font-bold text-blue-700">Hello customer</h1>
          }
          @default {
            <h1 class="text-2xl font-bold text-slate-800">Welcome to Triage</h1>
          }
        }
        <p class="text-slate-700">{{ email }}</p>
        <p class="text-sm text-slate-500">Role: {{ role }}</p>
        <button type="button" (click)="testAdmin()"
                class="w-full rounded-lg border border-blue-700 py-2 font-semibold text-blue-700 hover:bg-blue-50">
          Test admin API
        </button>
        <p role="status" class="text-sm text-slate-700">{{ message() }}</p>
        <button type="button" (click)="logout()"
                class="w-full rounded-lg bg-blue-700 py-2 font-semibold text-white hover:bg-blue-800">
          Log out
        </button>
      </section>
    </main>
  `
})
export class Home {
  private auth = inject(AuthService);
  private router = inject(Router);

  private claims = readClaims();
  email = this.claims?.email ?? '';
  role = this.claims?.role ?? '';

  message = signal('');

  testAdmin() {
    this.message.set('');
    this.auth.adminTest().subscribe({
      next: text => this.message.set(text),
      error: err => this.message.set(
        err.status === 403 ? '403: only an admin can do this.'
        : err.status === 401 ? '401: please log in again.'
        : 'Request failed. Check that the API is running.')
    });
  }

  logout() {
    this.auth.logout();
    this.router.navigateByUrl('/login');
  }
}

/** Reads the JWT payload for display only. The API is what verifies the token. */
export function readClaims(): { email: string; role: string; exp: number } | null {
  try {
    const payload = localStorage.getItem('triage_token')!.split('.')[1];
    return JSON.parse(atob(payload.replace(/-/g, '+').replace(/_/g, '/')));
  } catch {
    return null;
  }
}