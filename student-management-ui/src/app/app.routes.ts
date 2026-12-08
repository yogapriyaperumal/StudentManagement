import { Routes } from '@angular/router';
import { CategoryList } from './features/categories/category-list';
import { ProductList } from './features/products/product-list';

export const routes: Routes = [
  { path: 'categories', component: CategoryList },
  { path: 'products', component: ProductList },
  { path: '', redirectTo: 'categories', pathMatch: 'full' },
  { path: '**', redirectTo: 'categories' }
];