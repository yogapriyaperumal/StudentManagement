
export enum OrderStatus {
  Pending = 1,
  Confirmed = 2,
  Processing = 3,
  Shipped = 4,
  Delivered = 5,
  Cancelled = 6
}

export enum PaymentStatus {
  Pending = 1,
  Successful = 2,
  Failed = 3,
  Refunded = 4
}

export interface OrderItemResponse {
  orderItemId: number;
  productId: number;
  productName: string;
  unitPrice: number;
  quantity: number;
  subtotal: number;
}

export interface OrderResponse {
  orderId: number;
  orderDate: string;
  totalAmount: number;
  shippingAddress: string;
  status: OrderStatus;
  items: OrderItemResponse[];
  paymentStatus: PaymentStatus;
  paymentMethod: number;
  transactionReference: string | null;
}
