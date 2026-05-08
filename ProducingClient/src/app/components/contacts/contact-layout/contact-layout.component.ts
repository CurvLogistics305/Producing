import { CommonModule, DatePipe } from '@angular/common';
import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { Subject, filter, firstValueFrom, takeUntil } from 'rxjs';
import { GetAddressDto } from 'src/DTOs/contacts/address/getAddressDto';
import { UpdateAddressDto } from 'src/DTOs/contacts/address/updateAddressDto';
import { GetContactInfoDto } from 'src/DTOs/contacts/contactInfo/getContactInfoDto';
import { UpdateContactInfoDto } from 'src/DTOs/contacts/contactInfo/updateContactInfoDto';
import { GetCountryDto } from 'src/DTOs/contacts/country/getCountryDto';
import { GetEmailDto } from 'src/DTOs/contacts/email/getEmailDto';
import { UpdateEmailDto } from 'src/DTOs/contacts/email/updateEmailDto';
import { GetPhoneDto } from 'src/DTOs/contacts/phone/getPhoneDto';
import { UpdatePhoneDto } from 'src/DTOs/contacts/phone/updatePhoneDto';
import { AddressService } from 'src/services/components/contactInfo/address.service';
import { ContactInfoService } from 'src/services/components/contactInfo/contact-info.service';
import { CountryService } from 'src/services/components/contactInfo/country.service';
import { EmailService } from 'src/services/components/contactInfo/email.service';
import { PhoneService } from 'src/services/components/contactInfo/phone.service';
import { UserService } from 'src/services/shared/user.service';
import { CreateContactAddressFormComponent } from '../create-contact/create-contact-address-form/create-contact-address-form.component';
import { CreateContactEmailFormComponent } from '../create-contact/create-contact-email-form/create-contact-email-form.component';
import { CreateContactPhoneFormComponent } from '../create-contact/create-contact-phone-form/create-contact-phone-form.component';

@Component({
  selector: 'app-contact-layout',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    CreateContactAddressFormComponent,
    CreateContactEmailFormComponent,
    CreateContactPhoneFormComponent
  ],
  providers: [DatePipe],
  templateUrl: './contact-layout.component.html',
  styleUrl: './contact-layout.component.css'
})
export class ContactLayoutComponent implements OnInit, OnDestroy {
  @ViewChild('addressForm') addressFormComponent?: CreateContactAddressFormComponent;

  contactId = 0;
  mode: 'view' | 'edit' = 'view';

  loading = true;
  saving = false;
  currentUserId: string | null = null;
  sections = {
    addresses: true,
    emails: true,
    phones: true
  };

  contact?: GetContactInfoDto;
  editableContact?: GetContactInfoDto;

  addresses: GetAddressDto[] = [];
  emails: GetEmailDto[] = [];
  phones: GetPhoneDto[] = [];
  countriesById: Record<number, GetCountryDto> = {};

  private readonly destroy$ = new Subject<void>();

  constructor(
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly toastr: ToastrService,
    private readonly datePipe: DatePipe,
    private readonly contactInfoService: ContactInfoService,
    private readonly countryService: CountryService,
    private readonly addressService: AddressService,
    private readonly emailService: EmailService,
    private readonly phoneService: PhoneService,
    private readonly userService: UserService
  ) { }

