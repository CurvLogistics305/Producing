import { CommonModule } from '@angular/common';
import { Component, Input, input, OnChanges, SimpleChanges } from '@angular/core';
import { GetOrderDto } from 'src/DTOs/orders/getOrderDto';
import { GetOrderStatusHistoryDto } from 'src/DTOs/orders/orderStatusHistory/getOrderStatusHistoryDto';
import { OrderStatusHistoryService } from 'src/services/components/orders/order-status-history.service';

@Component({
  selector: 'app-order-status-history',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './order-status-history.component.html',
  styleUrl: './order-status-history.component.css'
})
export class OrderStatusHistoryComponent implements OnChanges {

  @Input() order?: GetOrderDto | null;

  history: GetOrderStatusHistoryDto[] = [];
  loading = false;

  constructor(
    private orderStatusHistoryService: OrderStatusHistoryService
  ) { }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['order'] && this.order?.orderId) {
      this.loadHistory();
    }
  }

  loadHistory() {
    if (!this.order) return;

    this.loading = true;

    this.orderStatusHistoryService
      .getOrderStatusHistoryByOrderId(this.order.orderId)
      .subscribe({
        next: (history) => {
          this.history = history;
          this.loading = false;
        },
        error: () => {
          this.loading = false;
        }
      });
  }

  getStatusIcon(status: string) {
    switch (status?.toLowerCase()) {
      case 'order': return '📦';
      case 'pre-stage': return '🏗';
      case 'in-transit': return '🚚';
      case 'shipped': return '🚛';
      case 'hold': return '⛔';
      case 'posted': return '🧾';
      default: return '📍';
    }
  }

  getStatusColor(status: string) {
    switch (status?.toLowerCase()) {
      case 'order': return 'status-order';
      case 'pre-stage': return 'status-prestage';
      case 'in-transit': return 'status-transit';
      case 'shipped': return 'status-shipped';
      case 'hold': return 'status-hold';
      case 'posted': return 'status-posted';
      default: return 'status-default';
    }
  }
}