
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { Product, ProductCreate } from '../models/product';
import { ProductSearch } from '../models/product-search';
import { PagedProductResponse } from '../models/paged-product-response';

import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ProductService {

  private http = inject(HttpClient);

  private apiUrl = `${environment.apiUrl}/products`;

  // Get all products
  getAll(): Observable<Product[]> {
    return this.http.get<Product[]>(this.apiUrl);
  }

  // Get product by ID
  getById(id: number): Observable<Product> {
    return this.http.get<Product>(`${this.apiUrl}/${id}`);
  }

  // Create product
  create(product: ProductCreate): Observable<Product> {
    return this.http.post<Product>(this.apiUrl, product);
  }

  // Update product
  update(id: number, product: ProductCreate): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, product);
  }

  // Delete product
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  // Search, filter, sort and paginate products
  search(search: ProductSearch): Observable<PagedProductResponse> {

    let params = new HttpParams()
      .set('pageNumber', search.pageNumber)
      .set('pageSize', search.pageSize)
      .set('sortBy', search.sortBy)
      .set('sortOrder', search.sortOrder);

    if (search.searchTerm?.trim()) {
      params = params.set('searchTerm', search.searchTerm.trim());
    }

    if (search.categoryId !== undefined) {
      params = params.set('categoryId', search.categoryId);
    }

    if (search.minPrice !== undefined) {
      params = params.set('minPrice', search.minPrice);
    }

    if (search.maxPrice !== undefined) {
      params = params.set('maxPrice', search.maxPrice);
    }

    return this.http.get<PagedProductResponse>(
      `${this.apiUrl}/search`,
      { params }
    );
  }
}
