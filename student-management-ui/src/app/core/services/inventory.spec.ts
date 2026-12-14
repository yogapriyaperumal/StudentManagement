
import { TestBed } from '@angular/core/testing';
import {
  provideHttpClient
} from '@angular/common/http';

import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { InventoryService } from './inventory';

import {
  InventoryProduct,
  InventoryTransaction,
  StockAdjustmentRequest
} from '../auth/models/inventory';

describe('InventoryService', () => {

  let service: InventoryService;
  let httpMock: HttpTestingController;

  const apiUrl = 'http://localhost:5063/api/inventory';

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(InventoryService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  const mockProduct: InventoryProduct = {
    productId: 1,
    productName: 'Laptop',
    categoryName: 'Electronics',
    price: 50000,
    stockQuantity: 20,
    isLowStock: false
  };

  const mockTransaction: InventoryTransaction = {
    inventoryTransactionId: 1,
    productId: 1,
    productName: 'Laptop',
    quantityChanged: 5,
    stockAfterTransaction: 20,
    transactionType: 'StockIn',
    notes: 'New stock received',
    transactionDate: '2026-12-14T10:00:00Z'
  };

  // Test 1: Service creation
  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  // Test 2: Get inventory
  it('should retrieve all inventory products', () => {
    const mockProducts: InventoryProduct[] = [mockProduct];

    service.getInventory().subscribe(products => {
      expect(products).toEqual(mockProducts);
      expect(products.length).toBe(1);
    });

    const req = httpMock.expectOne(apiUrl);

    expect(req.request.method).toBe('GET');

    req.flush(mockProducts);
  });

  // Test 3: Empty inventory
  it('should return an empty inventory list', () => {
    service.getInventory().subscribe(products => {
      expect(products).toEqual([]);
    });

    const req = httpMock.expectOne(apiUrl);

    expect(req.request.method).toBe('GET');

    req.flush([]);
  });

  // Test 4: Adjust stock
  it('should adjust product stock', () => {
    const request: StockAdjustmentRequest = {
      quantity: 5,
      transactionType: 'StockIn',
      notes: 'Restocking'
    };

    service.adjustStock(1, request).subscribe(product => {
      expect(product.stockQuantity).toBe(25);
      expect(product.productId).toBe(1);
    });

    const req = httpMock.expectOne(`${apiUrl}/1/adjust`);

    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(request);

    req.flush({
      ...mockProduct,
      stockQuantity: 25
    });
  });

  // Test 5: Stock Out
  it('should send a StockOut adjustment request', () => {
    const request: StockAdjustmentRequest = {
      quantity: 3,
      transactionType: 'StockOut',
      notes: 'Damaged products'
    };

    service.adjustStock(1, request).subscribe();

    const req = httpMock.expectOne(`${apiUrl}/1/adjust`);

    expect(req.request.method).toBe('POST');
    expect(req.request.body.transactionType).toBe('StockOut');

    req.flush({
      ...mockProduct,
      stockQuantity: 17
    });
  });

  // Test 6: Get transaction history
  it('should retrieve product transaction history', () => {
    const mockHistory: InventoryTransaction[] = [
      mockTransaction
    ];

    service.getTransactionHistory(1).subscribe(history => {
      expect(history).toEqual(mockHistory);
      expect(history.length).toBe(1);
    });

    const req = httpMock.expectOne(`${apiUrl}/1/transactions`);

    expect(req.request.method).toBe('GET');

    req.flush(mockHistory);
  });

  // Test 7: Empty transaction history
  it('should return empty transaction history', () => {
    service.getTransactionHistory(1).subscribe(history => {
      expect(history).toEqual([]);
    });

    const req = httpMock.expectOne(`${apiUrl}/1/transactions`);

    req.flush([]);
  });

  // Test 8: Handle API error
 it('should propagate inventory API errors', () => {
  service.getInventory().subscribe({
    next: () => {
      throw new Error('Expected an API error');
    },
    error: (error) => {
      expect(error.status).toBe(500);
      expect(error.error.message).toBe('Server error');
    }
  });

  const req = httpMock.expectOne(apiUrl);

  req.flush(
    { message: 'Server error' },
    {
      status: 500,
      statusText: 'Internal Server Error'
    }
  );
});

});
