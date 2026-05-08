import { DecimalPipe, NgIf } from '@angular/common';
import { Component, Input } from '@angular/core';
import { GetTransportationDto } from 'src/DTOs/shipments/transportation/getTransportationDto';

@Component({
  selector: 'app-order-transportation-card',
  standalone: true,
  imports: [NgIf, DecimalPipe],
  templateUrl: './order-transportation-card.component.html',
  styleUrl: './order-transportation-card.component.css',
})
export class OrderTransportationCardComponent {
  @Input() transportation?: GetTransportationDto | null;
}
