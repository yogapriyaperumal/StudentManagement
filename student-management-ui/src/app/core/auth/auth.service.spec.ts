
import { beforeEach, afterEach, describe, expect, it } from 'vitest';

import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { AuthService } from './auth.service';

describe('AuthService', () => {
  let service: AuthService;
  let httpMock: HttpTestingController;

  const apiUrl = 'http://localhost:5063/api/auth';

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        AuthService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(AuthService);
    httpMock = TestBed.inject(HttpTestingController);

    localStorage.clear();
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should register a user', () => {
    const registerData = {
      fullName: 'Test Customer',
      email: 'customer@example.com',
      password: 'Password@123'
    };

    const response = {
      userId: 1,
      fullName: 'Test Customer',
      email: 'customer@example.com',
      role: 'Customer'
    };

    service.register(registerData).subscribe(result => {
      expect(result).toEqual(response);
    });

    const request = httpMock.expectOne(`${apiUrl}/register`);

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(registerData);

    request.flush(response);
  });

  it('should login and save the JWT token', () => {
    const loginData = {
      email: 'customer@example.com',
      password: 'Password@123'
    };

    const response = {
      userId: 1,
      fullName: 'Test Customer',
      email: 'customer@example.com',
      role: 'Customer',
      token: 'test-jwt-token'
    };

    service.login(loginData).subscribe(result => {
      expect(result).toEqual(response);
    });

    const request = httpMock.expectOne(`${apiUrl}/login`);

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(loginData);

    request.flush(response);

    expect(localStorage.getItem('auth_token'))
      .toBe('test-jwt-token');

    expect(JSON.parse(localStorage.getItem('auth_user')!))
      .toEqual(response);
  });

  it('should return the saved token', () => {
    localStorage.setItem('auth_token', 'sample-token');

    expect(service.getToken()).toBe('sample-token');
  });

  it('should return saved user details', () => {
    const user = {
      userId: 1,
      fullName: 'Test Customer',
      email: 'customer@example.com',
      role: 'Customer',
      token: 'sample-token'
    };

    localStorage.setItem('auth_user', JSON.stringify(user));

    expect(service.getUser()).toEqual(user);
  });

  it('should return true when user is logged in', () => {
    localStorage.setItem('auth_token', 'sample-token');

    expect(service.isLoggedIn()).toBe(true);
  });

  it('should return false when user is not logged in', () => {
    expect(service.isLoggedIn()).toBe(false);
  });

  it('should get the current user from the backend', () => {
    const response = {
      userId: '1',
      fullName: 'Test Customer',
      email: 'customer@example.com',
      role: 'Customer'
    };

    service.getCurrentUser().subscribe(result => {
      expect(result).toEqual(response);
    });

    const request = httpMock.expectOne(`${apiUrl}/me`);

    expect(request.request.method).toBe('GET');

    request.flush(response);
  });

  it('should clear authentication data during logout', () => {
    localStorage.setItem('auth_token', 'sample-token');
    localStorage.setItem('auth_user', JSON.stringify({
      userId: 1,
      role: 'Customer'
    }));

    service.logout();

    expect(localStorage.getItem('auth_token')).toBeNull();
    expect(localStorage.getItem('auth_user')).toBeNull();
    expect(service.isLoggedIn()).toBe(false);
  });
});
