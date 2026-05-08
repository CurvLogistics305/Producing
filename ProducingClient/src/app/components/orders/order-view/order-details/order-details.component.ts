import { Component, EventEmitter, Input, Output } from '@angular/core';
import { GetOrderDto } from 'src/DTOs/orders/getOrderDto';
import { OrderHeaderCardComponent } from './order-header-card/order-header-card.component';
import { OrderParticipantsCardComponent } from './order-participants-card/order-participants-card.component';
import { OrderProductsCardComponent } from './order-products-card/order-products-card.component';
import { OrderTransportationCardComponent } from './order-transportation-card/order-transportation-card.component';
import { OrderSharesCardComponent } from './order-shares-card/order-shares-card.component';
import { OrderNotesCardComponent } from './order-notes-card/order-notes-card.component';

@Component({
  selector: 'app-order-details',
  standalone: true,
  imports: [
    OrderHeaderCardComponent,
    OrderParticipantsCardComponent,
    OrderProductsCardComponent,
    OrderTransportationCardComponent,
    OrderSharesCardComponent,
    OrderNotesCardComponent,
  ],
  templateUrl: './order-details.component.html',
  styleUrl: './order-details.component.css',
})
export class OrderDetailsComponent {
  @Input() order!: GetOrderDto;
  @Output() refresh = new EventEmitter<void>();

  onStatusUpdated(): void {
    this.refresh.emit();
  }
}
