
import { Routes } from '@angular/router';

import { CategoryList } from './features/categories/category-list';
import { ProductList } from './features/products/product-list';
import { Register } from './features/auth/register/register';
import { Login } from './features/auth/login/login';

export const routes: Routes = [
  { path: 'register', component: Register },
  { path: 'login', component: Login },

  { path: 'categories', component: CategoryList },
  { path: 'products', component: ProductList },

  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: '**', redirectTo: 'login' }
];
