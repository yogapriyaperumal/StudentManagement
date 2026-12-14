
import { Injectable, signal, computed, effect, inject } from '@angular/core';

import { InventoryProduct } from '../auth/models/inventory';
import { InventoryService } from './inventory';

@Injectable({
  providedIn: 'root'
})
export class InventoryStateService {

  private inventoryService = inject(InventoryService);

  // Main inventory state
  private inventorySignal = signal<InventoryProduct[]>([]);

  // Public read-only inventory state
  inventory = this.inventorySignal.asReadonly();

  // Loading state
  loading = signal<boolean>(false);

  // Error state
  error = signal<string | null>(null);

  // Derived state: low-stock products
  lowStockProducts = computed(() =>
    this.inventorySignal().filter(product => product.isLowStock)
  );

  // Derived state: out-of-stock products
  outOfStockProducts = computed(() =>
    this.inventorySignal().filter(product => product.stockQuantity === 0)
  );

  // React to inventory changes
  constructor() {
    effect(() => {
      console.log('Inventory updated:', this.inventorySignal().length);
    });
  }

  // Load inventory from API
  loadInventory(): void {
    this.loading.set(true);
    this.error.set(null);

    this.inventoryService.getInventory().subscribe({
      next: (products) => {
        this.inventorySignal.set(products);
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Inventory loading failed:', err);

        this.error.set('Unable to load inventory.');
        this.loading.set(false);
      }
    });
  }

  // Update a product in shared state
  updateProduct(updatedProduct: InventoryProduct): void {
  this.inventorySignal.update(products => {
    const exists = products.some(
      p => p.productId === updatedProduct.productId
    );

    if (exists) {
      return products.map(p =>
        p.productId === updatedProduct.productId
          ? updatedProduct
          : p
      );
    }

    return [...products, updatedProduct];
  });
}
}
