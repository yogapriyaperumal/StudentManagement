
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  InventoryProduct,
  InventoryTransaction,
  StockAdjustmentRequest
} from '../auth/models/inventory';

@Injectable({
  providedIn: 'root'
})
export class InventoryService {

  private http = inject(HttpClient);

  private readonly apiUrl = 'http://localhost:5063/api/inventory';

  // Get all products with their stock information
  getInventory(): Observable<InventoryProduct[]> {
    return this.http.get<InventoryProduct[]>(this.apiUrl);
  }

  // Increase or decrease product stock
  adjustStock(
    productId: number,
    request: StockAdjustmentRequest
  ): Observable<InventoryProduct> {
    return this.http.post<InventoryProduct>(
      `${this.apiUrl}/${productId}/adjust`,
      request
    );
  }

  // Get stock transaction history for a product
  getTransactionHistory(
    productId: number
  ): Observable<InventoryTransaction[]> {
    return this.http.get<InventoryTransaction[]>(
      `${this.apiUrl}/${productId}/transactions`
    );
  }
}
