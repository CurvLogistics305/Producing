import { Injectable } from '@angular/core';
import { Observable, switchMap, forkJoin, map } from 'rxjs';
import { ContactInfoService } from '../components/contactInfo/contact-info.service';
import { AddressService } from '../components/contactInfo/address.service';
import { EmailService } from '../components/contactInfo/email.service';
import { PhoneService } from '../components/contactInfo/phone.service';
import { CreateAddressDto } from 'src/DTOs/contacts/address/createAddressDto';
import { CreateEmailDto } from 'src/DTOs/contacts/email/createEmailDto';
import { CreatePhoneDto } from 'src/DTOs/contacts/phone/createPhoneDto';
import { CreateContactInfoDto } from 'src/DTOs/contacts/contactInfo/createContactInfoDto';
import { GetContactInfoDto } from 'src/DTOs/contacts/contactInfo/getContactInfoDto';
import { GetAddressDto } from 'src/DTOs/contacts/address/getAddressDto';
import { GetEmailDto } from 'src/DTOs/contacts/email/getEmailDto';
import { GetPhoneDto } from 'src/DTOs/contacts/phone/getPhoneDto';

export interface ProfilePayload {
  contactInfo: GetContactInfoDto; // ✅ Keep GetDTO for contact info
  addresses: CreateAddressDto[];  // ✅ Convert to CreateAddressDto[]
  emails: CreateEmailDto[];       // ✅ Convert to CreateEmailDto[]
  phones: CreatePhoneDto[];       // ✅ Convert to CreatePhoneDto[]
}

@Injectable({ providedIn: 'root' })
export class ProfileApiService {
  constructor(
    private contactInfoService: ContactInfoService,
    private addressesService: AddressService,
    private emailsService: EmailService,
    private phonesService: PhoneService
  ) { }

  createContactInfo(contactInfo: CreateContactInfoDto): Observable<number> {
    return this.contactInfoService.createContactInfo(contactInfo);
  }

  submitProfile(profilePayload: ProfilePayload): Observable<void> {
    return forkJoin([
      // ✅ Create new addresses
      ...profilePayload.addresses.map((address: CreateAddressDto) =>
        this.addressesService.createAddress(address)
      ),

      // ✅ Create new emails
      ...profilePayload.emails.map((email: CreateEmailDto) =>
        this.emailsService.createEmail(email)
      ),

      // ✅ Create new phones
      ...profilePayload.phones.map((phone: CreatePhoneDto) =>
        this.phonesService.createPhone(phone)
      ),
    ]).pipe(map(() => { })); // ✅ Ensure response is transformed to void
  }
}

// submitProfile(profilePayload: ProfilePayload): Observable<void> {
//   return forkJoin([
//     ...profilePayload.addresses.map(address =>
//       this.addressesService.createAddress(address)
//     ),
//     ...profilePayload.emails.map(email =>
//       this.emailsService.createEmail(email)
//     ),
//     ...profilePayload.phones.map(phone =>
//       this.phonesService.createPhone(phone)
//     ),
//   ]).pipe(map(() => { })); // ✅ Ensure response is transformed to void
// }



// submitProfile(profilePayload: ProfilePayload): Observable<void> {
//   return this.contactInfoService.createContactInfo(profilePayload.contactInfo).pipe(
//     switchMap((contactInfoId: number) => {
//       // Update related entities with the ContactInfoId
//       profilePayload.addresses.forEach(address => (address.contactInfoId = contactInfoId));
//       profilePayload.emails.forEach(email => (email.contactInfoId = contactInfoId));
//       profilePayload.phones.forEach(phone => (phone.contactInfoId = contactInfoId));

//       // Execute all API calls for related entities in parallel
//       return forkJoin([
//         ...profilePayload.addresses.map(address =>
//           this.addressesService.createAddress(address)
//         ),
//         ...profilePayload.emails.map(email =>
//           this.emailsService.createEmail(email)
//         ),
//         ...profilePayload.phones.map(phone =>
//           this.phonesService.createPhone(phone)
//         ),
//       ]).pipe(map(() => { })); // Transform the response to void
//     })
//   );
// }