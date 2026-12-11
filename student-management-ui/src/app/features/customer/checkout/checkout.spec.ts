import { Component } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { vi, describe, it, expect, beforeEach } from 'vitest';
import { of, throwError } from 'rxjs';

import { Checkout } from './checkout';
import { OrderService } from '../../../services/order.service';
import { PaymentMethod } from '../../../models/orders/create-order.model';
import {
  OrderStatus,
  PaymentStatus
} from '../../../models/orders/order-response.model';

// Dummy component used for testing navigation
@Component({
  standalone: true,
  template: ''
})
class DummyOrders {}

describe('Checkout', () => {

  let component: Checkout;
  let fixture: ComponentFixture<Checkout>;

  let orderService: {
    checkout: ReturnType<typeof vi.fn>;
  };

  const mockOrder = {
    orderId: 101,
    orderDate: '2026-12-11T10:00:00',
    totalAmount: 1500,
    shippingAddress: '123 Main Street, Chennai',
    status: OrderStatus.Confirmed,
    items: [],
    paymentStatus: PaymentStatus.Pending,
    paymentMethod: PaymentMethod.CashOnDelivery,
    transactionReference: null
  };

  beforeEach(async () => {

    orderService = {
      checkout: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [Checkout],
      providers: [
        provideRouter([
          {
            path: 'customer/orders',
            component: DummyOrders
          }
        ]),
        provideHttpClient(),
        {
          provide: OrderService,
          useValue: orderService
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Checkout);
    component = fixture.componentInstance;

    fixture.detectChanges();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should have an invalid form initially', () => {
    expect(component.checkoutForm.invalid).toBe(true);
  });

  it('should require shipping address', () => {
    const address = component.checkoutForm.controls.shippingAddress;

    address.setValue('');

    expect(address.hasError('required')).toBe(true);
  });

  it('should reject an address shorter than 10 characters', () => {
    const address = component.checkoutForm.controls.shippingAddress;

    address.setValue('Chennai');

    expect(address.hasError('minlength')).toBe(true);
  });

  it('should accept a valid shipping address', () => {
    const address = component.checkoutForm.controls.shippingAddress;

    address.setValue('123 Main Street, Chennai');

    expect(address.valid).toBe(true);
  });

  it('should place an order successfully', () => {

    orderService.checkout.mockReturnValue(of(mockOrder));

    component.checkoutForm.setValue({
      shippingAddress: '123 Main Street, Chennai',
      paymentMethod: PaymentMethod.CashOnDelivery
    });

    component.onSubmit();

    expect(orderService.checkout).toHaveBeenCalledOnce();
    expect(component.successMessage).toContain('101');
    expect(component.isSubmitting).toBe(false);
  });

  it('should display an error when checkout fails', () => {

    orderService.checkout.mockReturnValue(
      throwError(() => ({
        error: {
          message: 'Insufficient stock'
        }
      }))
    );

    component.checkoutForm.setValue({
      shippingAddress: '123 Main Street, Chennai',
      paymentMethod: PaymentMethod.CashOnDelivery
    });

    component.onSubmit();

    expect(component.errorMessage).toBe('Insufficient stock');
    expect(component.isSubmitting).toBe(false);
  });

  it('should not submit an invalid form', () => {

    component.onSubmit();

    expect(orderService.checkout).not.toHaveBeenCalled();
  });

  it('should prevent duplicate submissions', () => {

    component.checkoutForm.setValue({
      shippingAddress: '123 Main Street, Chennai',
      paymentMethod: PaymentMethod.CashOnDelivery
    });

    component.isSubmitting = true;

    component.onSubmit();

    expect(orderService.checkout).not.toHaveBeenCalled();
  });

});
