import { NgFor, NgIf } from '@angular/common';
import { Component, Input } from '@angular/core';
import { GetOrderShareDto } from 'src/DTOs/orders/orderShare/getOrderShareDto';

@Component({
  selector: 'app-order-shares-card',
  standalone: true,
  imports: [NgFor, NgIf],
  templateUrl: './order-shares-card.component.html',
  styleUrl: './order-shares-card.component.css',
})
export class OrderSharesCardComponent {
  @Input() shares: GetOrderShareDto[] = [];

  initials(share: GetOrderShareDto): string {
    const u = share.user;
    if (!u) return '?';
    return `${u.firstName?.charAt(0) ?? ''}${u.lastName?.charAt(0) ?? ''}`.toUpperCase();
  }

  displayName(share: GetOrderShareDto): string {
    const u = share.user;
    if (!u) return share.userId;
    return `${u.firstName} ${u.lastName}`.trim();
  }
}
