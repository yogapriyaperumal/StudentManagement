
import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { AuthService } from '../../../core/auth/auth.service';

@Component({
  selector: 'app-admin-layout',
  standalone: true,
  imports: [RouterLink, RouterOutlet],
  template: `
    <header class="admin-header">
      <h1>Admin Portal</h1>

      <nav>
        <a routerLink="dashboard" routerLinkActive="active">
          Dashboard
        </a>

        <a routerLink="categories" routerLinkActive="active">
          Categories
        </a>

        <a routerLink="products" routerLinkActive="active">
          Products
        </a>

        <a routerLink="inventory" routerLinkActive="active">
          Inventory
        </a>

        <button (click)="logout()">Logout</button>
      </nav>
    </header>

    <main>
      <router-outlet></router-outlet>
    </main>
  `,
  styles: [`
    .admin-header {
      padding: 20px;
      background: #1e293b;
      color: white;
    }

    nav {
      display: flex;
      flex-wrap: wrap;
      align-items: center;
      gap: 20px;
      margin-top: 15px;
    }

    nav a {
      color: white;
      text-decoration: none;
    }

    nav a.active {
      color: #60a5fa;
      font-weight: bold;
    }

    nav button {
      padding: 8px 14px;
      border: none;
      border-radius: 5px;
      cursor: pointer;
    }

    main {
      padding: 20px;
    }
  `]
})
export class AdminLayout {
  private authService = inject(AuthService);
  private router = inject(Router);

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
