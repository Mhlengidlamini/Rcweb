import { Component } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.scss']
})
export class RegisterComponent {
  message = '';
  loading = false;

  form = this.fb.group({
    firstName: ['', [Validators.required]],
    lastName: ['', [Validators.required]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]],
    confirmPassword: ['', [Validators.required]]
  });

  constructor(private readonly fb: FormBuilder, private readonly auth: AuthService, private readonly router: Router) {}

  submit(): void {
    if (this.form.invalid) {
      this.message = 'Please complete all required fields.';
      return;
    }

    const value = this.form.getRawValue();
    if (value.password !== value.confirmPassword) {
      this.message = 'Password and confirm password must match.';
      return;
    }

    this.loading = true;
    this.message = '';
    this.auth.register(value as any).subscribe({
      next: (res) => {
        this.message = `${res.message} Please login to continue.`;
        this.loading = false;
        this.router.navigate(['/login']);
      },
      error: (err) => {
        const errors = err?.error?.errors;
        this.message = Array.isArray(errors) ? errors.join(' ') : (err?.error?.message ?? 'Registration failed.');
        this.loading = false;
      }
    });
  }
}
