import { CommonModule, DatePipe } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Subject, takeUntil } from 'rxjs';
import { GetAddressDto } from 'src/DTOs/contacts/address/getAddressDto';
import { GetCountryDto } from 'src/DTOs/contacts/country/getCountryDto';
import { GetEmailDto } from 'src/DTOs/contacts/email/getEmailDto';
import { GetPhoneDto } from 'src/DTOs/contacts/phone/getPhoneDto';
import { GetCustomerDto } from 'src/DTOs/customers/getCustomerDto';
import { GetCustomerContactDto } from 'src/DTOs/customers/customerContact/getCustomerContactDto';
import { CountryService } from 'src/services/components/contactInfo/country.service';
import { CustomerService } from 'src/services/components/customers/customer.service';

@Component({
  selector: 'app-customer-layout',
  standalone: true,
  imports: [CommonModule],
  providers: [DatePipe],
  templateUrl: './customer-layout.component.html',
  styleUrl: './customer-layout.component.css'
})
export class CustomerLayoutComponent implements OnInit, OnDestroy {
  customerId = 0;
  loading = true;
  errorMessage: string | null = null;

  customer: GetCustomerDto | null = null;
  countriesById: Record<number, GetCountryDto> = {};

  sections = {
    contacts: true,
    addresses: true,
    emails: true,
    phones: true
  };

  private readonly destroy$ = new Subject<void>();

  constructor(
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly datePipe: DatePipe,
    private readonly customerService: CustomerService,
    private readonly countryService: CountryService
  ) { }

  ngOnInit(): void {
    this.customerId = Number(this.route.snapshot.paramMap.get('customerId'));

    if (!this.customerId) {
      this.errorMessage = 'Invalid customer id.';
      this.loading = false;
      return;
    }

    this.loadCustomer();
    this.loadCountries();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  goBack(): void {
    void this.router.navigate(['/customers']);
  }

  goToEdit(): void {
    void this.router.navigate(['/customers/edit', this.customerId]);
  }

  openContact(contact: GetCustomerContactDto): void {
    void this.router.navigate(['/contacts/view', contact.contactInfoId]);
  }

  toggleSection(section: keyof typeof this.sections): void {
    this.sections[section] = !this.sections[section];
  }

  getDisplayValue(value: unknown, fallback = 'N/A'): string {
    if (value === null || value === undefined) {
      return fallback;
    }

    if (typeof value === 'string') {
      const trimmed = value.trim();
      return trimmed.length > 0 ? trimmed : fallback;
    }

    if (typeof value === 'number') {
      return Number.isFinite(value) ? `${value}` : fallback;
    }

    if (typeof value === 'boolean') {
      return value ? 'Yes' : 'No';
    }

    return `${value}`;
  }

  formatCurrency(value?: number | null, fallback = 'N/A'): string {
    if (value === null || value === undefined || !Number.isFinite(value)) {
      return fallback;
    }

    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: 'USD',
      minimumFractionDigits: 2,
      maximumFractionDigits: 2
    }).format(value);
  }

  formatDate(value?: string | Date | null, fallback = 'N/A'): string {
    if (!value) {
      return fallback;
    }

    const date = value instanceof Date ? value : new Date(value);
    if (Number.isNaN(date.getTime()) || date.getFullYear() <= 1) {
      return fallback;
    }

    return this.datePipe.transform(date, 'medium') ?? fallback;
  }

  fullUserName(user?: { firstName?: string; lastName?: string; email?: string } | null, fallback?: string | null): string {
    if (user) {
      const name = [user.firstName, user.lastName].filter(Boolean).join(' ').trim();
      if (name) {
        return name;
      }

      if (user.email) {
        return user.email;
      }
    }

    return fallback && fallback.trim().length > 0 ? fallback : 'N/A';
  }

  getCustomerStatusLabel(): string {
    return this.customer?.customerStatus?.statusName || 'N/A';
  }

  getStatusNotes(): string {
    return this.customer?.customerStatus?.notes || 'N/A';
  }

  getRoleNames(): string {
    const roles = this.customer?.roles?.map(role => role.name).filter(Boolean) ?? [];
    return roles.length > 0 ? roles.join(', ') : 'N/A';
  }

  getPrimaryEmail(customer: GetCustomerDto | null): string {
    if (!customer) {
      return 'N/A';
    }

    const email = customer.emails?.find(item => item.isPrimary) ?? customer.emails?.[0];
    return this.getDisplayValue(email?.emailAddress, 'N/A');
  }

  getPrimaryPhone(customer: GetCustomerDto | null): string {
    if (!customer) {
      return 'N/A';
    }

    const phone = customer.phones?.find(item => item.isPrimary) ?? customer.phones?.[0];
    return this.getDisplayValue(phone?.number, 'N/A');
  }

  getPrimaryCountry(customer: GetCustomerDto | null): string {
    if (!customer) {
      return 'N/A';
    }

    const address = customer.addresses?.find(item => item.isPrimary) ?? customer.addresses?.[0];
    return this.getCountryName(address?.countryId);
  }

  getAddressSummary(address: GetAddressDto): string {
    const parts = [
      address.line1,
      address.line2,
      address.city,
      address.state,
      address.zip
    ].filter(part => !!part?.trim());

    return parts.length > 0 ? parts.join(', ') : 'N/A';
  }

  getCountryName(countryId?: number | null): string {
    if (!countryId) {
      return 'N/A';
    }

    return this.countriesById[countryId]?.countryName ?? 'N/A';
  }

  getContactSubtitle(contact: GetCustomerContactDto): string {
    const info = contact.contactInfo;
    const parts = [info?.title, info?.nickName].filter(part => !!part?.trim());
    return parts.length > 0 ? parts.join(' | ') : 'N/A';
  }

  trackByAddress(index: number, item: GetAddressDto): number {
    return item.addressId || -index - 1;
  }

  trackByEmail(index: number, item: GetEmailDto): number {
    return item.emailId || -index - 1;
  }

  trackByPhone(index: number, item: GetPhoneDto): number {
    return item.phoneId || -index - 1;
  }

  trackByContact(index: number, item: GetCustomerContactDto): number {
    return item.customerContactId || item.contactInfoId || -index - 1;
  }

  private loadCustomer(): void {
    this.loading = true;

    this.customerService.getCustomerById(this.customerId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: customer => {
          this.customer = customer;
          this.loading = false;
        },
        error: () => {
          this.errorMessage = 'Failed to load customer details.';
          this.loading = false;
        }
      });
  }

  private loadCountries(): void {
    this.countryService.getAllCountries()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: countries => {
          this.countriesById = countries.reduce<Record<number, GetCountryDto>>((acc, country) => {
            acc[country.countryId] = country;
            return acc;
          }, {});
        },
        error: () => { }
      });
  }
}
