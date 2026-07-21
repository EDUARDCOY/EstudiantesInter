import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { Observable } from 'rxjs';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { AuthSession } from './core/models/auth.models';
import { AuthService } from './core/services/auth.service';
import { LoadingService } from './core/services/loading.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    CommonModule,
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    MatToolbarModule,
    MatButtonModule,
    MatIconModule,
    MatProgressBarModule,
  ],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss',
})
export class AppComponent {
  readonly isLoading$: Observable<boolean>;
  readonly isAuthenticated$: Observable<boolean>;
  readonly session$: Observable<AuthSession | null>;

  constructor(
    loadingService: LoadingService,
    private readonly authService: AuthService,
  ) {
    this.isLoading$ = loadingService.isLoading$;
    this.isAuthenticated$ = authService.isAuthenticated$;
    this.session$ = authService.session$;
  }

  logout(): void {
    this.authService.logout();
  }

  isAdmin(session: AuthSession | null): boolean {
    return session?.rol === 'Admin';
  }

  studentProfileLink(session: AuthSession | null): string[] {
    if (session?.rol === 'Estudiante' && session.estudianteId) {
      return ['/estudiantes', session.estudianteId.toString()];
    }

    return ['/'];
  }
}
