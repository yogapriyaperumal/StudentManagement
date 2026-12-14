
export interface InventoryProduct {
  productId: number;
  productName: string;
  categoryName: string;
  price: number;
  stockQuantity: number;
  isLowStock: boolean;
}

export interface StockAdjustmentRequest {
  quantity: number;
  transactionType: 'StockIn' | 'StockOut';
  notes?: string;
}

export interface InventoryTransaction {
  inventoryTransactionId: number;
  productId: number;
  productName: string;
  quantityChanged: number;
  stockAfterTransaction: number;
  transactionType: string;
  notes?: string;
  transactionDate: string;
  orderId?: number;
}
