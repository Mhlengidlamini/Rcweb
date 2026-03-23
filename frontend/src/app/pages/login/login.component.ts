import { Component } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent {
  message = '';
  loading = false;

  form = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]],
    rememberMe: [false]
  });

  constructor(private readonly fb: FormBuilder, private readonly auth: AuthService) {}

  submit(): void {
    if (this.form.invalid) {
      this.message = 'Please provide valid login details.';
      return;
    }

    this.loading = true;
    this.message = '';
    this.auth.login(this.form.getRawValue() as { email: string; password: string; rememberMe: boolean }).subscribe({
      next: (res) => {
        this.message = res.message;
        this.loading = false;
      },
      error: (err) => {
        this.message = err?.error?.message ?? 'Login failed.';
        this.loading = false;
      }
    });
  }
}
