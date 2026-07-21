import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, map, Observable, tap } from 'rxjs';
import { Router } from '@angular/router';
import {
  AuthSession,
  LoginRequest,
  LoginResponse,
} from '../models/auth.models';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly storageKey = 'estudiantes.auth.session';
  private readonly sessionSubject = new BehaviorSubject<AuthSession | null>(
    this.readSession(),
  );

  readonly session$ = this.sessionSubject.asObservable();
  readonly isAuthenticated$ = this.session$.pipe(
    map((session) => !!session?.accessToken),
  );

  constructor(
    private readonly http: HttpClient,
    private readonly router: Router,
  ) {}

  get token(): string {
    return this.sessionSubject.value?.accessToken ?? '';
  }

  get isAuthenticated(): boolean {
    return !!this.sessionSubject.value?.accessToken;
  }

  get role(): string {
    return this.sessionSubject.value?.rol ?? '';
  }

  get isAdmin(): boolean {
    return this.role === 'Admin';
  }

  get isStudent(): boolean {
    return this.role === 'Estudiante';
  }

  get studentId(): number | null {
    return this.sessionSubject.value?.estudianteId ?? null;
  }

  login(payload: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>('/auth/login', payload).pipe(
      tap((response) => {
        this.writeSession(response);
      }),
    );
  }

  logout(navigateToLogin = true): void {
    localStorage.removeItem(this.storageKey);
    this.sessionSubject.next(null);

    if (navigateToLogin) {
      this.router.navigate(['/login']);
    }
  }

  private readSession(): AuthSession | null {
    const raw = localStorage.getItem(this.storageKey);
    if (!raw) {
      return null;
    }

    try {
      return JSON.parse(raw) as AuthSession;
    } catch {
      localStorage.removeItem(this.storageKey);
      return null;
    }
  }

  private writeSession(session: AuthSession): void {
    localStorage.setItem(this.storageKey, JSON.stringify(session));
    this.sessionSubject.next(session);
  }
}
