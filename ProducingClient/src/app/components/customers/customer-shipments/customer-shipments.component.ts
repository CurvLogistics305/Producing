import { NgClass, NgFor, NgIf } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { ShipmentsService } from 'src/services/components/shipments/shipments.service';

@Component({
  selector: 'app-customer-shipments',
  standalone: true,
  imports: [NgFor, NgClass, NgIf],
  templateUrl: './customer-shipments.component.html',
  styleUrls: ['./customer-shipments.component.css'],
})
export class CustomerShipmentsComponent implements OnInit {
  shipments: any[] = []; // Replace 'any' with appropriate shipment DTO if available
  customerId: number | null = null;
  isLoading = true;
  error: string | null = null;

  constructor(
    private route: ActivatedRoute,
    private shipmentsService: ShipmentsService
  ) {}

  ngOnInit(): void {
    // Retrieve the customerId from the parent route parameters
    this.route.parent?.paramMap.subscribe((params) => {
      const id = params.get('customerId');
      this.customerId = id ? parseInt(id, 10) : null;

      if (this.customerId) {
        this.loadShipments();
      }
    });
  }

  loadShipments(): void {
    if (!this.customerId) {
      this.error = 'Invalid customer ID.';
      this.isLoading = false;
      return;
    }

    // Fetch shipments for the customer using the service
    this.shipmentsService.getAllShipments().subscribe({
      next: (data: any[]) => {
        // Filter shipments by customer ID if required
        this.shipments = data.filter(
          (shipment: { customerId: number | null }) =>
            shipment.customerId === this.customerId
        );
        this.isLoading = false;
      },
      error: (err: any) => {
        this.error = 'Failed to load shipments.';
        console.error('Error fetching shipments:', err);
        this.isLoading = false;
      },
    });
  }

  getStatusBadgeColor(status: string): string {
    switch (status) {
      case 'Delivered':
        return 'inline-flex items-center rounded-md bg-green-50 px-2 py-1 text-xs font-medium text-green-700 ring-1 ring-inset ring-green-600/20';
      case 'In Transit':
        return 'badge-light-info';
      case 'Pending':
        return 'badge-light-warning';
      case 'Shipped':
        return 'badge-light-primary';
      default:
        return 'badge-light-secondary';
    }
  }

  getProgress(status: string): number {
    switch (status) {
      case 'Delivered':
        return 100;
      case 'In Transit':
        return 75;
      case 'Shipped':
        return 50;
      case 'Pending':
        return 25;
      default:
        return 0;
    }
  }
}
