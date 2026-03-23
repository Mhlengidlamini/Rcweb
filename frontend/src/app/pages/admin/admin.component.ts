import { Component, OnInit } from '@angular/core';
import { ApiService, UserDto } from '../../services/api.service';

@Component({
  selector: 'app-admin',
  templateUrl: './admin.component.html',
  styleUrls: ['./admin.component.scss']
})
export class AdminComponent implements OnInit {
  users: UserDto[] = [];
  selectedUserId = '';
  roles: string[] = [];
  selectedRole = '';
  message = '';

  constructor(private readonly api: ApiService) {}

  ngOnInit(): void {
    this.api.adminUsers().subscribe({
      next: (res) => (this.users = res),
      error: () => (this.message = 'Failed to load users.')
    });
  }

  loadRoles(userId: string): void {
    this.selectedUserId = userId;
    this.api.userRoles(userId).subscribe({
      next: (res) => {
        this.roles = res.allRoles;
        this.selectedRole = res.currentRole ?? '';
      },
      error: () => (this.message = 'Failed to load roles.')
    });
  }

  saveRole(): void {
    if (!this.selectedUserId) return;
    this.api.updateUserRole(this.selectedUserId, this.selectedRole).subscribe({
      next: () => (this.message = 'Role updated.'),
      error: () => (this.message = 'Failed to update role.')
    });
  }
}
