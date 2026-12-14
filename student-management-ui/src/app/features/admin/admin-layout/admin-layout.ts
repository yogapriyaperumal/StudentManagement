
import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { AuthService } from '../../../core/auth/auth.service';

@Component({
  selector: 'app-admin-layout',
  standalone: true,
  imports: [RouterLink, RouterOutlet],
  template: `
    <h1>Admin Portal</h1>

    <nav>
      <a routerLink="dashboard">Dashboard</a> |
      <a routerLink="categories">Categories</a> |
      <a routerLink="products">Products</a> |
      <a routerLink="inventory">Inventory</a>

      <button (click)="logout()">Logout</button>
    </nav>

    <hr>

    <router-outlet></router-outlet>
  `
})
export class AdminLayout {
  private authService = inject(AuthService);
  private router = inject(Router);

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
