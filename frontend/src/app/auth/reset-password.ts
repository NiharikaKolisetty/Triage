import { Component, inject, signal } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from './auth.service';

// Same rule as ResetPasswordRequest.cs
const STRONG_PASSWORD = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).+$/;

function passwordsMatch(form: AbstractControl): ValidationErrors | null {
  return form.get('newPassword')?.value === form.get('confirmPassword')?.value
    ? null
    : { mismatch: true };
}

@Component({
  selector: 'app-reset-password',
  imports: [ReactiveFormsModule, RouterLink],
  template: `
    <main class="flex min-h-screen items-center justify-center bg-slate-100 p-4">
      <form [formGroup]="form" (ngSubmit)="submit()" novalidate class="w-full max-w-sm space-y-2 rounded-xl bg-white p-6 shadow-lg">
        <h1 class="mb-4 text-2xl font-bold text-slate-800">Reset password</h1>

        <label class="block pt-2 text-sm font-semibold text-slate-700" for="email">Email</label>
        <input class="w-full rounded-lg border border-slate-300 px-3 py-2 focus:border-blue-600 focus:outline-none focus:ring-2 focus:ring-blue-200" id="email" type="email" formControlName="email" autocomplete="email">
        @if (show('email')) { <small class="block text-red-700">Enter your email address.</small> }

        <label class="block pt-2 text-sm font-semibold text-slate-700" for="token">Token from the email</label>
        <input class="w-full rounded-lg border border-slate-300 px-3 py-2 focus:border-blue-600 focus:outline-none focus:ring-2 focus:ring-blue-200" id="token" formControlName="token" autocomplete="off">
        @if (show('token')) { <small class="block text-red-700">Paste the reset token.</small> }

        <label class="block pt-2 text-sm font-semibold text-slate-700" for="newPassword">New password</label>
        <input class="w-full rounded-lg border border-slate-300 px-3 py-2 focus:border-blue-600 focus:outline-none focus:ring-2 focus:ring-blue-200" id="newPassword" type="password" formControlName="newPassword" autocomplete="new-password">
        @if (show('newPassword')) {
          <small class="block text-red-700">Use 8 to 100 characters with an uppercase letter, a lowercase letter, a number and a special character.</small>
        }

        <label class="block pt-2 text-sm font-semibold text-slate-700" for="confirm">Confirm new password</label>
        <input class="w-full rounded-lg border border-slate-300 px-3 py-2 focus:border-blue-600 focus:outline-none focus:ring-2 focus:ring-blue-200" id="confirm" type="password" formControlName="confirmPassword" autocomplete="new-password">
        @if (form.controls.confirmPassword.touched && form.hasError('mismatch')) {
          <small class="block text-red-700">Passwords do not match.</small>
        }

        <button type="submit" [disabled]="loading()" class="mt-4 w-full rounded-lg bg-blue-700 py-2 font-semibold text-white hover:bg-blue-800 disabled:cursor-wait disabled:opacity-60">
          {{ loading() ? 'Saving…' : 'Reset password' }}
        </button>

        <p role="status" class="pt-2 text-sm text-slate-700">{{ message() }}</p>
        <p class="text-sm"><a class="font-semibold text-blue-700 underline" routerLink="/login">Back to login</a></p>
      </form>
    </main>
  `
})
export class ResetPassword {
  private auth = inject(AuthService);
  private fb = inject(FormBuilder);

  loading = signal(false);
  message = signal('');

  form = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    token: ['', Validators.required],
    newPassword: ['', [Validators.required, Validators.minLength(8), Validators.maxLength(100),
                       Validators.pattern(STRONG_PASSWORD)]],
    confirmPassword: ['', Validators.required]
  }, { validators: passwordsMatch });

  show(field: 'email' | 'token' | 'newPassword') {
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

    const { confirmPassword, ...request } = this.form.getRawValue();

    this.auth.resetPassword(request).subscribe({
      next: () => {
        this.loading.set(false);
        this.form.reset();
        this.message.set('Password updated. You can now log in.');
      },
      error: err => {
        this.loading.set(false);
        this.message.set(err.status === 400
          ? 'Invalid or expired token. Request a new one.'
          : 'Reset failed. Check that the API is running, then try again.');
      }
    });
  }
}