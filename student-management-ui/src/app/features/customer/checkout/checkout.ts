import { Component, inject } from '@angular/core';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { Router } from '@angular/router';

import { OrderService } from '../../../services/order.service';
import {
  CreateOrder,
  PaymentMethod
} from '../../../models/orders/create-order.model';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './checkout.html',
  styleUrl: './checkout.css'
})
export class Checkout {

  private fb = inject(FormBuilder);
  private orderService = inject(OrderService);
  private router = inject(Router);

  paymentMethods = PaymentMethod;

  isSubmitting = false;
  errorMessage = '';
  successMessage = '';

  checkoutForm = this.fb.nonNullable.group({
    shippingAddress: [
      '',
      [
        Validators.required,
        Validators.minLength(10),
        Validators.maxLength(500)
      ]
    ],
    paymentMethod: [
      PaymentMethod.CashOnDelivery,
      Validators.required
    ]
  });

  onSubmit(): void {
    if (this.checkoutForm.invalid || this.isSubmitting) {
      this.checkoutForm.markAllAsTouched();
      return;
    }

    this.isSubmitting = true;
    this.errorMessage = '';

    const order: CreateOrder = this.checkoutForm.getRawValue();

    this.orderService.checkout(order).subscribe({
      next: (response) => {
        this.successMessage =
          `Order #${response.orderId} placed successfully!`;

        this.isSubmitting = false;

        // Navigate to the order history after successful checkout.
        this.router.navigate(['/customer/orders']);
      },
      error: (error) => {
        this.errorMessage =
          error.error?.message || 'Unable to place your order. Please try again.';

        this.isSubmitting = false;
      }
    });
  }
}