
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { Cart } from '../models/cart';
import { AddCartItem } from '../models/add-cart-item';
import { UpdateCartItem } from '../models/update-cart-item';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class CartService {

  private http = inject(HttpClient);

  private apiUrl = `${environment.apiUrl}/cart`;

  // Get the logged-in customer's cart
  getCart(): Observable<Cart> {
    return this.http.get<Cart>(this.apiUrl);
  }

  // Add a product to the cart
  addItem(request: AddCartItem): Observable<Cart> {
    return this.http.post<Cart>(
      `${this.apiUrl}/items`,
      request
    );
  }

  // Update cart item quantity
  updateItem(
    cartItemId: number,
    request: UpdateCartItem
  ): Observable<Cart> {
    return this.http.put<Cart>(
      `${this.apiUrl}/items/${cartItemId}`,
      request
    );
  }

  // Remove an item from the cart
  removeItem(cartItemId: number): Observable<Cart> {
    return this.http.delete<Cart>(
      `${this.apiUrl}/items/${cartItemId}`
    );
  }
}
