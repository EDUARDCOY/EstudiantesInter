import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { finalize } from 'rxjs';
import { LoadingService } from '../services/loading.service';

export const loadingInterceptor: HttpInterceptorFn = (req, next) => {
  const loadingService = inject(LoadingService);
  const requestId = `${req.method}:${req.urlWithParams}:${Date.now()}`;

  loadingService.start(requestId);
  return next(req).pipe(finalize(() => loadingService.stop(requestId)));
};
