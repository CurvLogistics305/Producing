import { DatePipe, NgIf } from '@angular/common';
import { Component, Input } from '@angular/core';
import { GetOrderDto } from 'src/DTOs/orders/getOrderDto';

@Component({
  selector: 'app-order-participants-card',
  standalone: true,
  imports: [NgIf, DatePipe],
  templateUrl: './order-participants-card.component.html',
  styleUrl: './order-participants-card.component.css',
})
export class OrderParticipantsCardComponent {
  @Input() order!: GetOrderDto;
}
