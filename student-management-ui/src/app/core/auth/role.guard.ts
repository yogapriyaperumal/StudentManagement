
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AuthService } from './auth.service';

export const roleGuard: CanActivateFn = (route) => {

  const authService = inject(AuthService);
  const router = inject(Router);

  const user = authService.getUser();
  const expectedRole = route.data['role'];

  if (!authService.isLoggedIn() || !user) {
    return router.createUrlTree(['/login']);
  }

  if (user.role !== expectedRole) {
    if (user.role === 'Admin') {
      return router.createUrlTree(['/admin']);
    }

    if (user.role === 'Customer') {
      return router.createUrlTree(['/customer']);
    }

    return router.createUrlTree(['/login']);
  }

  return true;
};
