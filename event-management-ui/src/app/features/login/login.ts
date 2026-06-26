import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs/operators';

import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login implements OnInit {
  private readonly fb = inject(FormBuilder);

  protected readonly form = this.fb.nonNullable.group({
    identifier: ['', [Validators.required, Validators.minLength(3)]],
    password: ['', [Validators.required]],
  });

  protected submitting = false;
  protected errorMessage = '';
  protected infoMessage = '';

  constructor(
    private readonly authService: AuthService,
    private readonly router: Router,
    private readonly route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    this.route.queryParamMap.subscribe((params) => {
      const reason = params.get('reason');
      if (reason === 'expired') {
        this.infoMessage = 'Your session expired. Please sign in again.';
      } else if (reason === 'unauthorized') {
        this.infoMessage = 'Please sign in to continue.';
      } else {
        this.infoMessage = '';
      }
    });
  }

  protected submit(): void {
    if (this.form.invalid || this.submitting) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting = true;
    this.errorMessage = '';

    this.authService
      .login(this.form.getRawValue())
      .pipe(finalize(() => (this.submitting = false)))
      .subscribe({
        next: () => {
          void this.router.navigate(['/events']);
        },
        error: (error) => {
          this.errorMessage = this.resolveApiErrorMessage(error);
        },
      });
  }

  private resolveApiErrorMessage(error: unknown): string {
    const fallback = 'Login failed. Please check your username/email and password.';
    const maybeError = error as {
      error?: {
        message?: string;
        title?: string;
        errors?: Record<string, string[]>;
      };
    };

    if (maybeError?.error?.message) {
      return maybeError.error.message;
    }

    if (maybeError?.error?.errors) {
      const validationMessages = Object.values(maybeError.error.errors)
        .flatMap((messages) => messages)
        .filter((message) => !!message);

      if (validationMessages.length > 0) {
        return validationMessages.join(' ');
      }
    }

    if (maybeError?.error?.title) {
      return maybeError.error.title;
    }

    return fallback;
  }
}
