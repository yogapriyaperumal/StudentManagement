
import { Component } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-customer-layout',
  standalone: true,
  imports: [RouterLink, RouterOutlet],
  template: `
    <h1>Customer Portal</h1>

    <nav>
      <a routerLink="dashboard">Dashboard</a> |
      <a routerLink="categories">Categories</a> |
      <a routerLink="products">Products</a>
    </nav>

    <hr>

    <router-outlet></router-outlet>
  `
})
export class CustomerLayout {}
