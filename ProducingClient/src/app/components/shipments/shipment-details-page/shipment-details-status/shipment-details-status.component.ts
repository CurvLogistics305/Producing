import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-shipment-details-status',
  templateUrl: './shipment-details-status.component.html',
  styleUrl: './shipment-details-status.component.css',
})
export class ShipmentDetailsStatusComponent {
  @Input() shipmentData: any;
}
