import { Component, Input, OnChanges, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { GetContactInfoDto } from 'src/DTOs/contacts/contactInfo/getContactInfoDto';
import { CommonModule, NgFor, NgIf } from '@angular/common';
import { ContactInfoService } from 'src/services/components/contactInfo/contact-info.service';
import { GetPhoneDto } from 'src/DTOs/contacts/phone/getPhoneDto';
import { GetAddressDto } from 'src/DTOs/contacts/address/getAddressDto';
import { GetEmailDto } from 'src/DTOs/contacts/email/getEmailDto';

@Component({
  standalone: true,
  imports: [NgIf, NgFor, CommonModule],
  selector: 'app-customer-contacts',
  templateUrl: './customer-contacts.component.html',
  styleUrls: ['./customer-contacts.component.css'],
})
export class CustomerContactsComponent implements OnChanges {
  @Input() contactInfoId: number | null = null;
  contactInfo: GetContactInfoDto | null = null;
  @Input() customerEmail: GetEmailDto | null = null;

  @Input() customerPhones: GetPhoneDto[] = [];
  @Input() addresses: GetAddressDto[] = [];
  @Input() countries: {
    [key: number]: {
      countryName: string;
      phoneCode: string;
      countryCode: string;
    };
  } = {};
  constructor(
    private contactInfoService: ContactInfoService,
    private route: ActivatedRoute
  ) {}

  ngOnChanges() {
    if (this.contactInfoId) {
      this.contactInfoService.getContactInfo(this.contactInfoId).subscribe({
        next: (data) => (this.contactInfo = data),
        error: (err) => console.error(err),
      });
    }
  }
}
