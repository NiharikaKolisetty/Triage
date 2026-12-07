import { DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { AuthService } from '../../core/auth.service';
import { USER_ROLE_LABELS, User } from '../../core/auth.models';
import { getErrorMessage } from '../../core/http-error';

@Component({
  selector: 'app-home',
  imports: [DatePipe],
  templateUrl: './home.html',
})
export class Home implements OnInit {
  private readonly auth = inject(AuthService);

  readonly user = this.auth.user;
  readonly expiresAt = this.auth.expiresAt;
  readonly roleLabels = USER_ROLE_LABELS;

  // Loaded from the protected API endpoint, to prove the token works end to end.
  readonly profile = signal<User | null>(null);
  readonly profileError = signal<string | null>(null);

  ngOnInit(): void {
    const current = this.auth.user();
    if (!current) {
      return;
    }

    this.auth.getUser(current.userId).subscribe({
      next: (profile) => this.profile.set(profile),
      error: (error: unknown) => this.profileError.set(getErrorMessage(error)),
    });
  }

  logout(): void {
    this.auth.logout();
  }
}
