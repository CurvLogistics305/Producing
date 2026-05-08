import { Component, Input } from '@angular/core';
import { ShipmentCardHeaderComponent } from './shipment-card-header/shipment-card-header.component';
import { ShipmentCardFooterComponent } from './shipment-card-footer/shipment-card-footer.component';
import { ShipmentCardMapComponent } from './shipment-card-map/shipment-card-map.component';
import { ShipmentCardBodyComponent } from './shipment-card-body/shipment-card-body.component';

@Component({
  selector: 'app-shipments-card',
  standalone: true,
  imports: [
    ShipmentCardHeaderComponent,
    ShipmentCardFooterComponent,
    ShipmentCardMapComponent,
    ShipmentCardBodyComponent,
  ],
  templateUrl: './shipments-card.component.html',
  styleUrl: './shipments-card.component.css',
})
export class ShipmentsCardComponent {
  @Input() shipmentData: any; // Generic input to handle different types of data
  @Input() viewType: 'map' | 'invoice' | 'details' | undefined; // Define the type of view

  constructor() {}

  getShipmentType(): string {
    if (this.viewType === 'invoice') {
      return 'Invoice Status';
    } else if (this.viewType === 'details') {
      return 'Shipment Details';
    }
    return 'Transportation Shipment';
  }
}
