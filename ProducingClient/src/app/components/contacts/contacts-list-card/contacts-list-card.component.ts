import { NgFor } from '@angular/common';
import { Component, Input } from '@angular/core';
import { GetAddressDto } from 'src/DTOs/contacts/address/getAddressDto';
import { GetContactInfoDto } from 'src/DTOs/contacts/contactInfo/getContactInfoDto';
import { GetEmailDto } from 'src/DTOs/contacts/email/getEmailDto';
import { GetPhoneDto } from 'src/DTOs/contacts/phone/getPhoneDto';

@Component({
  selector: 'app-contacts-list-card',
  standalone: true,
  imports: [NgFor],
  templateUrl: './contacts-list-card.component.html',
  styleUrl: './contacts-list-card.component.css'
})
export class ContactsListCardComponent {
  @Input() contacts: Array<
    GetContactInfoDto & {
      addresses?: GetAddressDto[];
      emails?: GetEmailDto[];
      phones?: GetPhoneDto[];
    }
  > = [];

  getPrimaryEmail(emails?: GetEmailDto[]): string {
    return emails?.find(e => e.isPrimary)?.emailAddress || '';
  }

  getPrimaryPhone(phones?: GetPhoneDto[]): string {
    return phones?.find(p => p.isPrimary)?.number || '';
  }

  getPrimaryAddress(addresses?: GetAddressDto[]): string {
    const addr = addresses?.find(a => a.isPrimary);
    return addr ? `${addr.line1}, ${addr.city}, ${addr.state}` : '';
  }

  getInitials(name: string): string {
    const parts = name.split(' ');
    return (parts[0]?.[0] || '') + (parts[1]?.[0] || '');
  }
}
