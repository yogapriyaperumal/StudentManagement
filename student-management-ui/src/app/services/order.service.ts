import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { CreateOrder } from '../models/orders/create-order.model';
import { OrderResponse } from '../models/orders/order-response.model';

@Injectable({
  providedIn: 'root'
})
export class OrderService {

  private readonly apiUrl = 'http://localhost:5063/api/order';

  constructor(private http: HttpClient) {}

  // Place an order using the customer's cart
  checkout(order: CreateOrder): Observable<OrderResponse> {
    return this.http.post<OrderResponse>(
      `${this.apiUrl}/checkout`,
      order
    );
  }

  // Get all orders belonging to the logged-in customer
  getOrderHistory(): Observable<OrderResponse[]> {
    return this.http.get<OrderResponse[]>(
      `${this.apiUrl}/history`
    );
  }

  // Get a specific order by its ID
  getOrderById(orderId: number): Observable<OrderResponse> {
    return this.http.get<OrderResponse>(
      `${this.apiUrl}/${orderId}`
    );
  }

  // Cancel an existing order
  cancelOrder(orderId: number): Observable<void> {
    return this.http.put<void>(
      `${this.apiUrl}/${orderId}/cancel`,
      {}
    );
  }
}