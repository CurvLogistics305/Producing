import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Output, ViewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { firstValueFrom } from 'rxjs';
import { CreateAddressDto } from 'src/DTOs/contacts/address/createAddressDto';
import { CreateContactInfoDto } from 'src/DTOs/contacts/contactInfo/createContactInfoDto';
import { CreateEmailDto } from 'src/DTOs/contacts/email/createEmailDto';
import { CreatePhoneDto } from 'src/DTOs/contacts/phone/createPhoneDto';
import { AddressService } from 'src/services/components/contactInfo/address.service';
import { ContactInfoService } from 'src/services/components/contactInfo/contact-info.service';
import { EmailService } from 'src/services/components/contactInfo/email.service';
import { PhoneService } from 'src/services/components/contactInfo/phone.service';
import { UserService } from 'src/services/shared/user.service';
import { CreateContactAddressFormComponent } from '../../contacts/create-contact/create-contact-address-form/create-contact-address-form.component';
import { CreateContactEmailFormComponent } from '../../contacts/create-contact/create-contact-email-form/create-contact-email-form.component';
import { CreateContactPhoneFormComponent } from '../../contacts/create-contact/create-contact-phone-form/create-contact-phone-form.component';

@Component({
  selector: 'app-contact-info-inline-form',
  standalone: true,
  imports: [
    FormsModule,
    CommonModule,
    CreateContactAddressFormComponent,
    CreateContactPhoneFormComponent,
    CreateContactEmailFormComponent
  ],
  templateUrl: './contact-info-inline-form.component.html',
  styleUrl: './contact-info-inline-form.component.css'
})
export class ContactInfoInlineFormComponent {
  @Output() contactCreated = new EventEmitter<number>();

  @ViewChild('addressForm') addressFormComponent!: CreateContactAddressFormComponent;

  contact: CreateContactInfoDto = {
    name: '',
    title: '',
    nickName: '',
    dateOfBirth: null,
    createdById: ''
  };

  addresses: CreateAddressDto[] = [];
  phones: CreatePhoneDto[] = [];
  emails: CreateEmailDto[] = [];

  constructor(
    private contactInfoService: ContactInfoService,
    private addressService: AddressService,
    private phoneService: PhoneService,
    private emailService: EmailService,
    private userService: UserService,
    private toastr: ToastrService
  ) { }

  isFormValid(): boolean {
    if (!this.contact.name) return false;//|| !this.contact.title

    const addressesValid = this.addresses.every(
      a => a.line1 && a.city && a.zip && a.countryId !== null && a.countryId > 0
    );

    const phonesValid = this.phones.every(
      p => p.number && p.countryId !== null && p.countryId > 0
    );

    const emailsValid = this.emails.every((e) => e.emailAddress);

    return addressesValid && phonesValid && emailsValid;
  }

  async onSubmit() {
    // if (!this.addressFormComponent.validateBeforeSubmit()) {
    //   this.toastr.error("Please complete all required address fields.");
    //   return;
    // }

    if (!this.isFormValid()) {
      this.toastr.warning('Please complete all required fields before saving.');
      return;
    }

    try {
      this.contact.createdById = this.userService.currentUserValue?.userId!;

      // Step 1: Create ContactInfo
      const contactInfoId = await firstValueFrom(
        this.contactInfoService.createContactInfo(this.contact)
      );

      if (!contactInfoId) throw new Error('ContactInfo ID creation failed');

      // Step 2: Enrich sub-entities
      const enrichedAddresses = this.addresses.map((a) => ({ ...a, contactInfoId }));
      const enrichedPhones = this.phones.map((p) => ({ ...p, contactInfoId }));
      const enrichedEmails = this.emails.map((e) => ({ ...e, contactInfoId }));

      // Step 3: Submit sub-entities in parallel
      await Promise.all([
        ...enrichedAddresses.map((a) => firstValueFrom(this.addressService.createAddress(a))),
        ...enrichedPhones.map((p) => firstValueFrom(this.phoneService.createPhone(p))),
        ...enrichedEmails.map((e) => firstValueFrom(this.emailService.createEmail(e)))
      ]);

      this.toastr.success('Contact created successfully');

      // ✅ Emit ID to parent (instead of navigation)
      this.contactCreated.emit(contactInfoId);

    } catch (error) {
      console.error('Create contact failed', error);
      this.toastr.error('Failed to create contact');
    }
  }
}