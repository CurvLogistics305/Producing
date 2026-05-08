import { NgFor, NgIf } from '@angular/common';
import { Component } from '@angular/core';

@Component({
  selector: 'app-customer-shipments-card',
  standalone: true,
  imports: [NgFor, NgIf],
  templateUrl: './customer-shipments-card.component.html',
  styleUrl: './customer-shipments-card.component.css',
})
export class CustomerShipmentsCardComponent {
  shipments = [
    {
      icon: '/assets/shipment1.png',
      title: 'Shipment #12345',
      description: 'Shipping to New York, USA.',
      date: 'Dec 5, 2024',
      budget: '$1,500.00',
      progress: 75,
      status: 'In Transit',
      statusBadgeColor: 'badge-light-warning',
      statusColor: 'bg-warning',
      users: [
        {
          src: '/assets/user1.jpg',
          state: 'primary',
          title: 'John Doe',
          initials: 'JD',
        },
        { src: '', state: 'success', title: 'Jane Smith', initials: 'JS' },
      ],
    },
    {
      icon: '/assets/shipment2.png',
      title: 'Shipment #67890',
      description: 'Delivery to Bronx, US.',
      date: 'Dec 10, 2024',
      budget: '$3,200.00',
      progress: 50,
      status: 'Pending',
      statusBadgeColor: 'badge-light-info',
      statusColor: 'bg-info',
      users: [
        {
          src: '/assets/user2.jpg',
          state: 'danger',
          title: 'Mark Wilson',
          initials: 'MW',
        },
      ],
    },
  ];
}
