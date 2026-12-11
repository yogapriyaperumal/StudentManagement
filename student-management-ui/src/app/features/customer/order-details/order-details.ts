import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { DatePipe, CurrencyPipe } from '@angular/common';

import { OrderService } from '../../../services/order.service';
import {
  OrderResponse,
  OrderStatus,
  PaymentStatus
} from '../../../models/orders/order-response.model';

@Component({
  selector: 'app-order-details',
  standalone: true,
  imports: [DatePipe, CurrencyPipe],
  templateUrl: './order-details.html',
  styleUrl: './order-details.css'
})
export class OrderDetails implements OnInit {

  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private orderService = inject(OrderService);

  order: OrderResponse | null = null;

  isLoading = false;
  errorMessage = '';

  orderStatus = OrderStatus;
  paymentStatus = PaymentStatus;

  ngOnInit(): void {
    const orderId = Number(this.route.snapshot.paramMap.get('id'));

    if (!Number.isInteger(orderId) || orderId <= 0) {
      this.errorMessage = 'Invalid order ID.';
      return;
    }

    this.loadOrder(orderId);
  }

  loadOrder(orderId: number): void {
    this.isLoading = true;

    this.orderService.getOrderById(orderId).subscribe({
      next: (response) => {
        this.order = response;
        this.isLoading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load order details.';
        this.isLoading = false;
      }
    });
  }

  goBack(): void {
    this.router.navigate(['/customer/orders']);
  }
}