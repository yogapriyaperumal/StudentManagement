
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

  // Get all inventory products
  getInventory(): Observable<InventoryProduct[]> {
    return this.http.get<InventoryProduct[]>(this.apiUrl);
  }

  // Adjust product stock
  adjustStock(
    productId: number,
    request: StockAdjustmentRequest
  ): Observable<InventoryProduct> {
    return this.http.post<InventoryProduct>(
      `${this.apiUrl}/${productId}/adjust`,
      request
    );
  }

  // Get product transaction history
  getTransactionHistory(
    productId: number
  ): Observable<InventoryTransaction[]> {
    return this.http.get<InventoryTransaction[]>(
      `${this.apiUrl}/${productId}/transactions`
    );
  }
}
