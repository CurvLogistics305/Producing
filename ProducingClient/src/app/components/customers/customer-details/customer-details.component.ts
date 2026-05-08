import { CommonModule, NgFor, NgIf } from '@angular/common';
import { Component, input, Input } from '@angular/core';
import { MatExpansionModule } from '@angular/material/expansion';
import { ActivatedRoute } from '@angular/router';
import { GetAddressDto } from 'src/DTOs/contacts/address/getAddressDto';
import { GetEmailDto } from 'src/DTOs/contacts/email/getEmailDto';
import { GetPhoneDto } from 'src/DTOs/contacts/phone/getPhoneDto';
import { GetCustomerGroupDto } from 'src/DTOs/customers/customerGroup/getCustomerGroupDto';
import { GetCustomerStatusDto } from 'src/DTOs/customers/customerStatus/getCustomerStatusDto';
import { GetCustomerDto } from 'src/DTOs/customers/getCustomerDto';
import { GetBillingDto } from 'src/DTOs/payments/billing/getBillingDto';

@Component({
  standalone: true,
  imports: [NgIf, NgFor, MatExpansionModule, CommonModule],
  selector: 'app-customer-details',
  templateUrl: './customer-details.component.html',
  styleUrls: ['./customer-details.component.css'],
})
export class CustomerDetailsComponent {
  @Input() customerEmails: GetEmailDto[] = [];
  @Input() customerEmail: GetEmailDto | null = null;

  @Input() customer: GetCustomerDto | null = null;
  @Input() customerStatus: GetCustomerStatusDto | null = null;
  @Input() customerPhones: GetPhoneDto[] = [];

  @Input() groups: GetCustomerGroupDto[] = [];
  @Input() addresses: GetAddressDto[] = [];
  @Input() billings: GetBillingDto[] = [];
  @Input() notes: string | null = null;
  @Input() description: string | null = null;
  @Input() countries: {
    [key: number]: {
      countryName: string;
      phoneCode: string;
      countryCode: string;
    };
  } = {};
  @Input() phones: {
    [key: number]: {
      countryName: string;
      phoneCode: string;
      countryCode: string;
    };
  } = {};

  billingErr: string | null = null;
  err: string | null = null;
  constructor(private route: ActivatedRoute) {}

  ngOnInit(): void {}
  hasNotes(): boolean {
    return (this.customerStatus?.notes?.length ?? 0) > 0;
  }
}
