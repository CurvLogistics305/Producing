import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { CustomerService } from 'src/services/components/customers/customer.service';
import { ShipmentsService } from 'src/services/components/shipments/shipments.service';
import { GetCustomerDto } from 'src/DTOs/customers/getCustomerDto';
import { GetShipmentDto } from 'src/DTOs/shipments/getShipmentDto';
import { CardComponent } from '../shared/card/card.component';
import { NgFor, NgIf } from '@angular/common';

@Component({
  selector: 'app-customer-summary',
  templateUrl: './customer-summary.component.html',
  styleUrls: ['./customer-summary.component.css'],
  standalone: true,
  imports: [CardComponent, NgIf, NgFor],
})
export class CustomerSummaryComponent implements OnInit {
  customerId: number | null = null;
  customerData: GetCustomerDto | null = null;
  recentShipments: GetShipmentDto[] = [];
  stats = {
    totalShipments: 0,
    revenue: 0,
    balance: 0, // Placeholder for customer balance
    customerSince: '', // Placeholder for customer creation date
  };
  isLoading = true;
  error: string | null = null;

  constructor(
    private route: ActivatedRoute,
    private customerService: CustomerService,
    private shipmentsService: ShipmentsService
  ) {}

  ngOnInit(): void {
    // Get customerId from the route
    this.route.parent?.paramMap.subscribe((params) => {
      const id = params.get('customerId');
      this.customerId = id ? parseInt(id, 10) : null;

      if (this.customerId) {
        this.fetchCustomerSummary();
      } else {
        this.error = 'Invalid customer ID.';
        this.isLoading = false;
      }
    });
  }

  // Fetch customer details and shipments
  fetchCustomerSummary(): void {
    if (!this.customerId) {
      this.error = 'Customer ID is required.';
      this.isLoading = false;
      return;
    }

    // Fetch customer data
    this.customerService.getCustomerById(this.customerId).subscribe({
      next: (customer) => {
        this.customerData = customer;
        console.log(this.customerData),
          (this.stats.customerSince = '2020-01-01'); // Placeholder value
        this.stats.balance = 10000; // Placeholder balance value

        // Fetch shipments for the customer
        this.shipmentsService.getAllShipments().subscribe({
          next: (shipments) => {
            const customerShipments = shipments.filter(
              (shipment) =>
                shipment.customId === this.customerData!.customerId.toString()
            );

            this.recentShipments = customerShipments.slice(0, 5); // Get the latest 5 shipments
            this.stats.totalShipments = customerShipments.length;

            // Calculate revenue
            this.stats.revenue = customerShipments.reduce(
              (total, shipment) =>
                total + this.calculateShipmentRevenue(shipment),
              0
            );

            this.isLoading = false;
          },
          error: (err) => {
            console.error('Error fetching shipments:', err);
            this.error = 'Failed to load shipments. Please try again later.';
            this.isLoading = false;
          },
        });
      },
      error: (err) => {
        console.error('Error fetching customer:', err);
        this.error = 'Failed to load customer data. Please try again later.';
        this.isLoading = false;
      },
    });
  }

  // Placeholder revenue calculation
  calculateShipmentRevenue(shipment: GetShipmentDto): number {
    // Replace this logic with actual revenue calculation
    return 500; // Example: Each shipment adds $500 revenue
  }

  // Retry fetching the data
  retryFetchData(): void {
    this.error = null;
    this.isLoading = true;
    this.fetchCustomerSummary();
  }
}
