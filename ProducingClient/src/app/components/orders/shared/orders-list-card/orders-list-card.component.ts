import { NgFor, NgIf, CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTooltipModule } from '@angular/material/tooltip';
import { Router } from '@angular/router';
import { GetOrderDto } from 'src/DTOs/orders/getOrderDto';
import { GetOrderStatusDto } from 'src/DTOs/orders/orderStatus/getOrderStatusDto';

@Component({
  selector: 'app-orders-list-card',
  standalone: true,
  imports: [
    MatCardModule,
    NgFor,
    MatButtonModule,
    MatTooltipModule,
    NgIf,
    CommonModule
  ],
  templateUrl: './orders-list-card.component.html',
  styleUrl: './orders-list-card.component.css'
})
export class OrdersListCardComponent {
  @Input() orders: Array<
    GetOrderDto & {
      status?: GetOrderStatusDto;
    }
  > = [];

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