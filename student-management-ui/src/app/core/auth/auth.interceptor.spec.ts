
import { describe, expect, it, beforeEach, afterEach } from 'vitest';

import { TestBed } from '@angular/core/testing';
import {
  HttpClient,
  provideHttpClient,
  withInterceptors
} from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { authInterceptor } from './auth.interceptor';

describe('AuthInterceptor', () => {
  let httpMock: HttpTestingController;
  let http: HttpClient;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting()
      ]
    });

    httpMock = TestBed.inject(HttpTestingController);
    http = TestBed.inject(HttpClient);

    localStorage.clear();
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
  });

  it('should attach JWT token to the request', () => {
    localStorage.setItem('auth_token', 'test-jwt-token');

    http.get('/api/test').subscribe();

    const request = httpMock.expectOne('/api/test');

    expect(request.request.headers.get('Authorization'))
      .toBe('Bearer test-jwt-token');

    request.flush({});
  });

  it('should not attach Authorization header when token is missing', () => {
    http.get('/api/test').subscribe();

    const request = httpMock.expectOne('/api/test');

    expect(request.request.headers.has('Authorization')).toBe(false);

    request.flush({});
  });
});
