import { Component, signal } from '@angular/core';
import { NgIf } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { AuthStore } from '../../core/auth.store';

@Component({
  selector: 'app-login-page',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, NgIf],
  templateUrl: './login.page.html',
  styleUrl: './login.page.css'
})
export class LoginPage {
  protected readonly loading = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly form = new FormGroup({
    email: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.email] }),
    password: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.minLength(6)] })
  });

  constructor(
    private readonly authService: AuthService,
    private readonly authStore: AuthStore,
    private readonly router: Router
  ) {}

  submit(): void {
    if (this.form.invalid || this.loading()) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    const payload = this.form.getRawValue();
    this.authService.login(payload).subscribe({
      next: (response) => {
        this.authStore.setToken(response.token);
        this.loading.set(false);
        if (response.user.mustChangePassword) {
          this.router.navigate(['/change-password']);
        } else {
          this.router.navigate(['/clients']);
        }
      },
      error: (err) => {
        const message = err?.error ?? 'Pa gen koneksyon. Tanpri rekomanse.';
        this.error.set(typeof message === 'string' ? message : 'Pa gen koneksyon. Tanpri rekomanse.');
        this.loading.set(false);
      }
    });
  }
}
