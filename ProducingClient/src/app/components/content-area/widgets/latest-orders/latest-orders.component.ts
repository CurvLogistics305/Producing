import { CommonModule } from '@angular/common';
import { Component, Input, NgModule } from '@angular/core';

@Component({
  selector: 'app-latest-orders',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './latest-orders.component.html',
  styleUrl: './latest-orders.component.css',
})
export class LatestOrdersComponent {
  @Input() widgetClasses: string = '';
  selectedTab = 0;

  // Static data for the tabs
  items = [
    [
      {
        icon: { file: 'scroll', color: 'success' },
        info: {
          title: 'Media Device',
          description: 'Voice and video recorder',
        },
        date: '5 day ago',
        badge: { label: 'Delivered', color: 'success' },
      },
      {
        icon: { file: 'category', color: 'danger' },
        info: { title: 'Special Meal', description: 'Quona Rice' },
        date: '2 day ago',
        badge: { label: 'Delivered', color: 'danger' },
      },
      {
        icon: { file: 'compass', color: 'primary' },
        info: { title: 'New Users', description: 'Awesome Users' },
        date: '4 day ago',
        badge: { label: 'Delivered', color: 'primary' },
      },
      {
        icon: { file: 'abstract-26', color: 'warning' },
        info: { title: 'Active Customers', description: 'Best Customers' },
        date: '1 day ago',
        badge: { label: 'Delivered', color: 'warning' },
      },
      {
        icon: { file: 'bucket', color: 'info' },
        info: { title: 'Strawberry Boxes', description: 'From Spain' },
        date: '7 day ago',
        badge: { label: 'Delivered', color: 'info' },
      },
    ],
    [
      {
        icon: { file: 'abstract-41', color: 'info' },
        info: { title: 'Strawberry Boxes', description: 'From Spain' },
        date: '4 week ago',
        badge: { label: 'Delivered', color: 'info' },
      },
      {
        icon: { file: 'category', color: 'danger' },
        info: { title: 'Special Meal', description: 'Quona Rice' },
        date: '2 week ago',
        badge: { label: 'Delivered', color: 'danger' },
      },
      {
        icon: { file: 'abstract-26', color: 'warning' },
        info: { title: 'Active Customers', description: 'Best Customers' },
        date: '5 week ago',
        badge: { label: 'Delivered', color: 'warning' },
      },
    ],
    [
      {
        icon: { file: 'package', color: 'success' },
        info: {
          title: 'Media Device',
          description: 'Voice and video recorder',
        },
        date: '3 month ago',
        badge: { label: 'Delivered', color: 'success' },
      },
      {
        icon: { file: 'category', color: 'danger' },
        info: { title: 'Special Meal', description: 'Quona Rice' },
        date: '5 month ago',
        badge: { label: 'Delivered', color: 'danger' },
      },
      {
        icon: { file: 'abstract-26', color: 'warning' },
        info: { title: 'Active Customers', description: 'Best Customers' },
        date: '6 month ago',
        badge: { label: 'Delivered', color: 'warning' },
      },
      {
        icon: { file: 'abstract-41', color: 'info' },
        info: { title: 'Strawberry Boxes', description: 'From Spain' },
        date: '4 month ago',
        badge: { label: 'Delivered', color: 'info' },
      },
    ],
  ];

  // Method to select tab
  selectTab(index: number) {
    this.selectedTab = index;
  }
}
