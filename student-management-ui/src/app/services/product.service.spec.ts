import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { ProductService } from './product.service';
import { Product } from '../models/product';
import { environment } from '../../environments/environment';

describe('ProductService', () => {
  let service: ProductService;
  let httpMock: HttpTestingController;

  const apiUrl = `${environment.apiUrl}/products`;

  const mockProduct: Product = {
    productId: 1,
    productName: 'Laptop',
    description: 'Dell Laptop',
    price: 50000,
    stockQuantity: 10,
    categoryId: 1,
    categoryName: 'Electronics'
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        ProductService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(ProductService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should get all products', () => {
    service.getAll().subscribe(data => {
      expect(data).toEqual([mockProduct]);
    });

    const req = httpMock.expectOne(apiUrl);
    expect(req.request.method).toBe('GET');
    req.flush([mockProduct]);
  });

  it('should create a product', () => {
    const request = {
      productName: 'Laptop',
      description: 'Dell Laptop',
      price: 50000,
      stockQuantity: 10,
      categoryId: 1
    };

    service.create(request).subscribe(data => {
      expect(data).toEqual(mockProduct);
    });

    const req = httpMock.expectOne(apiUrl);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(request);
    req.flush(mockProduct);
  });

  it('should update a product', () => {
    const request = {
      productName: 'Updated Laptop',
      description: 'Updated description',
      price: 55000,
      stockQuantity: 8,
      categoryId: 1
    };

    service.update(1, request).subscribe();

    const req = httpMock.expectOne(`${apiUrl}/1`);
    expect(req.request.method).toBe('PUT');
    expect(req.request.body).toEqual(request);
    req.flush(null);
  });

  it('should delete a product', () => {
    service.delete(1).subscribe();

    const req = httpMock.expectOne(`${apiUrl}/1`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });

  it('should handle HTTP errors', () => {
    let errorStatus = 0;

    service.getAll().subscribe({
      error: error => errorStatus = error.status
    });

    const req = httpMock.expectOne(apiUrl);
    req.flush('Server error', {
      status: 500,
      statusText: 'Internal Server Error'
    });

    expect(errorStatus).toBe(500);
  });
});