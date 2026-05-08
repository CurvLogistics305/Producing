import { Component, OnInit } from '@angular/core';
import { GetOrderDto } from 'src/DTOs/orders/getOrderDto';
import { ShipmentCardHeaderComponent } from '../shipments-card/shipment-card-header/shipment-card-header.component';
import { ShipmentDetailsMapComponent } from './shipment-details-map/shipment-details-map.component';
import { ShipmentDetailsStatusComponent } from './shipment-details-status/shipment-details-status.component';
import { MatTab, MatTabGroup } from '@angular/material/tabs';
@Component({
  selector: 'app-shipment-details-page',
  templateUrl: './shipment-details-page.component.html',
  styleUrl: './shipment-details-page.component.css',
  standalone: true,
  imports: [ShipmentCardHeaderComponent, ShipmentDetailsMapComponent, ShipmentDetailsStatusComponent, MatTab, MatTabGroup]
})
export class ShipmentDetailsPageComponent implements OnInit {
  shipmentData: any;

  constructor() { }

  ngOnInit(): void {
    this.shipmentData = {
      shipmentId: 5001,
      customId: 'SHIP-54321',
      type: 'LTL',
      orderId: 101,
      order: {
        orderId: 101,
        customId: 'ORD-78910',
        orderType: 'Online',
        orderStatus: 'Shipped',
        author: 'Jane Smith',
        createdDate: new Date('2024-09-15T08:30:00Z'),
        lastUpdatedOn: new Date('2024-09-20T10:00:00Z'),
        customerName: 'John Doe',
        carrierName: 'Bel Cargo',
        vendorName: 'TechVendor Inc.',
        origin: {
          locationId: 1,
          address: '123 Main St',
          city: 'New York',
          state: 'NY',
          country: 'USA',
          postalCode: '10001',
        },
        destination: {
          locationId: 2,
          address: '456 Oak St',
          city: 'Los Angeles',
          state: 'CA',
          country: 'USA',
          postalCode: '90001',
        },
        startDate: new Date('2024-09-25T08:00:00Z'),
        endDate: new Date('2024-10-01T18:00:00Z'),
        products: [
          {
            productId: 1,
            productName: 'Smartphone',
            quantity: 2,
            unitPrice: 499.99,
            totalPrice: 999.98,
          },
          {
            productId: 2,
            productName: 'Headphones',
            quantity: 1,
            unitPrice: 199.99,
            totalPrice: 199.99,
          },
        ],
        costs: [
          {
            costId: 1,
            description: 'Shipping Cost',
            amount: 50.0,
            currency: 'USD',
          },
          {
            costId: 2,
            description: 'Tax',
            amount: 75.0,
            currency: 'USD',
          },
        ],
      },
      shipmentStatusId: 2001,
      shipmentStatus: {
        shipmentStatusId: 2001,
        statusCode: 'In Transit',
        notes: 'On time',
        description: 'Shipment is on the way',
        category: 'Standard',
        nextLocationType: 'Warehouse',
        globalLocationId: 3,
        runningLate: null,
        locations: [],
        shipmentDates: [],
      },
      shipmentStartDateId: 3001,
      startDate: {
        shipmentDateId: 3001,
        type: 'Start',
        date: new Date('2024-09-25T08:00:00Z'),
        timeZone: 'EST',
      },
      shipmentEndDateId: 3002,
      endDate: {
        shipmentDateId: 3002,
        type: 'End',
        date: new Date('2024-10-01T18:00:00Z'),
        timeZone: 'PST',
      },
      ltlShipment: true,
      phase: 'In Transit',
      details: 'Shipment is proceeding smoothly',
      origin: 'New York, NY',
      destination: 'Los Angeles, CA',
      transportationId: 4001,
      transportation: {
        transportationId: 4001,
        mode: 'Air',
        serviceType: 'Express',
      },
      trackingId: 6001,
      tracking: {
        trackingId: 6001,
        description: 'Shipment tracking active',
        source: 'FedEx',
        frequency: 30,
        isTracking: true,
        isTrackable: true,
        deltaDistance: 100.5,
        deltaTime: 120,
        createdOn: new Date('2024-09-15T08:30:00Z'),
        deviceCreatedOn: new Date('2024-09-15T08:30:00Z'),
        addressId: 1,
        address: {
          locationId: 1,
          address: '123 Main St',
          city: 'New York',
          state: 'NY',
          country: 'USA',
          postalCode: '10001',
        },
        routeStepId: 7001,
        routeSteps: null,
        lastEtaDetailId: 8001,
        lastEtaDetail: null,
      },
      laneId: 9001,
      lane: {
        laneId: 9001,
        start: 'New York',
        end: 'Los Angeles',
      },
    };
  }
}
