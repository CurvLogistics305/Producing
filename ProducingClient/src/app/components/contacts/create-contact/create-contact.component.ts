import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { CreateContactAddressFormComponent } from './create-contact-address-form/create-contact-address-form.component';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { CreateAddressDto } from 'src/DTOs/contacts/address/createAddressDto';
import { CreateContactInfoDto } from 'src/DTOs/contacts/contactInfo/createContactInfoDto';
import { CreateEmailDto } from 'src/DTOs/contacts/email/createEmailDto';
import { CreatePhoneDto } from 'src/DTOs/contacts/phone/createPhoneDto';
import { AddressService } from 'src/services/components/contactInfo/address.service';
import { ContactInfoService } from 'src/services/components/contactInfo/contact-info.service';
import { EmailService } from 'src/services/components/contactInfo/email.service';
import { PhoneService } from 'src/services/components/contactInfo/phone.service';
import { CreateContactEmailFormComponent } from './create-contact-email-form/create-contact-email-form.component';
import { CreateContactPhoneFormComponent } from './create-contact-phone-form/create-contact-phone-form.component';
import { UserService } from 'src/services/shared/user.service';
import { Subject, filter, firstValueFrom, takeUntil } from 'rxjs';

@Component({
  selector: 'app-create-contact',
  standalone: true,
  imports: [
    FormsModule,
    CommonModule,
    CreateContactAddressFormComponent,
    CreateContactEmailFormComponent,
    CreateContactPhoneFormComponent
  ],
  templateUrl: './create-contact.component.html',
  styleUrl: './create-contact.component.css'
})
export class CreateContactComponent implements OnInit, OnDestroy {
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

  @ViewChild('addressForm') addressFormComponent!: CreateContactAddressFormComponent;

  isSubmitting = false;
  currentUserId: string | null = null;

  private readonly destroy$ = new Subject<void>();

  constructor(
    private contactInfoService: ContactInfoService,
    private addressService: AddressService,
    private phoneService: PhoneService,
    private emailService: EmailService,
    private userService: UserService,
    private router: Router,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.userService.currentUser$
      .pipe(takeUntil(this.destroy$))
      .subscribe(user => {
        this.currentUserId = user?.userId ?? null;
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  isFormValid(): boolean {
    if (!this.contact.name || !this.contact.title || !this.currentUserId) return false;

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
    if (this.isSubmitting) {
      return;
    }

    if (!this.addressFormComponent.validateBeforeSubmit()) {
      this.toastr.warning('Please complete all required address fields.');
      return;
    }

    if (!this.isFormValid()) {
      this.toastr.warning('Please complete all required fields before saving.');
      return;
    }

    try {
      this.isSubmitting = true;

      const currentUserId = await this.requireCurrentUserId();
      this.contact.createdById = currentUserId;

      const contactInfoId = await firstValueFrom(
        this.contactInfoService.createContactInfo(this.contact)
      );

      if (contactInfoId === undefined || contactInfoId === null) {
        throw new Error('ContactInfo ID creation failed');
      }

      const enrichedAddresses: CreateAddressDto[] = this.addresses.map((a) => ({
        ...a,
        contactInfoId: contactInfoId as number
      }));

      const enrichedPhones: CreatePhoneDto[] = this.phones.map((p) => ({
        ...p,
        contactInfoId: contactInfoId as number
      }));

      const enrichedEmails: CreateEmailDto[] = this.emails.map((e) => ({
        ...e,
        contactInfoId: contactInfoId as number
      }));

      await Promise.all([
        ...enrichedAddresses.map((a) => firstValueFrom(this.addressService.createAddress(a))),
        ...enrichedPhones.map((p) => firstValueFrom(this.phoneService.createPhone(p))),
        ...enrichedEmails.map((e) => firstValueFrom(this.emailService.createEmail(e))),
      ]);

      this.toastr.success('Contact created successfully');
      this.router.navigate(['/contacts']);
    } catch (error) {
      console.error('Create contact failed', error);
      this.toastr.error('Failed to create contact');
    } finally {
      this.isSubmitting = false;
    }
  }

  private async requireCurrentUserId(): Promise<string> {
    if (this.currentUserId) {
      return this.currentUserId;
    }

    const user = await firstValueFrom(
      this.userService.currentUser$.pipe(
        filter((currentUser): currentUser is NonNullable<typeof currentUser> => !!currentUser?.userId)
      )
    );

    this.currentUserId = user.userId;
    return user.userId;
  }
}
