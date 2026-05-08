import { NgIf } from '@angular/common';
import { Component, Input } from '@angular/core';
import { GetCustomerDto } from 'src/DTOs/customers/getCustomerDto';

@Component({
  selector: 'app-customer-details',
  standalone: true,
  imports: [
    NgIf
  ],
  templateUrl: './customer-details.component.html',
  styleUrl: './customer-details.component.css'
})
export class CustomerDetailsComponent {
  @Input() buyer?: GetCustomerDto | null;
  @Input() shipper?: GetCustomerDto | null;
  @Input() grower?: GetCustomerDto | null;

  getRoles(customer?: GetCustomerDto | null): string {
    if (!customer?.roles?.length) return '';
    return customer.roles.map(r => r.name).join(', ');
  }

  getPrimaryEmail(customer?: GetCustomerDto | null): string {
    return customer?.emails?.find(e => e.isPrimary)?.emailAddress ?? '—';
  }

  getPrimaryPhone(customer?: GetCustomerDto | null): string {
    return customer?.phones?.find(p => p.isPrimary)?.number ?? '—';
  }

  getPrimaryAddress(customer?: GetCustomerDto | null): string {
    if (!customer?.addresses?.length) return '—';

    const primary =
      customer.addresses.find(a => a.isPrimary) ?? customer.addresses[0];

    return `${primary.line1}, ${primary.city}`;
  }
}
