import { Injectable } from '@angular/core';
import { CanActivate, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { Observable, map } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class AdminGuard implements CanActivate {
  constructor(private readonly auth: AuthService, private readonly router: Router) {}

  canActivate(): Observable<boolean> {
    return this.auth.ensureSessionLoaded().pipe(
      map((u) => {
        if (!u) {
          this.router.navigate(['/login']);
          return false;
        }

        if (!this.auth.isAdmin()) {
          this.router.navigate(['/student-portal']);
          return false;
        }

        return true;
      })
    );
  }
}
