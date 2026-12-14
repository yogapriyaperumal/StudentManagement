
import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { InventoryStateService } from './inventory-state';

describe('InventoryStateService', () => {

  let service: InventoryStateService;
  let httpMock: HttpTestingController;

  const apiUrl = 'http://localhost:5063/api/inventory';

  const mockProducts = [
    {
      productId: 1,
      productName: 'Laptop',
      categoryName: 'Electronics',
      price: 50000,
      stockQuantity: 20,
      isLowStock: false
    },
    {
      productId: 2,
      productName: 'Mouse',
      categoryName: 'Accessories',
      price: 500,
      stockQuantity: 3,
      isLowStock: true
    },
    {
      productId: 3,
      productName: 'Keyboard',
      categoryName: 'Accessories',
      price: 1000,
      stockQuantity: 0,
      isLowStock: true
    }
  ];

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(InventoryStateService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  // Test 1: Service creation
  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  // Test 2: Initial inventory
  it('should initially contain an empty inventory', () => {
    expect(service.inventory()).toEqual([]);
  });

  // Test 3: Initial loading state
  it('should initially have loading as false', () => {
    expect(service.loading()).toBe(false);
  });

  // Test 4: Load inventory
  it('should load inventory from API', () => {
    service.loadInventory();

    const req = httpMock.expectOne(apiUrl);

    expect(req.request.method).toBe('GET');
    expect(service.loading()).toBe(true);

    req.flush(mockProducts);

    expect(service.inventory()).toEqual(mockProducts);
    expect(service.loading()).toBe(false);
  });

  // Test 5: Low stock products
  it('should identify low stock products', () => {
    service.loadInventory();

    const req = httpMock.expectOne(apiUrl);
    req.flush(mockProducts);

    expect(service.lowStockProducts().length).toBe(2);
    expect(service.lowStockProducts()[0].productName).toBe('Mouse');
  });

  // Test 6: Out of stock products
  it('should identify out of stock products', () => {
    service.loadInventory();

    const req = httpMock.expectOne(apiUrl);
    req.flush(mockProducts);

    expect(service.outOfStockProducts().length).toBe(1);
    expect(service.outOfStockProducts()[0].productName).toBe('Keyboard');
  });

  // Test 7: Update existing product
  it('should update an existing product', () => {
    service.loadInventory();

    const req = httpMock.expectOne(apiUrl);
    req.flush(mockProducts);

    const updatedProduct = {
      ...mockProducts[0],
      stockQuantity: 25
    };

    service.updateProduct(updatedProduct);

    expect(
      service.inventory().find(p => p.productId === 1)?.stockQuantity
    ).toBe(25);
  });

  // Test 8: Add a product not currently in inventory
  it('should add a product if it does not exist', () => {
    service.loadInventory();

    const req = httpMock.expectOne(apiUrl);
    req.flush(mockProducts);

    const newProduct = {
      productId: 4,
      productName: 'Monitor',
      categoryName: 'Electronics',
      price: 12000,
      stockQuantity: 10,
      isLowStock: false
    };

    service.updateProduct(newProduct);

    expect(service.inventory().length).toBe(4);
    expect(service.inventory()[3]).toEqual(newProduct);
  });

  // Test 9: Handle API error
  it('should set error when inventory loading fails', () => {
    service.loadInventory();

    const req = httpMock.expectOne(apiUrl);

    req.flush(
      { message: 'Server error' },
      {
        status: 500,
        statusText: 'Internal Server Error'
      }
    );

    expect(service.loading()).toBe(false);
    expect(service.error()).toBeTruthy();
  });

  // Test 10: Clear previous error on successful load
  it('should clear error after successful inventory load', () => {
    service.loadInventory();

    const firstRequest = httpMock.expectOne(apiUrl);

    firstRequest.flush(
      { message: 'Server error' },
      {
        status: 500,
        statusText: 'Internal Server Error'
      }
    );

    service.loadInventory();

    const secondRequest = httpMock.expectOne(apiUrl);
    secondRequest.flush(mockProducts);

    expect(service.error()).toBeNull();
    expect(service.inventory()).toEqual(mockProducts);
  });

});
