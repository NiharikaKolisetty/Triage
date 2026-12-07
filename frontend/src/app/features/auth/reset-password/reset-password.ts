import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/auth.service';
import { getErrorMessage } from '../../../core/http-error';
import {
  GMAIL_ERROR,
  GMAIL_PATTERN,
  RESET_TOKEN_PATTERN,
  STRONG_PASSWORD_ERROR,
  STRONG_PASSWORD_PATTERN,
  fieldsMatch,
} from '../../../core/validators';

@Component({
  selector: 'app-reset-password',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './reset-password.html',
})
export class ResetPassword {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  readonly gmailError = GMAIL_ERROR;
  readonly passwordError = STRONG_PASSWORD_ERROR;

  readonly form = this.fb.group(
    {
      // Prefilled when the user comes from the "forgot password" page.
      email: [
        this.route.snapshot.queryParamMap.get('email') ?? '',
        [Validators.required, Validators.maxLength(256), Validators.pattern(GMAIL_PATTERN)],
      ],
      token: ['', [Validators.required, Validators.pattern(RESET_TOKEN_PATTERN)]],
      newPassword: ['', [Validators.required, Validators.pattern(STRONG_PASSWORD_PATTERN)]],
      confirmPassword: ['', [Validators.required]],
    },
    { validators: fieldsMatch('newPassword', 'confirmPassword') },
  );

  readonly submitting = signal(false);
  readonly errorMessage = signal<string | null>(null);

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { email, token, newPassword } = this.form.getRawValue();
    this.submitting.set(true);
    this.errorMessage.set(null);

    this.auth.resetPassword({ email, token: token.trim(), newPassword }).subscribe({
      next: () => {
        void this.router.navigate(['/login'], { queryParams: { passwordReset: 'true' } });
      },
      error: (error: unknown) => {
        this.errorMessage.set(getErrorMessage(error));
        this.submitting.set(false);
      },
    });
  }
}
