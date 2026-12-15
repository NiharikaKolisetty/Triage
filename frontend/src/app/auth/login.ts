import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from './auth.service';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, RouterLink],
  template: `
    <main class="flex min-h-screen items-center justify-center bg-slate-100 p-4">
    <form [formGroup]="form" (ngSubmit)="submit()" novalidate
          class="w-full max-w-sm space-y-2 rounded-xl bg-white p-6 shadow-lg">
      <h1 class="mb-4 text-2xl font-bold text-slate-800">Log in to Triage</h1>

      <label class="block pt-2 text-sm font-semibold text-slate-700" for="email">Email</label>
      <input class="w-full rounded-lg border border-slate-300 px-3 py-2 focus:border-blue-600 focus:outline-none focus:ring-2 focus:ring-blue-200" id="email" type="email" formControlName="email" autocomplete="email">
      @if (show('email')) { <small class="block text-red-700">Enter your email address.</small> }

      <label class="block pt-2 text-sm font-semibold text-slate-700" for="password">Password</label>
      <input class="w-full rounded-lg border border-slate-300 px-3 py-2 focus:border-blue-600 focus:outline-none focus:ring-2 focus:ring-blue-200" id="password" type="password" formControlName="password" autocomplete="current-password">
      @if (show('password')) { <small class="block text-red-700">Enter your password.</small> }

      <p class="text-right text-sm"><a class="font-semibold text-blue-700 underline" routerLink="/forgot-password">Forgot password?</a></p>

      <button type="submit"
              class="mt-4 w-full rounded-lg bg-blue-700 py-2 font-semibold text-white hover:bg-blue-800 disabled:cursor-wait disabled:opacity-60" [disabled]="loading()">
        {{ loading() ? 'Logging in…' : 'Log in' }}
      </button>

      <p role="status" class="pt-2 text-sm text-slate-700">{{ message() }}</p>
      <p class="text-sm text-slate-600">New here? <a class="font-semibold text-blue-700 underline" routerLink="/register">Create an account</a></p>
    </form>
    </main>
  `
})
export class Login {
  private auth = inject(AuthService);
  private fb = inject(FormBuilder);

  loading = signal(false);
  message = signal('');

  form = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required]
  });

  show(field: 'email' | 'password') {
    const control = this.form.controls[field];
    return control.touched && control.invalid;
  }

  submit() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading.set(true);
    this.message.set('');

    this.auth.login(this.form.getRawValue()).subscribe({
      next: response => {
        this.loading.set(false);
        this.form.reset();
        this.message.set(`Logged in as ${response.email} (${response.role}).`);
      },
      error: err => {
        this.loading.set(false);
        this.message.set(err.status === 401
          ? 'Invalid email or password.'
          : 'Login failed. Check that the API is running, then try again.');
      }
    });
  }
}