import { CommonModule, NgFor } from '@angular/common';
import { Component, Input } from '@angular/core';
import { Router } from '@angular/router';
import { GetOrderDto } from 'src/DTOs/orders/getOrderDto';
import { GetOrderStatusDto } from 'src/DTOs/orders/orderStatus/getOrderStatusDto';

@Component({
  selector: 'app-orders-list-table',
  standalone: true,
  imports: [
    CommonModule,
    NgFor
  ],
  templateUrl: './orders-list-table.component.html',
  styleUrl: './orders-list-table.component.css'
})
export class OrdersListTableComponent {
  @Input() orders: Array<
    GetOrderDto & {
      status?: GetOrderStatusDto;
    }
  > = [];

  @Input() viewMode: 'card' | 'table' = 'card'; // Default to 'card'
  constructor(private router: Router) { }

  // Navigate to order details
  onOrderClick(orderId: number, customId: string): void {
    this.router.navigate([
      '/orders',

      this.formatNameForUrl(customId),
      orderId,
    ]);
  }

  formatNameForUrl(customId: string): string {
    return customId.toUpperCase().replace(/\s+/g, '-');
  }

  getOrderCustomerInitials(name: string): string {
    if (!name) return '';
    const nameParts = name.trim().split(' ');
    const firstInitial = nameParts[0]?.charAt(0).toUpperCase() || '';
    const secondInitial =
      nameParts.length > 1 ? nameParts[1]?.charAt(0).toUpperCase() : '';
    const initials = firstInitial + secondInitial;
    return initials;
  }
}
