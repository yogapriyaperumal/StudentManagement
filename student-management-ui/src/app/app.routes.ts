
import { Routes } from '@angular/router';

import { Register } from './features/auth/register/register';
import { Login } from './features/auth/login/login';

import { authGuard } from './core/auth/auth.guard';
import { roleGuard } from './core/auth/role.guard';
import { Checkout } from './features/customer/checkout/checkout';
import { Orders } from './features/customer/orders/orders';
import { OrderDetails } from './features/customer/order-details/order-details';

export const routes: Routes = [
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
      }
    ]
  },

  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  },
  {
    path: '**',
    redirectTo: 'login'
  },
  {
  path: 'customer/checkout',
  component: Checkout,
  canActivate: [authGuard, roleGuard],
  data: { role: 'Customer' }
  },
  {
  path: 'customer/orders',
  component: Orders,
  canActivate: [authGuard, roleGuard],
  data: { role: 'Customer' }
},
{
  path: 'customer/orders/:id',
  component: OrderDetails,
  canActivate: [authGuard, roleGuard],
  data: { role: 'Customer' }
}
];
