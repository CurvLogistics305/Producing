import { CurrencyPipe, NgFor, NgIf } from '@angular/common';
import { Component, Input } from '@angular/core';
import { GetOrderProductDto } from 'src/DTOs/orders/orderProduct/getOrderProductDto';

@Component({
  selector: 'app-order-products-card',
  standalone: true,
  imports: [NgFor, NgIf, CurrencyPipe],
  templateUrl: './order-products-card.component.html',
  styleUrl: './order-products-card.component.css',
})
export class OrderProductsCardComponent {
  @Input() products: GetOrderProductDto[] = [];
  @Input() totalCost?: number | null;

  get totalPrice(): number {
    return this.products.reduce((sum, p) => sum + (p.price * p.orderedQuantity), 0);
  }

  get totalCostCalc(): number {
    return this.products.reduce((sum, p) => sum + (p.cost * p.orderedQuantity), 0);
  }
}
