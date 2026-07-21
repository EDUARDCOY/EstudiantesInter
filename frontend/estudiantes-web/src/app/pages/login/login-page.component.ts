import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSnackBar } from '@angular/material/snack-bar';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-login-page',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
  ],
  templateUrl: './login-page.component.html',
  styleUrl: './login-page.component.scss',
})
export class LoginPageComponent {
  readonly form = this.fb.nonNullable.group({
    userName: ['', [Validators.required]],
    password: ['', [Validators.required]],
  });

  constructor(
    private readonly fb: FormBuilder,
    private readonly authService: AuthService,
    private readonly router: Router,
    private readonly route: ActivatedRoute,
    private readonly snackBar: MatSnackBar,
  ) {
    if (this.authService.isAuthenticated) {
      this.navigateByRole();
    }
  }

  submit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid) {
      return;
    }

    this.authService.login(this.form.getRawValue()).subscribe((session) => {
      const returnUrl =
        this.route.snapshot.queryParamMap.get('returnUrl') || '/';
      this.snackBar.open('Sesión iniciada correctamente.', 'Cerrar', {
        duration: 2500,
        horizontalPosition: 'right',
        verticalPosition: 'top',
      });

      if (returnUrl && returnUrl !== '/') {
        this.router.navigateByUrl(returnUrl);
        return;
      }

      if (session.rol === 'Estudiante' && session.estudianteId) {
        this.router.navigate(['/estudiantes', session.estudianteId]);
        return;
      }

      this.router.navigate(['/']);
    });
  }

  private navigateByRole(): void {
    if (this.authService.isStudent && this.authService.studentId) {
      this.router.navigate(['/estudiantes', this.authService.studentId]);
      return;
    }

    this.router.navigate(['/']);
  }
}
