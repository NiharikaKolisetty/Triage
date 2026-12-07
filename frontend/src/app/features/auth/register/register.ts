import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/auth.service';
import { getErrorMessage } from '../../../core/http-error';
import {
  GMAIL_ERROR,
  GMAIL_PATTERN,
  STRONG_PASSWORD_ERROR,
  STRONG_PASSWORD_PATTERN,
  fieldsMatch,
} from '../../../core/validators';

@Component({
  selector: 'app-register',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './register.html',
})
export class Register {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  readonly gmailError = GMAIL_ERROR;
  readonly passwordError = STRONG_PASSWORD_ERROR;

  readonly form = this.fb.group(
    {
      name: ['', [Validators.maxLength(120), Validators.pattern(/^$|^\s*\S.*\S\s*$/)]],
      email: ['', [Validators.required, Validators.maxLength(256), Validators.pattern(GMAIL_PATTERN)]],
      password: ['', [Validators.required, Validators.pattern(STRONG_PASSWORD_PATTERN)]],
      confirmPassword: ['', [Validators.required]],
    },
    { validators: fieldsMatch('password', 'confirmPassword') },
  );

  readonly submitting = signal(false);
  readonly errorMessage = signal<string | null>(null);

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { name, email, password } = this.form.getRawValue();
    this.submitting.set(true);
    this.errorMessage.set(null);

    this.auth.register({ name: name.trim() || undefined, email, password }).subscribe({
      next: () => {
        void this.router.navigate(['/login'], { queryParams: { registered: 'true' } });
      },
      error: (error: unknown) => {
        this.errorMessage.set(getErrorMessage(error));
        this.submitting.set(false);
      },
    });
  }
}
