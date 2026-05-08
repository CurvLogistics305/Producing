import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { GetAddressDto } from 'src/DTOs/contacts/address/getAddressDto';
import { GetContactInfoDto } from 'src/DTOs/contacts/contactInfo/getContactInfoDto';
import { GetEmailDto } from 'src/DTOs/contacts/email/getEmailDto';
import { GetPhoneDto } from 'src/DTOs/contacts/phone/getPhoneDto';

@Component({
  selector: 'app-contacts-list-table',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './contacts-list-table.component.html',
  styleUrl: './contacts-list-table.component.css',
})
export class ContactsListTableComponent {
  @Input() contacts: Array<
    GetContactInfoDto & {
      addresses?: GetAddressDto[];
      emails?: GetEmailDto[];
      phones?: GetPhoneDto[];
    }
  > = [];
  @Output() deleteContact = new EventEmitter<number>();

  getPrimaryEmail(emails?: GetEmailDto[]): string {
    return emails?.find((e) => e.isPrimary)?.emailAddress || '';
  }

  getPrimaryPhone(phones?: GetPhoneDto[]): string {
    return phones?.find((p) => p.isPrimary)?.number || '';
  }

  getPrimaryAddress(addresses?: GetAddressDto[]): string {
    const addr = addresses?.find((a) => a.isPrimary);
    return addr ? `${addr.line1}, ${addr.city}, ${addr.state}` : '';
  }

  onDeleteClick(id: number): void {
    this.deleteContact.emit(id);
  }
}
