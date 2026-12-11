
export enum PaymentMethod {
  CashOnDelivery = 1,
  Card = 2,
  UPI = 3
}

export interface CreateOrder {
  shippingAddress: string;
  paymentMethod: PaymentMethod;
}
