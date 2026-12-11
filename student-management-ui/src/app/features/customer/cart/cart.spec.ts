
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { of, throwError } from 'rxjs';

import { Cart } from './cart';
import { CartService } from '../../../services/cart.service';
import { Cart as CartModel } from '../../../models/cart';

describe('Cart Component', () => {
  let component: Cart;
  let fixture: ComponentFixture<Cart>;

  const mockCart: CartModel = {
    cartId: 1,
    items: [
      {
        cartItemId: 10,
        productId: 1,
        productName: 'Laptop',
        price: 50000,
        quantity: 2,
        subtotal: 100000
      }
    ],
    totalItems: 2,
    totalAmount: 100000
  };

  const mockCartService = {
    getCart: vi.fn(),
    updateItem: vi.fn(),
    removeItem: vi.fn()
  };

  beforeEach(async () => {
    vi.clearAllMocks();

    mockCartService.getCart.mockReturnValue(of(mockCart));
    mockCartService.updateItem.mockReturnValue(of(mockCart));
    mockCartService.removeItem.mockReturnValue(of(mockCart));

    await TestBed.configureTestingModule({
      imports: [Cart],
      providers: [
        provideRouter([]),
        {
          provide: CartService,
          useValue: mockCartService
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Cart);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should load cart items during initialization', () => {
    expect(mockCartService.getCart).toHaveBeenCalled();
    expect(component.cart).toEqual(mockCart);
  });

  it('should display cart products', () => {
    const element = fixture.nativeElement as HTMLElement;

    expect(element.textContent).toContain('Laptop');
    expect(element.textContent).toContain('50000');
  });

  it('should update cart item quantity', () => {
    const item = mockCart.items[0];

    component.updateQuantity(item, 3);

    expect(mockCartService.updateItem)
      .toHaveBeenCalledWith(10, { quantity: 3 });

    expect(component.cart).toEqual(mockCart);
    expect(component.successMessage)
      .toBe('Cart updated successfully.');
  });

  it('should not update quantity outside the allowed range', () => {
    const item = mockCart.items[0];

    component.updateQuantity(item, 0);

    expect(mockCartService.updateItem).not.toHaveBeenCalled();
  });

  it('should remove a cart item after confirmation', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true);

    const item = mockCart.items[0];

    component.removeItem(item);

    expect(mockCartService.removeItem).toHaveBeenCalledWith(10);
    expect(component.successMessage)
      .toBe('Item removed from cart.');
  });

  it('should not remove an item when confirmation is cancelled', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(false);

    component.removeItem(mockCart.items[0]);

    expect(mockCartService.removeItem).not.toHaveBeenCalled();
  });

  it('should display an error when cart loading fails', () => {
    mockCartService.getCart.mockReturnValue(
      throwError(() => ({
        error: { message: 'Unable to load cart.' }
      }))
    );

    component.loadCart();

    fixture.detectChanges();

    expect(component.error).toBe('Unable to load cart.');
    expect(component.loading).toBe(false);
  });
});