  ngOnInit(): void {
    this.loadCountries();

    this.userService.currentUser$
      .pipe(takeUntil(this.destroy$))
      .subscribe(user => {
        this.currentUserId = user?.userId ?? null;
      });

    this.route.paramMap
      .pipe(takeUntil(this.destroy$))
      .subscribe(params => {
        this.mode = params.get('name') === 'edit' ? 'edit' : 'view';
        this.contactId = Number(params.get('contactId'));

        if (!this.contactId) {
          this.router.navigate(['/contacts']);
          return;
        }

        void this.loadContact();
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  async save(): Promise<void> {
    if (!this.editableContact || this.saving) {
      return;
    }

    if (!this.addressFormComponent?.validateBeforeSubmit()) {
      this.toastr.warning('Please complete all required address fields.');
      return;
    }

    if (!this.isEditFormValid()) {
      this.toastr.warning('Please complete all required fields before saving.');
      return;
    }

    this.saving = true;

    try {
      const userId = await this.requireCurrentUserId();
      const originalContact = this.contact;

      if (!originalContact) {
        throw new Error('Original contact snapshot missing.');
      }

      const updateDto: UpdateContactInfoDto = {
        name: this.normalizeText(this.editableContact.name),
        title: this.normalizeOptionalText(this.editableContact.title),
        nickName: this.normalizeOptionalText(this.editableContact.nickName),
        dateOfBirth: this.normalizeDate(this.editableContact.dateOfBirth),
        createdById: originalContact.createdById,
        createdDate: originalContact.createdDate,
        updatedById: userId,
        lastUpdatedOn: originalContact.lastUpdatedOn ?? originalContact.createdDate
      };

      await firstValueFrom(this.contactInfoService.updateContactInfo(this.contactId, updateDto));

      await this.syncAddresses(originalContact.addresses ?? []);
      await this.syncEmails(originalContact.emails ?? []);
      await this.syncPhones(originalContact.phones ?? []);

      this.toastr.success('Contact updated successfully');
      await this.loadContact();
      await this.router.navigate(['/contacts/view', this.contactId]);
    } catch (error) {
      console.error('Failed to update contact', error);
      this.toastr.error('Failed to update contact');
    } finally {
      this.saving = false;
    }
  }

  cancelEdit(): void {
    void this.router.navigate(['/contacts/view', this.contactId]);
  }

  goToEdit(): void {
    void this.router.navigate(['/contacts/edit', this.contactId]);
  }

  goBack(): void {
    void this.router.navigate(['/contacts']);
  }

  toggleSection(section: keyof typeof this.sections): void {
    this.sections[section] = !this.sections[section];
  }

  getDisplayValue(value: unknown, fallback = '-'): string {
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

  formatDateOnly(value?: string | Date | null, fallback = 'N/A'): string {
    if (!value) {
      return fallback;
    }

    const date = value instanceof Date ? value : new Date(value);

    if (Number.isNaN(date.getTime()) || date.getFullYear() <= 1) {
      return fallback;
    }

    return this.datePipe.transform(date, 'mediumDate') ?? fallback;
  }

  fullUserName(user?: { firstName?: string; lastName?: string; email?: string } | null): string {
    if (!user) {
      return 'N/A';
    }

    const name = [user.firstName, user.lastName].filter(Boolean).join(' ').trim();
    return name || user.email || 'N/A';
  }

  formatIdList(values?: readonly number[] | null, fallback = 'N/A'): string {
    return values && values.length > 0 ? values.join(', ') : fallback;
  }

  getPrimaryBadgeLabel(isPrimary?: boolean, defaultLabel = 'Item'): string {
    return isPrimary ? 'Primary' : defaultLabel;
  }

  getAddressBadgeLabel(address: GetAddressDto): string {
    return this.getPrimaryBadgeLabel(address.isPrimary, 'Address');
  }

  getEmailBadgeLabel(email: GetEmailDto): string {
    return this.getPrimaryBadgeLabel(email.isPrimary, 'Email');
  }

  getPhoneBadgeLabel(phone: GetPhoneDto): string {
    return this.getPrimaryBadgeLabel(phone.isPrimary, 'Phone');
  }

  getAddressSummary(address: GetAddressDto): string {
    const parts = [
      this.getDisplayValue(address.line1, ''),
      this.getDisplayValue(address.line2, ''),
      this.getDisplayValue(address.city, ''),
      this.getDisplayValue(address.state, ''),
      this.getDisplayValue(address.zip, '')
    ].filter(Boolean);

    return parts.length > 0 ? parts.join(', ') : 'N/A';
  }

  getCountryName(countryId?: number | null, fallback = 'N/A'): string {
    if (!countryId) {
      return fallback;
    }

    return this.countriesById[countryId]?.countryName ?? fallback;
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

  private async loadContact(): Promise<void> {
    this.loading = true;

    try {
      const contact = await firstValueFrom(this.contactInfoService.getContactInfo(this.contactId));
      this.contact = structuredClone(contact);
      this.resetEditableState(contact);
    } catch (error) {
      console.error('Failed to load contact', error);
      this.toastr.error('Failed to load contact');
      await this.router.navigate(['/contacts']);
    } finally {
      this.loading = false;
    }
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
        error: error => {
          console.error('Failed to load countries', error);
        }
      });
  }

  private resetEditableState(contact: GetContactInfoDto): void {
    this.editableContact = structuredClone(contact);
    this.addresses = structuredClone(contact.addresses ?? []);
    this.emails = structuredClone(contact.emails ?? []);
    this.phones = structuredClone(contact.phones ?? []);
  }

  private isEditFormValid(): boolean {
    if (!this.editableContact?.name?.trim() || !this.editableContact?.title?.trim() || !this.currentUserId) {
      return false;
    }

    const addressesValid = this.addresses.every(address =>
      !!address.line1?.trim() &&
      !!address.city?.trim() &&
      !!address.state?.trim() &&
      !!address.zip?.trim() &&
      !!address.countryId &&
      address.countryId > 0
    );

    const phonesValid = this.phones.every(phone =>
      !!phone.number?.trim() &&
      !!phone.countryId &&
      phone.countryId > 0
    );

    const emailsValid = this.emails.every(email => !!email.emailAddress?.trim());

    return addressesValid && phonesValid && emailsValid;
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

  private async syncAddresses(original: GetAddressDto[]): Promise<void> {
    const currentIds = new Set(this.addresses.filter(item => item.addressId > 0).map(item => item.addressId));

    await Promise.all(
      original
        .filter(item => item.addressId > 0 && !currentIds.has(item.addressId))
        .map(item => firstValueFrom(this.addressService.deleteAddress(item.addressId)))
    );

    await Promise.all(
      this.addresses
        .filter(item => item.addressId > 0)
        .map(item => firstValueFrom(this.addressService.updateAddress(item.addressId, this.toUpdateAddressDto(item))))
    );

    await Promise.all(
      this.addresses
        .filter(item => !item.addressId || item.addressId === 0)
        .map(item => firstValueFrom(this.addressService.createAddress({
          ...this.toCreateAddressDto(item),
          contactInfoId: this.contactId
        })))
    );
  }

  private async syncEmails(original: GetEmailDto[]): Promise<void> {
    const currentIds = new Set(this.emails.filter(item => item.emailId > 0).map(item => item.emailId));

    await Promise.all(
      original
        .filter(item => item.emailId > 0 && !currentIds.has(item.emailId))
        .map(item => firstValueFrom(this.emailService.deleteEmail(item.emailId)))
    );

    await Promise.all(
      this.emails
        .filter(item => item.emailId > 0)
        .map(item => firstValueFrom(this.emailService.updateEmail(item.emailId, this.toUpdateEmailDto(item))))
    );

    await Promise.all(
      this.emails
        .filter(item => !item.emailId || item.emailId === 0)
        .map(item => firstValueFrom(this.emailService.createEmail({
          ...this.toCreateEmailDto(item),
          contactInfoId: this.contactId
        })))
    );
  }

  private async syncPhones(original: GetPhoneDto[]): Promise<void> {
    const currentIds = new Set(this.phones.filter(item => item.phoneId > 0).map(item => item.phoneId));

    await Promise.all(
      original
        .filter(item => item.phoneId > 0 && !currentIds.has(item.phoneId))
        .map(item => firstValueFrom(this.phoneService.deletePhone(item.phoneId)))
    );

    await Promise.all(
      this.phones
        .filter(item => item.phoneId > 0)
        .map(item => firstValueFrom(this.phoneService.updatePhone(item.phoneId, this.toUpdatePhoneDto(item))))
    );

    await Promise.all(
      this.phones
        .filter(item => !item.phoneId || item.phoneId === 0)
        .map(item => firstValueFrom(this.phoneService.createPhone({
          ...this.toCreatePhoneDto(item),
          contactInfoId: this.contactId
        })))
    );
  }

  private toUpdateAddressDto(address: GetAddressDto): UpdateAddressDto {
    return {
      line1: this.normalizeOptionalText(address.line1),
      line2: this.normalizeOptionalText(address.line2),
      city: this.normalizeText(address.city),
      state: this.normalizeText(address.state),
      zip: this.normalizeText(address.zip),
      lon: address.lon ?? 0,
      lat: address.lat ?? 0,
      type: this.normalizeOptionalText(address.type) || 'Work',
      isPrimary: !!address.isPrimary,
      countryId: address.countryId ?? null
    };
  }

  private toCreateAddressDto(address: GetAddressDto) {
    return {
      ...this.toUpdateAddressDto(address),
      contactInfoId: this.contactId,
      customerId: null,
      carrierId: null
    };
  }

  private toUpdateEmailDto(email: GetEmailDto): UpdateEmailDto {
    return {
      emailAddress: this.normalizeText(email.emailAddress),
      type: this.normalizeOptionalText(email.type) || 'Work',
      isPrimary: !!email.isPrimary
    };
  }

  private toCreateEmailDto(email: GetEmailDto) {
    return {
      ...this.toUpdateEmailDto(email),
      contactInfoId: this.contactId,
      customerId: null,
      carrierId: null
    };
  }

  private toUpdatePhoneDto(phone: GetPhoneDto): UpdatePhoneDto {
    return {
      number: this.normalizeText(phone.number),
      extension: this.normalizeOptionalText(phone.extension),
      type: this.normalizeOptionalText(phone.type) || 'Work',
      isPrimary: !!phone.isPrimary,
      countryId: phone.countryId ?? null
    };
  }

  private toCreatePhoneDto(phone: GetPhoneDto) {
    return {
      ...this.toUpdatePhoneDto(phone),
      contactInfoId: this.contactId,
      customerId: null,
      carrierId: null
    };
  }

  private normalizeText(value?: string | null): string {
    return value?.trim() ?? '';
  }

  private normalizeOptionalText(value?: string | null): string {
    return value?.trim() ?? '';
  }

  private normalizeDate(value?: string | Date | null): Date | null {
    if (!value) {
      return null;
    }

    const date = value instanceof Date ? value : new Date(value);
    return Number.isNaN(date.getTime()) ? null : date;
  }
}
