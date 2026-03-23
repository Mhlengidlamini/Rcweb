import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../services/api.service';

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.scss']
})
export class HomeComponent implements OnInit {
  userName = '';
  status = 'Checking session...';

  constructor(private readonly api: ApiService) {}

  ngOnInit(): void {
    this.api.me().subscribe({
      next: (user) => {
        this.userName = `${user.firstName} ${user.lastName}`.trim();
        this.status = `Signed in as ${this.userName || user.email}`;
      },
      error: () => {
        this.status = 'Not signed in';
      }
    });
  }
}
