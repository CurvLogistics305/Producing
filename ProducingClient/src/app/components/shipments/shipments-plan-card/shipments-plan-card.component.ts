import { Component } from '@angular/core';
import { ShipmentCardBodyComponent } from '../shipments-card/shipment-card-body/shipment-card-body.component';
import { ShipmentCardHeaderComponent } from '../shipments-card/shipment-card-header/shipment-card-header.component';
import { ShipmentCardMapComponent } from '../shipments-card/shipment-card-map/shipment-card-map.component';
import { ShipmentCardFooterComponent } from '../shipments-card/shipment-card-footer/shipment-card-footer.component';

@Component({
  selector: 'app-shipments-plan-card',
  standalone: true,
  imports: [
    ShipmentCardBodyComponent,
    ShipmentCardHeaderComponent,
    ShipmentCardMapComponent,
    ShipmentCardFooterComponent,
  ],
  templateUrl: './shipments-plan-card.component.html',
  styleUrl: './shipments-plan-card.component.css',
})
export class ShipmentsPlanCardComponent {}
