import { Component, OnInit } from '@angular/core';
import { AuthService } from './services/auth.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent implements OnInit {
  constructor(public readonly auth: AuthService) {}

  ngOnInit(): void {
    this.auth.loadSession().subscribe();
  }

  logout(): void {
    this.auth.logout();
  }
}
