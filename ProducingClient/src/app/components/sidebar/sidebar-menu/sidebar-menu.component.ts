import { Component, Input, OnInit } from '@angular/core';
import { SidebarMenuItemComponent } from '../sidebar-menu-item/sidebar-menu-item.component';
import { NgFor } from '@angular/common';
import { UserService } from 'src/services/shared/user.service';

@Component({
  standalone: true,
  imports: [SidebarMenuItemComponent, NgFor],
  selector: 'app-sidebar-menu',
  templateUrl: './sidebar-menu.component.html',
  styleUrls: ['./sidebar-menu.component.css'],
})
export class SidebarMenuComponent implements OnInit {
  @Input() collapsed = false;

  constructor(private userService: UserService) { }

  filteredMenuItems: any[] = [];

  ngOnInit() {
    this.userService.currentUser$.subscribe(user => {
      this.filteredMenuItems = this.menuItems.filter(item => {
        // If no roles defined → show to everyone
        if (!item.roles || item.roles.length === 0) {
          return true;
        }

        // Check if user has at least one required role
        return item.roles.some((role: string) =>
          user?.roles?.includes(role)
        );
      });
    });
  }

  menuItems = [
    {
      title: 'Dashboard',
      icon: 'dashboard',
      link: '/home',
      submenu: []
    },
    {
      title: 'Orders',
      icon: 'orders',
      link: '/orders',
      submenu: []
    },
    // {
    //   title: 'Shipments',
    //   icon: 'shipments',
    //   link: '/shipments',
    //   comingSoon: true,
    //   submenu: []
    // },
    {
      title: 'Products',
      icon: 'inventory',
      link: '/products',
      submenu: []
    },
    {
      title: 'Customers',
      icon: 'user',
      link: '/customers',
      submenu: [
        { title: 'Credit Applications', link: '/customers/credit-applications' },
        // { title: 'Shippers', link: '/shippers' }
      ]
    },
    {
      title: 'Shippers',
      icon: 'user',
      link: '/shippers'
    },
    {
      title: 'Growers',
      icon: 'user',
      link: '/growers'
    },
    {
      title: 'Carriers',
      icon: 'truck-icon',
      link: '/carriers',
      submenu: []
    },
    {
      title: 'Contacts',
      icon: 'user',
      link: '/contacts',
      submenu: []
    },
    // {
    //   title: 'Chat',
    //   icon: 'chat',
    //   link: '/chat',
    //   submenu: []
    // },
    {
      title: 'Documents',
      icon: 'orders',
      link: '/documents',
      submenu: []
    },
    {
      title: 'Reports',
      icon: 'orders',
      link: '/reports',
      submenu: []
    },

    // 🔥 Coming-soon modules retained
    // {
    //   title: 'Invoices',
    //   icon: 'invoice',
    //   link: '/invoices',
    //   comingSoon: true,
    //   submenu: []
    // },
    // {
    //   title: 'Tasks',
    //   icon: 'tasks',
    //   link: '/tasks',
    //   comingSoon: true,
    //   submenu: []
    // },
    // {
    //   title: 'Calendar',
    //   icon: 'calendar',
    //   link: '/calendar',
    //   comingSoon: true,
    //   submenu: []
    // },
    // Big section w/ submenu & comingSoon inside
    {
      title: 'Accounting',
      icon: 'accounting',
      link: '/accounting',
      roles: ['Accountant'],
      submenu: [
        { title: 'Payables', link: '/accounting/payables' },
        { title: 'A/P Aging', link: '/accounting/ap-aging' },
        { title: 'Receivables', link: '/accounting/receivables' },
        { title: 'A/R Aging', link: '/accounting/ar-aging' },
        { title: 'Financial Reports', link: '/accounting/financial-reports' },
        { title: 'Sales People', link: '/accounting/sales-people' },
        { title: 'Commissions', link: '/accounting/commissions' },
        { title: 'Settings', link: '/accounting/settings' }
      ]
    },

    {
      title: 'QuickBooks',
      icon: 'accounting',
      link: '/quickbooks',
      comingSoon: true,
      submenu: []
    }
  ];
}
// export class SidebarMenuComponent {
//   menuItems = [
//     {
//       title: 'Dashboard',
//       icon: 'dashboard',
//       link: '/home',
//       submenu: [
//         { title: 'Overview', link: '/home' },
//         { title: 'Analytics', link: '/analytics', comingSoon: true },
//       ],
//     },
//     {
//       title: 'Orders',
//       icon: 'orders',
//       link: '/orders',
//       submenu: [],
//     },
//     {
//       title: 'Shipments',
//       icon: 'shipments',
//       link: '/shipments',
//       comingSoon: true,
//       submenu: [],
//     },

//     {
//       title: 'Products',
//       icon: 'inventory',
//       link: '/products',
//       submenu: [],
//     },
//     {
//       title: 'Customers',
//       icon: 'user',
//       link: '/customers',
//       submenu: [
//         { title: 'Credit Applications', link: '/customers/credit-applications'},
//         { title: 'Shippers', link: '/shippers' }
//       ],
//     },
//     {
//       title: 'Carriers',
//       //NOTE: Ndreqe
//       icon: 'truck-icon',
//       link: '/carriers',
//       submenu: [],
//     },
//     {
//       title: 'Contacts',
//       //NOTE: Ndreqe
//       icon: 'user',
//       link: '/contacts',
//       submenu: [],
//     },
//     {
//       title: 'Chat',
//       icon: 'chat',
//       link: '/chat',
//       submenu: [],
//     },
//     {
//       title: 'Documents',
//       icon: 'orders',
//       link: '/documents',
//       submenu: [],
//     },
//     {
//       title: 'Reports',
//       icon: 'orders',
//       link: '/reports',
//       submenu: [],
//     },
//     {
//       title: 'Invoices',
//       icon: 'invoice',
//       link: '/invoices',
//       comingSoon: true,
//       submenu: [],
//     },
//     {
//       title: 'Tasks',
//       icon: 'tasks',
//       link: '/tasks',
//       comingSoon: true,
//       submenu: [],
//     },
//     {
//       title: 'Calendar',
//       icon: 'calendar',
//       link: '/calendar',
//       comingSoon: true,
//       submenu: [],
//     },
//     {
//       title: 'Accounting',
//       icon: 'accounting',
//       link: '/accounting',
//       comingSoon: true,
//       submenu: [
//         { title: 'Payables', link: '/payables', comingSoon: true },
//         { title: 'Receivables', link: '/receivables', comingSoon: true },
//         { title: 'Financial Reports', link: '/financial-reports', comingSoon: true },
//       ],
//     },
//     {
//       title: 'QuickBooks',
//       icon: 'accounting',
//       link: '/quickbooks',
//       comingSoon: true,
//       submenu: [],
//     },
//   ];
// }
