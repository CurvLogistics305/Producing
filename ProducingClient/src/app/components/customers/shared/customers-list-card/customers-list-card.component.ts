import {
  Component,
  //EventEmitter,
  Input,
  // NgModule,
  // OnDestroy,
  // OnInit,
  // Output,
} from '@angular/core';
import { GetAddressDto } from 'src/DTOs/contacts/address/getAddressDto';
import { GetCountryDto } from 'src/DTOs/contacts/country/getCountryDto';
import { GetCustomerStatusDto } from 'src/DTOs/customers/customerStatus/getCustomerStatusDto';
import { GetCustomerDto } from 'src/DTOs/customers/getCustomerDto';
import { CommonModule, NgFor, NgIf } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { Router, RouterLink } from '@angular/router';
import { MatTooltipModule } from '@angular/material/tooltip';
import { GetEmailDto } from 'src/DTOs/contacts/email/getEmailDto';
import { GetOrderDto } from 'src/DTOs/orders/getOrderDto';

@Component({
  selector: 'app-customers-list-card',
  standalone: true,
  imports: [
    MatCardModule,
    NgFor,
    MatButtonModule,
    MatTooltipModule,
    NgIf,
    CommonModule
  ],
  templateUrl: './customers-list-card.component.html',
  styleUrl: './customers-list-card.component.css',
})
export class CustomersListCardComponent {
  @Input() customers: Array<
    GetCustomerDto & {
      address?: GetAddressDto & { country?: GetCountryDto };
      status?: GetCustomerStatusDto;
      email?: GetEmailDto;
      orders?: GetOrderDto[];
    }
  > = [];

  constructor(private router: Router) { }

  // Navigate to customer details
  onCustomerClick(customerId: number, name: string): void {
    this.router.navigate([
      '/customers',

      this.formatNameForUrl(name),
      customerId,
    ]);
  }

  formatNameForUrl(name: string): string {
    return name.toUpperCase().replace(/\s+/g, '-');
  }

  getCustomerInitials(name: string): string {
    if (!name) return '';
    const nameParts = name.trim().split(' ');
    const firstInitial = nameParts[0]?.charAt(0).toUpperCase() || '';
    const secondInitial =
      nameParts.length > 1 ? nameParts[1]?.charAt(0).toUpperCase() : '';
    const initials = firstInitial + secondInitial;
    return initials;
  }
}
