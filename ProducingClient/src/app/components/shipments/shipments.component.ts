import { Component, Input } from '@angular/core';
import { ShipmentTableHeaderComponent } from './shipment-table/shipment-table-header/shipment-table-header.component';
import { NgIf } from '@angular/common';
import { ShipmentTableComponent } from './shipment-table/shipment-table.component';
import { ShipmentsPlanCardComponent } from './shipments-plan-card/shipments-plan-card.component';
import { ShipmentsCardComponent } from './shipments-card/shipments-card.component';
import { ShipmentsBillCardComponent } from './shipments-bill-card/shipments-bill-card.component';
import { TopBarComponent } from '../shared/topbar/topbar.component';

@Component({
  standalone: true,
  imports: [
    NgIf,
    ShipmentTableComponent,
    ShipmentsPlanCardComponent,
    ShipmentsPlanCardComponent,
    ShipmentsCardComponent,
    ShipmentsBillCardComponent,
    TopBarComponent,
  ],
  selector: 'app-shipments',
  templateUrl: './shipments.component.html',
  styleUrls: ['./shipments.component.css'],
})
export class ShipmentsComponent {
  showTable: boolean = true;
  // Define filters
  filters = [
    {
      label: 'Shipment ID',
      type: 'text',
    },
    {
      label: 'Status',
      type: 'dropdown',
      options: [
        { label: 'Pending', value: 'pending' },
        { label: 'Shipped', value: 'shipped' },
        { label: 'Delivered', value: 'delivered' },
      ],
    },
    {
      label: 'Date',
      type: 'text',
    },
  ];

  ngOnInit(): void {
    // Retrieve the saved preference from localStorage when the component initializes
    const savedPreference = localStorage.getItem('viewPreference');
    if (savedPreference !== null) {
      this.showTable = JSON.parse(savedPreference);
    }
  }

  toggleView(showTable: boolean): void {
    this.showTable = showTable;
    localStorage.setItem('viewPreference', JSON.stringify(this.showTable));
  }
  // Handle text filter changes
  onTextFilterChanged(filter: { label: string; value: string }): void {
    console.log(`Text filter applied:`, filter);
    // Add logic to filter shipments based on text input
  }

  // Handle dropdown filter changes
  onDropdownFilterChanged(filter: { label: string; value: string }): void {
    console.log(`Dropdown filter applied:`, filter);
    // Add logic to filter shipments based on dropdown selection
  }
}
