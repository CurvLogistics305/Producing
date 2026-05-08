import { CommonModule } from '@angular/common';
import { Component, DoCheck, ElementRef, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { GetAddressDto } from 'src/DTOs/contacts/address/getAddressDto';
import { GetEmailDto } from 'src/DTOs/contacts/email/getEmailDto';
import { GetPhoneDto } from 'src/DTOs/contacts/phone/getPhoneDto';
import { GetCustomerRoleDto } from 'src/DTOs/customers/customerRoles/getCustomerRoleDto';
import { GetCustomerStatusDto } from 'src/DTOs/customers/customerStatus/getCustomerStatusDto';
import { GetCustomerDto } from 'src/DTOs/customers/getCustomerDto';
import { UpdateCustomerDto } from 'src/DTOs/customers/updateCustomerDto';
import { AddressService } from 'src/services/components/contactInfo/address.service';
import { ContactInfoService } from 'src/services/components/contactInfo/contact-info.service';
import { EmailService } from 'src/services/components/contactInfo/email.service';
import { PhoneService } from 'src/services/components/contactInfo/phone.service';
import { CustomerRolesService } from 'src/services/components/customers/customer-roles.service';
import { CustomerStatusesService } from 'src/services/components/customers/customer-status.service';
import { CustomerService } from 'src/services/components/customers/customer.service';
import { FileService } from 'src/services/shared/fileHandling/file.service';
import { UserService } from 'src/services/shared/user.service';
import { CreateContactAddressFormComponent } from '../../contacts/create-contact/create-contact-address-form/create-contact-address-form.component';
import { CreateContactEmailFormComponent } from '../../contacts/create-contact/create-contact-email-form/create-contact-email-form.component';
import { CreateContactPhoneFormComponent } from '../../contacts/create-contact/create-contact-phone-form/create-contact-phone-form.component';
import { ContactInfoDropdownComponent } from '../../shared/contact-info-dropdown/contact-info-dropdown.component';
import { ContactInfoInlineFormComponent } from '../../shared/contact-info-inline-form/contact-info-inline-form.component';
import { Subject, filter, firstValueFrom, takeUntil } from 'rxjs';

@Component({
  selector: 'app-edit-customer',
  imports: [
    CommonModule,
    FormsModule,
    CreateContactAddressFormComponent,
    CreateContactEmailFormComponent,
    CreateContactPhoneFormComponent,
    ContactInfoDropdownComponent,
    ContactInfoInlineFormComponent
  ],
  templateUrl: './edit-customer.component.html',
  styleUrl: './edit-customer.component.css',
  standalone: true
})
export class EditCustomerComponent implements OnInit, DoCheck, OnDestroy {
  customerId!: number;

  /** Source data (read-only snapshot) */
  customer!: GetCustomerDto;

  /** Draft model for editing */
  updateDto!: UpdateCustomerDto;

  /** UI state */
  isLoading = true;
  isSaving = false;
  hasChanges = false;

  /** Lookups */
  customerStatuses: GetCustomerStatusDto[] = [];

  customerRoles: GetCustomerRoleDto[] = [];

  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;

  defaultAvatar = 'assets/avatar/customer.png';

  editedAddresses = new Map<number, GetAddressDto>();
  editedEmails = new Map<number, GetEmailDto>();
  editedPhones = new Map<number, GetPhoneDto>();

  newAddresses: GetAddressDto[] = [];
  newEmails: GetEmailDto[] = [];
  newPhones: GetPhoneDto[] = [];
  creatingInlineContact = false;
  showContactSelector = false;
  currentUserId: string | null = null;
  sections = {
    contacts: true,
    addresses: true,
    emails: true,
    phones: true
  };

  private originalCustomer!: GetCustomerDto;
  private originalUpdateDto!: UpdateCustomerDto;
  private readonly destroy$ = new Subject<void>();

  /** staged deletes (transactional) */
  deletedAddressIds = new Set<number>();
  deletedEmailIds = new Set<number>();
  deletedPhoneIds = new Set<number>();

  constructor(
    private customerService: CustomerService,
    private customerRolesService: CustomerRolesService,
    private customerStatusesService: CustomerStatusesService,
    private addressService: AddressService,
    private contactInfoService: ContactInfoService,
    private emailService: EmailService,
    private phoneService: PhoneService,
    private userService: UserService,
    private fileService: FileService,
    private route: ActivatedRoute,
    private toastr: ToastrService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.userService.currentUser$
      .pipe(takeUntil(this.destroy$))
      .subscribe(user => {
        this.currentUserId = user?.userId ?? null;
      });

    this.customerId = Number(this.route.snapshot.paramMap.get('customerId'));

    if (!this.customerId) {
      this.router.navigate(['/customers']);
      return;
    }

    this.loadCustomerRoles();
    this.loadCustomer();
    this.loadCustomerStatuses();
  }

  ngDoCheck() {
    this.newAddresses.forEach(a => a.isPrimary ??= false);
    this.newEmails.forEach(e => e.isPrimary ??= false);
    this.newPhones.forEach(p => p.isPrimary ??= false);
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadCustomerRoles() {
    this.customerRolesService.getAllCustomerRoles().pipe(takeUntil(this.destroy$)).subscribe({
      next: roles => this.customerRoles = roles,
      error: () => this.toastr.error('Failed to load roles')
    });
  }

  toggleRole(roleId: number) {
    const index = this.updateDto.roleIds.indexOf(roleId);

    if (index >= 0) {
      this.updateDto.roleIds.splice(index, 1);
    } else {
      this.updateDto.roleIds.push(roleId);
    }

    this.markDirty();
  }

  toggleSection(section: keyof typeof this.sections): void {
    this.sections[section] = !this.sections[section];
  }

  toggleInlineContact(event: Event): void {
    event.preventDefault();
    this.creatingInlineContact = true;
  }

  cancelInlineContact(): void {
    this.creatingInlineContact = false;
  }

  addAnotherContact(): void {
    this.creatingInlineContact = false;
    this.showContactSelector = true;
  }

  onContactSelected(contactInfoId: number | null): void {
    if (!contactInfoId || this.updateDto.contactInfoIds.includes(contactInfoId)) {
      return;
    }

    this.contactInfoService.getContactInfo(contactInfoId).pipe(takeUntil(this.destroy$)).subscribe({
      next: contactInfo => {
        this.customer.customerContacts = [
          ...this.customer.customerContacts,
          {
            customerContactId: 0,
            name: contactInfo.name || this.customer.name,
            contactInfoId,
            contactInfo
          }
        ];
        this.updateDto.contactInfoIds = [...this.updateDto.contactInfoIds, contactInfoId];
        this.showContactSelector = false;
        this.markDirty();
      },
      error: () => this.toastr.error('Failed to load contact info')
    });
  }

  onContactCreated(contactInfoId: number): void {
    this.creatingInlineContact = false;
    this.onContactSelected(contactInfoId);
  }

  removeContact(contactInfoId: number): void {
    this.customer.customerContacts = this.customer.customerContacts.filter(contact => contact.contactInfoId !== contactInfoId);
    this.updateDto.contactInfoIds = this.updateDto.contactInfoIds.filter(id => id !== contactInfoId);
    this.showContactSelector = this.customer.customerContacts.length === 0;
    this.markDirty();
  }

  editContact(contactInfoId: number): void {
    void this.router.navigate(['/contacts/edit', contactInfoId]);
  }
  /* -----------------------------
   * Data loading
   * ----------------------------- */

  private loadCustomer(): void {
    this.customerService.getCustomerById(this.customerId).pipe(takeUntil(this.destroy$)).subscribe({
      next: (customer) => {
        this.customer = customer;
        this.updateDto = this.mapToUpdateDto(customer);

        // snapshots for Cancel/dirty correctness
        this.originalCustomer = structuredClone(customer);
        this.originalUpdateDto = structuredClone(this.updateDto);
        this.showContactSelector = customer.customerContacts.length === 0;

        this.isLoading = false;
        this.resetEditState(); // clears maps + new arrays + deletes + hasChanges
      },
      error: () => this.router.navigate(['/customers'])
    });
  }

  private loadCustomerStatuses(): void {
    this.customerStatusesService.getAllCustomerStatuses().pipe(takeUntil(this.destroy$)).subscribe({
      next: statuses => this.customerStatuses = statuses,
      error: () => { }
    });
  }

  /* -----------------------------
   * UI actions
   * ----------------------------- */

  markDirty(): void {
    this.hasChanges = true;
  }

  getDisplayValue(value: unknown, fallback = 'N/A'): string {
    if (value === null || value === undefined) {
      return fallback;
    }

    if (typeof value === 'string') {
      const trimmed = value.trim();
      return trimmed.length > 0 ? trimmed : fallback;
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

    return new Intl.DateTimeFormat(undefined, {
      month: 'short',
      day: 'numeric',
      year: 'numeric',
      hour: 'numeric',
      minute: '2-digit'
    }).format(date);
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

  getSelectedStatusName(): string {
    return this.customerStatuses.find(status => status.customerStatusId === this.updateDto.customerStatusId)?.statusName
      ?? this.customer?.customerStatus?.statusName
      ?? 'N/A';
  }

  getPrimaryEmail(): string {
    const email = this.customer?.emails?.find(item => item.isPrimary) ?? this.customer?.emails?.[0];
    return this.getDisplayValue(email?.emailAddress, 'N/A');
  }

  getPrimaryPhone(): string {
    const phone = this.customer?.phones?.find(item => item.isPrimary) ?? this.customer?.phones?.[0];
    return this.getDisplayValue(phone?.number, 'N/A');
  }

  goBack(): void {
    void this.router.navigate([
      '/customers/view',
      this.customerId
    ]);
  }

  // cancel(): void {
  //   this.updateDto = this.mapToUpdateDto(this.customer);
  //   this.hasChanges = false;

  //   if (this.fileInput) {
  //     this.fileInput.nativeElement.value = '';
  //   }
  // }
  cancel(): void {
    // restore everything exactly as loaded
    this.customer = structuredClone(this.originalCustomer);
    this.updateDto = structuredClone(this.originalUpdateDto);

    this.resetEditState();
    this.creatingInlineContact = false;
    this.showContactSelector = this.customer.customerContacts.length === 0;

    if (this.fileInput) {
      this.fileInput.nativeElement.value = '';
    }
  }

  private resetEditState() {
    this.hasChanges = false;

    this.editedAddresses.clear();
    this.editedEmails.clear();
    this.editedPhones.clear();

    this.newAddresses = [];
    this.newEmails = [];
    this.newPhones = [];

    this.deletedAddressIds.clear();
    this.deletedEmailIds.clear();
    this.deletedPhoneIds.clear();
  }

  updateAddressPayload(address: GetAddressDto) {
    return {
      line1: address.line1,
      line2: address.line2,
      city: address.city,
      state: address.state,
      zip: address.zip,
      lat: address.lat,
      lon: address.lon,
      type: address.type,
      isPrimary: address.isPrimary,
      countryId: address.countryId
    };
  }

  updateEmailPayload(email: GetEmailDto) {
    return {
      emailAddress: email.emailAddress,
      type: email.type,
      isPrimary: email.isPrimary
    };
  }

  updatePhonePayload(phone: GetPhoneDto) {
    return {
      number: phone.number,
      extension: phone.extension,
      type: phone.type,
      isPrimary: phone.isPrimary,
      countryId: phone.countryId
    };
  }

  // save(): void {
  //   if (!this.hasChanges || this.isSaving) return;

  //   this.isSaving = true;

  //   this.customerService
  //     .updateCustomer(this.customerId, this.updateDto)
  //     .subscribe({
  //       error: err => {
  //         this.isSaving = false;
  //         this.toastr.error('Failed to update customer');
  //       },
  //       complete: async () => {
  //         try {
  //           // ADDRESSES
  //           // UPDATE EXISTING
  //           for (const address of this.editedAddresses.values()) {
  //             await this.addressService.updateAddress(
  //               address.addressId,
  //               this.updateAddressPayload(address)
  //             ).toPromise();
  //           }

  //           // CREATE new addresses
  //           for (const address of this.newAddresses) {
  //             await this.addressService.createAddress({
  //               ...address,
  //               // addressId: 0,
  //               customerId: this.customerId,
  //               contactInfoId: null,
  //               carrierId: null
  //             }).toPromise();
  //           }

  //           // EMAILS
  //           // UPDATE EXISTING
  //           for (const email of this.editedEmails.values()) {
  //             await this.emailService.updateEmail(
  //               email.emailId,
  //               this.updateEmailPayload(email)
  //             ).toPromise();
  //           }

  //           // CREATE new email
  //           for (const email of this.newEmails) {
  //             await this.emailService.createEmail({
  //               ...email,
  //               // emailId: 0,
  //               customerId: this.customerId,
  //               contactInfoId: null,
  //               carrierId: null
  //             }).toPromise();
  //           }

  //           // PHONES
  //           // UPDATE EXISTING
  //           for (const phone of this.editedPhones.values()) {
  //             await this.phoneService.updatePhone(
  //               phone.phoneId,
  //               this.updatePhonePayload(phone)
  //             ).toPromise();
  //           }

  //           // CREATE new phone
  //           for (const phone of this.newPhones) {
  //             await this.phoneService.createPhone({
  //               ...phone,
  //               // phoneId: 0,
  //               customerId: this.customerId,
  //               contactInfoId: null,
  //               carrierId: null
  //             }).toPromise();
  //           }

  //           this.hasChanges = false;
  //           this.isSaving = false;
  //           this.resetInlineCreates();
  //           this.goBack();

  //         } catch (e) {
  //           this.isSaving = false;
  //           this.toastr.error('Failed to update related records');
  //         }
  //       }
  //     });
  // }

  async save(): Promise<void> {
    if (!this.hasChanges || this.isSaving) return;

    this.isSaving = true;

    try {
      this.updateDto.updatedById = await this.requireCurrentUserId();

      // 1) Update customer core fields
      await firstValueFrom(this.customerService.updateCustomer(this.customerId, this.updateDto));

      // 2) Deletes first (transactional)
      for (const id of this.deletedAddressIds) await firstValueFrom(this.addressService.deleteAddress(id));
      for (const id of this.deletedEmailIds) await firstValueFrom(this.emailService.deleteEmail(id));
      for (const id of this.deletedPhoneIds) await firstValueFrom(this.phoneService.deletePhone(id));

      // 3) Update existing edited
      for (const address of this.editedAddresses.values()) {
        await firstValueFrom(this.addressService.updateAddress(address.addressId, this.updateAddressPayload(address)));
      }
      for (const email of this.editedEmails.values()) {
        await firstValueFrom(this.emailService.updateEmail(email.emailId, this.updateEmailPayload(email)));
      }
      for (const phone of this.editedPhones.values()) {
        await firstValueFrom(this.phoneService.updatePhone(phone.phoneId, this.updatePhonePayload(phone)));
      }

      // 4) Create new
      for (const address of this.newAddresses) {
        await firstValueFrom(this.addressService.createAddress({
          ...address,
          customerId: this.customerId,
          contactInfoId: null,
          carrierId: null
        }));
      }

      for (const email of this.newEmails) {
        await firstValueFrom(this.emailService.createEmail({
          ...email,
          customerId: this.customerId,
          contactInfoId: null,
          carrierId: null
        }));
      }

      for (const phone of this.newPhones) {
        await firstValueFrom(this.phoneService.createPhone({
          ...phone,
          customerId: this.customerId,
          contactInfoId: null,
          carrierId: null
        }));
      }

      // 5) success
      this.toastr.success('Customer updated');
      this.isSaving = false;

      // optional: refresh snapshot so cancel/dirty stays sane if you remain on page
      // (you currently navigate back, so not required)
      this.goBack();
    } catch (err) {
      this.isSaving = false;
      this.toastr.error('Failed to update customer');
    }
  }

  resetInlineCreates() {
    this.newAddresses = [];
    this.newEmails = [];
    this.newPhones = [];
  }

  triggerFileInput(event: Event) {
    event.stopPropagation();
    this.fileInput.nativeElement.click();
  }

  async onAvatarSelected(event: Event): Promise<void> {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (!file) return;

    try {
      const userId = await this.requireCurrentUserId();

      this.fileService
        .uploadFile(file, 'CustomerImage', userId)
        .pipe(takeUntil(this.destroy$))
        .subscribe({
        next: uploadedFile => {
          const url = this.fileService.constructFileUrl(uploadedFile.filePath);

          this.updateDto.imageUrl = url;
          this.customer.imageUrl = url; // immediate UI feedback

          this.markDirty();
        },
        error: () => {
          this.toastr.error('Failed to upload customer image');
        }
      });
    } catch {
      this.toastr.error('Current user is required to upload an image');
    }
  }

  onAvatarError(event: Event) {
    const image = event.target as HTMLImageElement;

    if (image.src.includes(this.defaultAvatar)) {
      image.onerror = null;
      return;
    }

    image.onerror = null;
    image.src = this.defaultAvatar;
  }

  onAddressChanged(address: GetAddressDto) {
    if (!address.addressId || this.deletedAddressIds.has(address.addressId)) return;
    this.editedAddresses.set(address.addressId, { ...address });
    this.markDirty();
  }

  onEmailChanged(email: GetEmailDto) {
    if (!email.emailId || this.deletedEmailIds.has(email.emailId)) return;
    this.editedEmails.set(email.emailId, { ...email });
    this.markDirty();
  }

  onPhoneChanged(phone: GetPhoneDto) {
    if (!phone.phoneId || this.deletedPhoneIds.has(phone.phoneId)) return;
    this.editedPhones.set(phone.phoneId, { ...phone });
    this.markDirty();
  }

  onNewAddressesChanged() {
    if (this.newAddresses.length > 0) {
      this.markDirty();
    }
  }

  onNewEmailsChanged() {
    if (this.newEmails.length > 0) {
      this.markDirty();
    }
  }

  onNewPhonesChanged() {
    if (this.newPhones.length > 0) {
      this.markDirty();
    }
  }

  removeAddress(address: GetAddressDto) {
    if (address.addressId === 0) {
      this.newAddresses = this.newAddresses.filter(a => a !== address);
      this.markDirty();
      return;
    }

    this.deletedAddressIds.add(address.addressId);
    this.editedAddresses.delete(address.addressId);

    this.customer.addresses = this.customer.addresses.filter(a => a.addressId !== address.addressId);
    this.updateDto.addressIds = (this.updateDto.addressIds ?? []).filter(id => id !== address.addressId);

    this.markDirty();
  }

  removeEmail(email: GetEmailDto) {
    if (email.emailId === 0) {
      this.newEmails = this.newEmails.filter(e => e !== email);
      this.markDirty();
      return;
    }

    this.deletedEmailIds.add(email.emailId);
    this.editedEmails.delete(email.emailId);

    this.customer.emails = this.customer.emails.filter(e => e.emailId !== email.emailId);
    this.updateDto.emailIds = (this.updateDto.emailIds ?? []).filter(id => id !== email.emailId);

    this.markDirty();
  }

  removePhone(phone: GetPhoneDto) {
    if (phone.phoneId === 0) {
      this.newPhones = this.newPhones.filter(p => p !== phone);
      this.markDirty();
      return;
    }

    this.deletedPhoneIds.add(phone.phoneId);
    this.editedPhones.delete(phone.phoneId);

    this.customer.phones = this.customer.phones.filter(p => p.phoneId !== phone.phoneId);
    this.updateDto.phoneIds = (this.updateDto.phoneIds ?? []).filter(id => id !== phone.phoneId);

    this.markDirty();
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

  private defaultPrimaryIfNone(kind: 'address' | 'email' | 'phone') {
    if (kind === 'address') {
      const anyPrimary = [...this.customer.addresses, ...this.newAddresses].some(a => a.isPrimary);
      if (!anyPrimary && this.newAddresses.length > 0) this.newAddresses[0].isPrimary = true;
    }

    if (kind === 'email') {
      const anyPrimary = [...this.customer.emails, ...this.newEmails].some(e => e.isPrimary);
      if (!anyPrimary && this.newEmails.length > 0) this.newEmails[0].isPrimary = true;
    }

    if (kind === 'phone') {
      const anyPrimary = [...this.customer.phones, ...this.newPhones].some(p => p.isPrimary);
      if (!anyPrimary && this.newPhones.length > 0) this.newPhones[0].isPrimary = true;
    }
  }

  setPrimaryAddress(target: GetAddressDto) {
    // clear all
    [...this.customer.addresses, ...this.newAddresses].forEach(a => a.isPrimary = false);
    target.isPrimary = true;

    // mark edited for all existing addresses (since you changed them)
    this.customer.addresses.forEach(a => this.editedAddresses.set(a.addressId, { ...a }));

    this.markDirty();
  }

  setPrimaryEmail(target: GetEmailDto) {
    [...this.customer.emails, ...this.newEmails].forEach(e => e.isPrimary = false);
    target.isPrimary = true;

    this.customer.emails.forEach(e => this.editedEmails.set(e.emailId, { ...e }));

    this.markDirty();
  }

  setPrimaryPhone(target: GetPhoneDto) {
    [...this.customer.phones, ...this.newPhones].forEach(p => p.isPrimary = false);
    target.isPrimary = true;

    this.customer.phones.forEach(p => this.editedPhones.set(p.phoneId, { ...p }));

    this.markDirty();
  }

  /* -----------------------------
   * Mapping
   * ----------------------------- */

  private mapToUpdateDto(customer: GetCustomerDto): UpdateCustomerDto {
    return {
      // === BaseEntityDto ===
      createdById: customer.createdById,
      createdDate: customer.createdDate,

      updatedById: this.currentUserId ?? '',

      // === Customer fields ===
      name: customer.name,
      roleIds: [...customer.roleIds],
      taxId: customer.taxId,
      customerStatusId: customer.customerStatusId,
      paysUnloading: customer.paysUnloading,
      autoInvoice: customer.autoInvoice,
      invoiceWithoutDocument: customer.invoiceWithoutDocument,
      extraInformation: customer.extraInformation,
      parentAccountId: customer.parentAccountId,
      imageUrl: customer.imageUrl,

      // === Relations ===
      contactInfoIds: customer.customerContacts
        ?.map(c => c.contactInfoId) ?? [],

      addressIds: customer.addressIds ?? [],
      emailIds: customer.emailIds ?? [],
      phoneIds: customer.phoneIds ?? [],
    };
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
