import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';

export const httpErrorInterceptor: HttpInterceptorFn = (req, next) => {
  const snackBar = inject(MatSnackBar);
  const authService = inject(AuthService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      let message = 'Error inesperado en la solicitud.';

      if (Array.isArray(error.error?.errors) && error.error.errors.length > 0) {
        const firstError = error.error.errors[0];
        message = firstError?.errorMessage
          ? `${error.error.message} ${firstError.errorMessage}`
          : error.error.message;
      } else if (error.error?.message) {
        message = error.error.message;
      } else if (error.status === 401) {
        message =
          'Tu sesión expiró o no tienes permisos. Inicia sesión nuevamente.';
      } else if (error.status === 0) {
        message = 'No fue posible conectar con el servidor.';
      }

      if (error.status === 401 && !req.url.includes('/auth/login')) {
        authService.logout();
      }

      snackBar.open(message, 'Cerrar', {
        duration: 4500,
        horizontalPosition: 'right',
        verticalPosition: 'top',
        panelClass: ['snackbar-error'],
      });

      return throwError(() => error);
    }),
  );
};
