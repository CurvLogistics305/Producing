import { DatePipe, NgIf } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { Router } from '@angular/router';
import { GetOrderDto } from 'src/DTOs/orders/getOrderDto';
import { UserService } from 'src/services/shared/user.service';
import { OrderStatusChangeComponent } from '../../order-status-history/order-status-change/order-status-change.component';

@Component({
  selector: 'app-order-header-card',
  standalone: true,
  imports: [NgIf, DatePipe, OrderStatusChangeComponent],
  templateUrl: './order-header-card.component.html',
  styleUrl: './order-header-card.component.css',
})
export class OrderHeaderCardComponent {
  @Input() order!: GetOrderDto;
  @Output() statusUpdated = new EventEmitter<void>();

  constructor(
    private router: Router,
    private userService: UserService
  ) {}

  get canEditOrder(): boolean {
    if (!this.order) return false;
    if (this.order.orderStatusId === 6 && !this.userService.hasRole('Accountant')) return false;
    return true;
  }

  goToEdit(): void {
    this.router.navigate(['/orders/edit', this.order.orderId]);
  }

  onStatusUpdated(): void {
    this.statusUpdated.emit();
  }
}
