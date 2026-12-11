import { Component, OnInit, inject } from '@angular/core';
import { DatePipe, CurrencyPipe } from '@angular/common';
import { Router } from '@angular/router';

import { OrderService } from '../../../services/order.service';
import {
  OrderResponse,
  OrderStatus,
  PaymentStatus
} from '../../../models/orders/order-response.model';

@Component({
  selector: 'app-orders',
  standalone: true,
  imports: [DatePipe, CurrencyPipe],
  templateUrl: './orders.html',
  styleUrl: './orders.css'
})
export class Orders implements OnInit {

  private orderService = inject(OrderService);
  private router = inject(Router);

  orders: OrderResponse[] = [];

  isLoading = false;
  errorMessage = '';

  orderStatus = OrderStatus;
  paymentStatus = PaymentStatus;

  ngOnInit(): void {
    this.loadOrders();
  }

  loadOrders(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.orderService.getOrderHistory().subscribe({
      next: (response) => {
        this.orders = response;
        this.isLoading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load your orders.';
        this.isLoading = false;
      }
    });
  }

  viewOrder(orderId: number): void {
    this.router.navigate(['/customer/orders', orderId]);
  }

  cancelOrder(orderId: number): void {
    const confirmed = window.confirm(
      'Are you sure you want to cancel this order?'
    );

    if (!confirmed) {
      return;
    }

    this.orderService.cancelOrder(orderId).subscribe({
      next: () => {
        this.loadOrders();
      },
      error: (error) => {
        this.errorMessage =
          error.error?.message || 'Unable to cancel this order.';
      }
    });
  }
}