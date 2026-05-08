import { Component } from '@angular/core';
import { ShipmentStatusComponent } from './shipment-status/shipment-status.component';

@Component({
  selector: 'app-shipment-table',
  standalone: true,
  imports: [ShipmentStatusComponent],
  templateUrl: './shipment-table.component.html',
  styleUrl: './shipment-table.component.css',
})
export class ShipmentTableComponent {}
