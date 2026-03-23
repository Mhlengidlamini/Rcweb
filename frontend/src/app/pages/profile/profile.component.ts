import { Component, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { ApiService } from '../../services/api.service';

@Component({
  selector: 'app-profile',
  templateUrl: './profile.component.html',
  styleUrls: ['./profile.component.scss']
})
export class ProfileComponent implements OnInit {
  message = '';

  form = this.fb.group({
    fullName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    phone: ['']
  });

  constructor(private readonly fb: FormBuilder, private readonly api: ApiService) {}

  ngOnInit(): void {
    this.api.profile().subscribe({
      next: (p) => this.form.patchValue(p),
      error: () => (this.message = 'Please login to view profile.')
    });
  }

  save(): void {
    if (this.form.invalid) return;
    this.api.updateProfile(this.form.getRawValue() as any).subscribe({
      next: () => (this.message = 'Profile updated.'),
      error: () => (this.message = 'Failed to update profile.')
    });
  }
}
