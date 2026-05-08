import { Component, EventEmitter, Output } from '@angular/core';
import { NgClass, NgFor, NgIf } from '@angular/common';

@Component({
  selector: 'app-notifications',
  standalone: true,
  imports: [NgIf, NgFor],
  templateUrl: './notifications.component.html',
  styleUrl: './notifications.component.css',
})
export class NotificationsComponent {
  @Output() notificationClicked = new EventEmitter<void>();
  @Output() notificationDismissed = new EventEmitter<number>();

  dropdownOpen = false;

  notifications = [
    {
      id: 1,
      category: 'Order',
      message: 'Order #1234 shipped',
      timestamp: '2 min ago',
      read: false,
    },
    {
      id: 2,
      category: 'Note',
      message: 'New note added',
      timestamp: '10 min ago',
      read: false,
    },
    {
      id: 3,
      category: 'Chat',
      message: 'New message from John',
      timestamp: '1 hour ago',
      read: true,
    },
  ];

  toggleDropdown() {
    this.dropdownOpen = !this.dropdownOpen;
    this.notificationClicked.emit(); // notify header
  }

  markAllAsRead() {
    this.notifications.forEach((n) => (n.read = true));
  }

  dismissNotification(id: number) {
    this.notifications = this.notifications.filter((n) => n.id !== id);
    this.notificationDismissed.emit(id); // notify header
  }

  get hasUnread(): boolean {
    return this.notifications.some((n) => !n.read);
  }
}
