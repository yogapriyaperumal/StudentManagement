
import { Component, OnInit, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';

import { CartService } from '../../../services/cart.service';
import { Cart as CartModel } from '../../../models/cart';
import { CartItem } from '../../../models/cart-item';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './cart.html'
})
export class Cart implements OnInit {

  private cartService = inject(CartService);
  private router = inject(Router);

  cart: CartModel | null = null;
  loading = false;
  error = '';
  successMessage = '';

  ngOnInit(): void {
    this.loadCart();
  }

  loadCart(): void {
    this.loading = true;
    this.error = '';

    this.cartService.getCart().subscribe({
      next: data => {
        this.cart = data;
        this.loading = false;
      },
      error: err => {
        this.error = err.error?.message ?? 'Unable to load shopping cart.';
        this.loading = false;
      }
    });
  }

  updateQuantity(item: CartItem, quantity: number): void {
    if (quantity < 1 || quantity > 100) {
      return;
    }

    this.cartService.updateItem(item.cartItemId, { quantity }).subscribe({
      next: data => {
        this.cart = data;
        this.successMessage = 'Cart updated successfully.';
        this.error = '';
      },
      error: err => {
        this.error = err.error?.message ?? 'Unable to update cart.';
      }
    });
  }

  removeItem(item: CartItem): void {
    if (!confirm(`Remove ${item.productName} from cart?`)) {
      return;
    }

    this.cartService.removeItem(item.cartItemId).subscribe({
      next: data => {
        this.cart = data;
        this.successMessage = 'Item removed from cart.';
        this.error = '';
      },
      error: err => {
        this.error = err.error?.message ?? 'Unable to remove item.';
      }
    });
  }

  goToCheckout(): void {
    if (!this.cart || this.cart.items.length === 0) {
      return;
    }

    this.router.navigate(['/customer/checkout']);
  }
}
