import { CommonModule, DatePipe } from '@angular/common';
import { Component, Input } from '@angular/core';
import { GetCarrierDto } from 'src/DTOs/carriers/getCarrierDto';
import { GetCarrierContactDto } from 'src/DTOs/carriers/carrierContact/getCarrierContactDto';
import { GetAddressDto } from 'src/DTOs/contacts/address/getAddressDto';
import { GetCountryDto } from 'src/DTOs/contacts/country/getCountryDto';
import { GetEmailDto } from 'src/DTOs/contacts/email/getEmailDto';
import { GetPhoneDto } from 'src/DTOs/contacts/phone/getPhoneDto';

@Component({
  selector: 'app-carrier-details',
  standalone: true,
  imports: [CommonModule],
  providers: [DatePipe],
  templateUrl: './carrier-details.component.html',
  styleUrl: './carrier-details.component.css'
})
export class CarrierDetailsComponent {
  @Input({ required: true }) carrier!: GetCarrierDto;
  @Input() countriesById: Record<number, GetCountryDto> = {};

  sections = {
    overview: true,
    relationships: true,
    contacts: true,
    addresses: true,
    emails: true,
    phones: true,
    audit: true
  };

  constructor(private readonly datePipe: DatePipe) { }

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

    if (typeof value === 'boolean') {
      return value ? 'Yes' : 'No';
    }

    if (typeof value === 'number') {
      return Number.isFinite(value) ? `${value}` : fallback;
    }

    return `${value}`;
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

  getCountryName(countryId?: number | null): string {
    if (!countryId) {
      return 'N/A';
    }

    return this.countriesById[countryId]?.countryName ?? 'N/A';
  }

  getAddressSummary(address: GetAddressDto): string {
    const parts = [address.line1, address.line2, address.city, address.state, address.zip]
      .filter(part => !!part?.trim());

    return parts.length > 0 ? parts.join(', ') : 'N/A';
  }

  getContactSubtitle(contact: GetCarrierContactDto): string {
    const parts = [
      contact.contactInfo?.title,
      contact.contactInfo?.nickName
    ].filter(part => !!part?.trim());

    return parts.length > 0 ? parts.join(' | ') : 'N/A';
  }

  getContactEmails(contact: GetCarrierContactDto): string {
    const emails = contact.contactInfo?.emails?.map(item => item.emailAddress).filter(Boolean) ?? [];
    return emails.length > 0 ? emails.join(', ') : 'N/A';
  }

  getContactPhones(contact: GetCarrierContactDto): string {
    const phones = contact.contactInfo?.phones?.map(item => item.number).filter(Boolean) ?? [];
    return phones.length > 0 ? phones.join(', ') : 'N/A';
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

  trackByContact(index: number, item: GetCarrierContactDto): number {
    return item.carrierContactId || item.contactInfoId || -index - 1;
  }
}
