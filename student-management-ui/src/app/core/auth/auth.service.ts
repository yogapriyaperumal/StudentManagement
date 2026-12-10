
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

import { RegisterRequest } from './models/register-request';
import { RegisterResponse } from './models/register-response';
import { LoginRequest } from './models/login-request';
import { LoginResponse } from './models/login-response';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private http = inject(HttpClient);

  private apiUrl = 'http://localhost:5063/api/auth';

  // Register a new Customer
  register(data: RegisterRequest): Observable<RegisterResponse> {
    return this.http.post<RegisterResponse>(
      `${this.apiUrl}/register`,
      data
    );
  }

  // Login and save JWT token
  login(data: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(
      `${this.apiUrl}/login`,
      data
    ).pipe(
      tap(response => {
        localStorage.setItem('auth_token', response.token);
        localStorage.setItem('auth_user', JSON.stringify(response));
      })
    );
  }

  // Get saved token
  getToken(): string | null {
    return localStorage.getItem('auth_token');
  }

  // Get logged-in user details
  getUser(): LoginResponse | null {
    const user = localStorage.getItem('auth_user');

    return user ? JSON.parse(user) as LoginResponse : null;
  }

  // Check whether user is logged in
  isLoggedIn(): boolean {
    return !!this.getToken();
  }

  // Get current user from backend
  getCurrentUser(): Observable<any> {
    return this.http.get(`${this.apiUrl}/me`);
  }

  // Logout
  logout(): void {
    localStorage.removeItem('auth_token');
    localStorage.removeItem('auth_user');
  }
}
