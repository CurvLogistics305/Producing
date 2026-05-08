import { Component } from '@angular/core';
import { ShipmentCardBodyComponent } from '../shipments-card/shipment-card-body/shipment-card-body.component';
import { ShipmentCardHeaderComponent } from '../shipments-card/shipment-card-header/shipment-card-header.component';
import { ShipmentCardMapComponent } from '../shipments-card/shipment-card-map/shipment-card-map.component';
import { ShipmentCardFooterComponent } from '../shipments-card/shipment-card-footer/shipment-card-footer.component';

@Component({
  standalone: true,
  imports: [
    ShipmentCardBodyComponent,
    ShipmentCardHeaderComponent,
    ShipmentCardMapComponent,
    ShipmentCardFooterComponent,
  ],
  selector: 'app-shipments-bill-card',
  templateUrl: './shipments-bill-card.component.html',
  styleUrl: './shipments-bill-card.component.css',
})
export class ShipmentsBillCardComponent {}
