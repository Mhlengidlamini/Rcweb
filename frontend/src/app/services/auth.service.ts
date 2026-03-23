import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { BehaviorSubject, Observable, of, shareReplay } from 'rxjs';
import { catchError, tap } from 'rxjs/operators';
import { ApiService, LoginRequest, MeResponse, RegisterRequest } from './api.service';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly userState = new BehaviorSubject<MeResponse | null>(null);
  readonly user$ = this.userState.asObservable();
  private sessionLoaded = false;
  private sessionLoad$?: Observable<MeResponse | null>;

  constructor(private readonly api: ApiService, private readonly router: Router) {}

  get currentUser(): MeResponse | null {
    return this.userState.value;
  }

  isAuthenticated(): boolean {
    return !!this.currentUser;
  }

  isAdmin(): boolean {
    return this.currentUser?.roles?.includes('SuperAdmin') ?? false;
  }

  loadSession(): Observable<MeResponse | null> {
    // Reuse the same HTTP call when multiple guards/components ask for auth info at once.
    if (this.sessionLoad$) return this.sessionLoad$;

    this.sessionLoad$ = this.api.me().pipe(
      tap((u) => this.userState.next(u)),
      tap(() => (this.sessionLoaded = true)),
      catchError(() => {
        this.userState.next(null);
        this.sessionLoaded = true;
        return of(null);
      }),
      shareReplay(1)
    );

    return this.sessionLoad$;
  }

  ensureSessionLoaded(): Observable<MeResponse | null> {
    if (this.sessionLoaded) return of(this.currentUser);
    return this.loadSession();
  }

  login(payload: LoginRequest): Observable<{ message: string; portal: 'admin' | 'student' }> {
    return this.api.login(payload).pipe(
      tap(() => {
        this.loadSession().subscribe((u) => {
          if (!u) return;
          const target = u.portal === 'admin' ? '/admin-portal' : '/student-portal';
          this.router.navigate([target]);
        });
      })
    );
  }

  register(payload: RegisterRequest): Observable<{ message: string; errors?: string[] }> {
    return this.api.register(payload);
  }

  logout(): void {
    this.api.logout().subscribe({
      next: () => {
        this.userState.next(null);
        this.router.navigate(['/login']);
      },
      error: () => {
        this.userState.next(null);
        this.router.navigate(['/login']);
      }
    });
  }
}
