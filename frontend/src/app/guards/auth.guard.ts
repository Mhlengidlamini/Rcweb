import { Injectable } from '@angular/core';
import { CanActivate, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { Observable, map } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class AuthGuard implements CanActivate {
  constructor(private readonly auth: AuthService, private readonly router: Router) {}

  canActivate(): Observable<boolean> {
    return this.auth.ensureSessionLoaded().pipe(
      map((u) => {
        if (u) return true;
        this.router.navigate(['/login']);
        return false;
      })
    );
  }
}
