import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../core/auth.service';
import { getErrorMessage } from '../../../core/http-error';
import { GMAIL_ERROR, GMAIL_PATTERN } from '../../../core/validators';

@Component({
  selector: 'app-forgot-password',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './forgot-password.html',
})
export class ForgotPassword {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly auth = inject(AuthService);

  readonly gmailError = GMAIL_ERROR;

  readonly form = this.fb.group({
    email: ['', [Validators.required, Validators.maxLength(256), Validators.pattern(GMAIL_PATTERN)]],
  });

  readonly submitting = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly successMessage = signal<string | null>(null);
  readonly submittedEmail = signal('');

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { email } = this.form.getRawValue();
    this.submitting.set(true);
    this.errorMessage.set(null);

    this.auth.forgotPassword({ email }).subscribe({
      next: (response) => {
        // The API gives the same answer whether or not the email exists.
        this.submittedEmail.set(email);
        this.successMessage.set(response.message);
        this.submitting.set(false);
      },
      error: (error: unknown) => {
        this.errorMessage.set(getErrorMessage(error));
        this.submitting.set(false);
      },
    });
  }
}
