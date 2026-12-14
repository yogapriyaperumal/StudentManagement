
import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import {
  InventoryProduct,
  InventoryTransaction,
  StockAdjustmentRequest
} from '../../../core/auth/models/inventory';

import { InventoryService } from '../../../core/services/inventory';
import { InventoryStateService } from '../../../core/services/inventory-state';

@Component({
  selector: 'app-inventory',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './inventory.html',
  styleUrl: './inventory.css'
})
export class Inventory implements OnInit {

  private inventoryService = inject(InventoryService);
  inventoryState = inject(InventoryStateService);

  selectedProduct = signal<InventoryProduct | null>(null);
  transactions = signal<InventoryTransaction[]>([]);

  quantity = 1;
  transactionType: 'StockIn' | 'StockOut' = 'StockIn';
  notes = '';

  loadingHistory = signal(false);
  message = signal<string | null>(null);
  error = signal<string | null>(null);

  ngOnInit(): void {
    this.inventoryState.loadInventory();
  }

  openAdjustment(product: InventoryProduct): void {
    this.selectedProduct.set(product);
    this.quantity = 1;
    this.transactionType = 'StockIn';
    this.notes = '';
    this.message.set(null);
    this.error.set(null);
  }

  closeAdjustment(): void {
    this.selectedProduct.set(null);
  }

  adjustStock(): void {
    const product = this.selectedProduct();

    if (!product) {
      return;
    }

    if (this.quantity <= 0) {
      this.error.set('Quantity must be greater than zero.');
      return;
    }

    const request: StockAdjustmentRequest = {
      quantity: this.quantity,
      transactionType: this.transactionType,
      notes: this.notes
    };

    this.inventoryService
      .adjustStock(product.productId, request)
      .subscribe({
        next: (updatedProduct) => {
          this.inventoryState.updateProduct(updatedProduct);
          this.message.set('Stock updated successfully.');
          this.error.set(null);
          this.closeAdjustment();
        },
        error: (err) => {
          this.error.set(
            err.error?.message ?? 'Unable to update stock.'
          );
        }
      });
  }

  viewHistory(product: InventoryProduct): void {
    this.selectedProduct.set(product);
    this.loadingHistory.set(true);
    this.transactions.set([]);
    this.error.set(null);

    this.inventoryService
      .getTransactionHistory(product.productId)
      .subscribe({
        next: (history) => {
          this.transactions.set(history);
          this.loadingHistory.set(false);
        },
        error: (err) => {
          this.error.set(
            err.error?.message ?? 'Unable to load transaction history.'
          );
          this.loadingHistory.set(false);
        }
      });
  }
}
