
import { describe, it, expect, beforeEach, afterEach } from 'vitest';

import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { Router, UrlTree } from '@angular/router';

import { AuthService } from './auth.service';
import { roleGuard } from './role.guard';

describe('RoleGuard', () => {
  let router: Router;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        AuthService
      ]
    });

    router = TestBed.inject(Router);
    localStorage.clear();
  });

  afterEach(() => {
    localStorage.clear();
  });

  it('should allow Admin to access Admin routes', () => {
    localStorage.setItem('auth_token', 'admin-token');

    localStorage.setItem('auth_user', JSON.stringify({
      userId: 1,
      fullName: 'Admin User',
      email: 'admin@example.com',
      role: 'Admin',
      token: 'admin-token'
    }));

    const route = {
      data: { role: 'Admin' }
    } as any;

    const result = TestBed.runInInjectionContext(() =>
      roleGuard(route, {} as any)
    );

    expect(result).toBe(true);
  });

  it('should allow Customer to access Customer routes', () => {
    localStorage.setItem('auth_token', 'customer-token');

    localStorage.setItem('auth_user', JSON.stringify({
      userId: 2,
      fullName: 'Customer User',
      email: 'customer@example.com',
      role: 'Customer',
      token: 'customer-token'
    }));

    const route = {
      data: { role: 'Customer' }
    } as any;

    const result = TestBed.runInInjectionContext(() =>
      roleGuard(route, {} as any)
    );

    expect(result).toBe(true);
  });

  it('should redirect Customer away from Admin routes', () => {
    localStorage.setItem('auth_token', 'customer-token');

    localStorage.setItem('auth_user', JSON.stringify({
      userId: 2,
      fullName: 'Customer User',
      email: 'customer@example.com',
      role: 'Customer',
      token: 'customer-token'
    }));

    const route = {
      data: { role: 'Admin' }
    } as any;

    const result = TestBed.runInInjectionContext(() =>
      roleGuard(route, {} as any)
    );

    expect(result).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(result as UrlTree)).toBe('/customer');
  });

  it('should redirect Admin away from Customer routes', () => {
    localStorage.setItem('auth_token', 'admin-token');

    localStorage.setItem('auth_user', JSON.stringify({
      userId: 1,
      fullName: 'Admin User',
      email: 'admin@example.com',
      role: 'Admin',
      token: 'admin-token'
    }));

    const route = {
      data: { role: 'Customer' }
    } as any;

    const result = TestBed.runInInjectionContext(() =>
      roleGuard(route, {} as any)
    );

    expect(result).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(result as UrlTree)).toBe('/admin');
  });

  it('should redirect unauthenticated users to login', () => {
    localStorage.clear();

    const route = {
      data: { role: 'Admin' }
    } as any;

    const result = TestBed.runInInjectionContext(() =>
      roleGuard(route, {} as any)
    );

    expect(result).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(result as UrlTree)).toBe('/login');
  });

  it('should redirect users with an unsupported role to login', () => {
    localStorage.setItem('auth_token', 'unknown-token');

    localStorage.setItem('auth_user', JSON.stringify({
      userId: 3,
      fullName: 'Unknown User',
      email: 'unknown@example.com',
      role: 'Unknown',
      token: 'unknown-token'
    }));

    const route = {
      data: { role: 'Admin' }
    } as any;

    const result = TestBed.runInInjectionContext(() =>
      roleGuard(route, {} as any)
    );

    expect(result).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(result as UrlTree)).toBe('/login');
  });
});
