
import { TestBed } from '@angular/core/testing';
import {
  HttpClientTestingModule,
  HttpTestingController
} from '@angular/common/http/testing';
import {
  describe,
  it,
  expect,
  beforeEach,
  afterEach
} from 'vitest';

import { CartService } from './cart.service';
import { environment } from '../../environments/environment';

describe('CartService', () => {
  let service: CartService;
  let httpMock: HttpTestingController;

  const apiUrl = `${environment.apiUrl}/cart`;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule]
    });

    service = TestBed.inject(CartService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should get the customer cart', () => {
    const mockCart = {
      cartId: 1,
      items: [],
      totalItems: 0,
      totalAmount: 0
    };

    service.getCart().subscribe(response => {
      expect(response).toEqual(mockCart);
    });

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('GET');

    request.flush(mockCart);
  });

  it('should add an item to cart', () => {
    const requestBody = {
      productId: 1,
      quantity: 2
    };

    service.addItem(requestBody).subscribe();

    const request = httpMock.expectOne(`${apiUrl}/items`);

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(requestBody);

    request.flush({
      cartId: 1,
      items: [],
      totalItems: 0,
      totalAmount: 0
    });
  });

  it('should update cart item quantity', () => {
    const requestBody = { quantity: 3 };

    service.updateItem(5, requestBody).subscribe();

    const request = httpMock.expectOne(`${apiUrl}/items/5`);

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(requestBody);

    request.flush({
      cartId: 1,
      items: [],
      totalItems: 0,
      totalAmount: 0
    });
  });

  it('should remove a cart item', () => {
    service.removeItem(5).subscribe();

    const request = httpMock.expectOne(`${apiUrl}/items/5`);

    expect(request.request.method).toBe('DELETE');

    // Adjust this response to match your CartController.
    request.flush({
      cartId: 1,
      items: [],
      totalItems: 0,
      totalAmount: 0
    });
  });
});
