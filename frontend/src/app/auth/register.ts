import { Component, inject, signal } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from './auth.service';

// Same rules as RegisterRequest.cs
const GMAIL = /^[a-z0-9._%+-]+@gmail\.com$/i;
const STRONG_PASSWORD = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).+$/;

function passwordsMatch(form: AbstractControl): ValidationErrors | null {
  return form.get('password')?.value === form.get('confirmPassword')?.value
    ? null
    : { mismatch: true };
}

@Component({
  selector: 'app-register',
  imports: [ReactiveFormsModule, RouterLink],
  template: `
    <main class="flex min-h-screen items-center justify-center bg-slate-100 p-4">
    <form [formGroup]="form" (ngSubmit)="submit()" novalidate
          class="w-full max-w-sm space-y-2 rounded-xl bg-white p-6 shadow-lg">
      <h1 class="mb-4 text-2xl font-bold text-slate-800">Create your Triage account</h1>

      <label class="block pt-2 text-sm font-semibold text-slate-700" for="name">Name (optional)</label>
      <input class="w-full rounded-lg border border-slate-300 px-3 py-2 focus:border-blue-600 focus:outline-none focus:ring-2 focus:ring-blue-200" id="name" formControlName="name" autocomplete="name" maxlength="100">

      <label class="block pt-2 text-sm font-semibold text-slate-700" for="email">Email</label>
      <input class="w-full rounded-lg border border-slate-300 px-3 py-2 focus:border-blue-600 focus:outline-none focus:ring-2 focus:ring-blue-200" id="email" type="email" formControlName="email" autocomplete="email">
      @if (show('email')) { <small class="block text-red-700">Enter a valid &#64;gmail.com address.</small> }

      <label class="block pt-2 text-sm font-semibold text-slate-700" for="password">Password</label>
      <input class="w-full rounded-lg border border-slate-300 px-3 py-2 focus:border-blue-600 focus:outline-none focus:ring-2 focus:ring-blue-200" id="password" type="password" formControlName="password" autocomplete="new-password">
      @if (show('password')) {
        <small class="block text-red-700">Use 8 to 100 characters with an uppercase letter, a lowercase letter, a number and a special character.</small>
      }

      <label class="block pt-2 text-sm font-semibold text-slate-700" for="confirm">Confirm password</label>
      <input class="w-full rounded-lg border border-slate-300 px-3 py-2 focus:border-blue-600 focus:outline-none focus:ring-2 focus:ring-blue-200" id="confirm" type="password" formControlName="confirmPassword" autocomplete="new-password">
      @if (form.controls.confirmPassword.touched && form.hasError('mismatch')) {
        <small class="block text-red-700">Passwords do not match.</small>
      }

      <button type="submit"
              class="mt-4 w-full rounded-lg bg-blue-700 py-2 font-semibold text-white hover:bg-blue-800 disabled:cursor-wait disabled:opacity-60" [disabled]="loading()">
        {{ loading() ? 'Registering…' : 'Register' }}
      </button>

      <p role="status" class="pt-2 text-sm text-slate-700">{{ message() }}</p>
      <p class="text-sm text-slate-600">Already registered? <a class="font-semibold text-blue-700 underline" routerLink="/login">Log in</a></p>
    </form>
    </main>
  `
})
export class Register {
  private auth = inject(AuthService);
  private fb = inject(FormBuilder);
  private router = inject(Router);

  loading = signal(false);
  message = signal('');

  form = this.fb.nonNullable.group({
    name: ['', Validators.maxLength(100)],
    email: ['', [Validators.required, Validators.pattern(GMAIL)]],
    password: ['', [Validators.required, Validators.minLength(8), Validators.maxLength(100),
                    Validators.pattern(STRONG_PASSWORD)]],
    confirmPassword: ['', Validators.required]
  }, { validators: passwordsMatch });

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

    // confirmPassword is only for the browser; the API does not need it
    const { confirmPassword, ...request } = this.form.getRawValue();

    this.auth.register(request).subscribe({
      next: () => {
        this.loading.set(false);
        this.form.reset();
        this.message.set('Registered successfully. Redirecting to login…');
        setTimeout(() => this.router.navigateByUrl('/login'), 1500);
      },
      error: err => {
        this.loading.set(false);
        this.message.set(
          err.status === 409 ? 'This email is already registered.'
          : err.status === 400 ? 'Please check your details and try again.'
          : 'Registration failed. Check that the API is running, then try again.');
      }
    });
  }
}