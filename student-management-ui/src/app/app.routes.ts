
import { Routes } from '@angular/router';

import { Register } from './features/auth/register/register';
import { Login } from './features/auth/login/login';

import { authGuard } from './core/auth/auth.guard';
import { roleGuard } from './core/auth/role.guard';

export const routes: Routes = [
  // Public routes
  {
    path: 'register',
    component: Register
  },
  {
    path: 'login',
    component: Login
  },

  // Admin portal
  {
    path: 'admin',
    canActivate: [authGuard, roleGuard],
    data: { role: 'Admin' },
    loadComponent: () =>
      import('./features/admin/admin-layout/admin-layout')
        .then(m => m.AdminLayout),

    children: [
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full'
      },
      {
        path: 'dashboard',
        loadComponent: () =>
          import('./features/admin/admin-dashboard/admin-dashboard')
            .then(m => m.AdminDashboard)
      },
      {
        path: 'categories',
        loadComponent: () =>
          import('./features/categories/category-list')
            .then(m => m.CategoryList)
      },
      {
        path: 'products',
        loadComponent: () =>
          import('./features/products/product-list')
            .then(m => m.ProductList)
      },
      {
        path: 'inventory',
        loadComponent: () =>
          import('./features/admin/inventory/inventory')
            .then(m => m.Inventory)
      }
    ]
  },

  // Customer portal
  {
    path: 'customer',
    canActivate: [authGuard, roleGuard],
    data: { role: 'Customer' },
    loadComponent: () =>
      import('./features/customer/customer-layout/customer-layout')
        .then(m => m.CustomerLayout),

    children: [
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full'
      },
      {
        path: 'dashboard',
        loadComponent: () =>
          import('./features/customer/customer-dashboard/customer-dashboard')
            .then(m => m.CustomerDashboard)
      },
      {
        path: 'categories',
        loadComponent: () =>
          import('./features/categories/category-list')
            .then(m => m.CategoryList)
      },
      {
        path: 'products',
        loadComponent: () =>
          import('./features/customer/customer-product-catalogue/customer-product-catalogue')
            .then(m => m.CustomerProductCatalogue)
      },
      {
        path: 'cart',
        loadComponent: () =>
          import('./features/customer/cart/cart')
            .then(m => m.Cart)
      },
      {
        path: 'checkout',
        loadComponent: () =>
          import('./features/customer/checkout/checkout')
            .then(m => m.Checkout)
      },
      {
        path: 'orders',
        loadComponent: () =>
          import('./features/customer/orders/orders')
            .then(m => m.Orders)
      },
      {
        path: 'orders/:id',
        loadComponent: () =>
          import('./features/customer/order-details/order-details')
            .then(m => m.OrderDetails)
      }
    ]
  },

  // Default route
  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  },

  // Unknown routes
  {
    path: '**',
    redirectTo: 'login'
  }
];
