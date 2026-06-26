import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';

import { AuthService } from '../services/auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const isAuthEndpoint = req.url.includes('/auth/login') || req.url.includes('/auth/register');

  if (isAuthEndpoint) {
    return next(req);
  }

  const token = authService.getValidTokenWithoutRedirect();

  if (!token) {
    return next(req).pipe(
      catchError((error) => {
        if (error.status === 401) {
          authService.logout('unauthorized');
        }
        return throwError(() => error);
      })
    );
  }

  const authReq = req.clone({
    setHeaders: {
      Authorization: `Bearer ${token}`,
    },
  });

  return next(authReq).pipe(
    catchError((error) => {
      if (error.status === 401) {
        authService.logout('unauthorized');
      }
      return throwError(() => error);
    })
  );
};
