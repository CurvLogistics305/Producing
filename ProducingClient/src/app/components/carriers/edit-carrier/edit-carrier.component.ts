import { CommonModule } from '@angular/common';
import { Component, DoCheck, ElementRef, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { Subject, filter, firstValueFrom, takeUntil } from 'rxjs';
import { GetCarrierDto } from 'src/DTOs/carriers/getCarrierDto';
import { CreateOrSelectAuthorityDto } from 'src/DTOs/carriers/authority/createOrSelectAuthorityDto';
import { GetAuthorityDto } from 'src/DTOs/carriers/authority/getAuthorityDto';
import { GetCarrierStatusDto } from 'src/DTOs/carriers/carrierStatus/getCarrierStatusDto';
import { UpdateCarrierDto } from 'src/DTOs/carriers/updateCarrierDto';
import { CreateOrSelectAccountDto } from 'src/DTOs/accounts/createOrSelectAccountDto';
import { GetAccountDto } from 'src/DTOs/accounts/getAccountDto';
import { GetAddressDto } from 'src/DTOs/contacts/address/getAddressDto';
import { GetEmailDto } from 'src/DTOs/contacts/email/getEmailDto';
import { GetPhoneDto } from 'src/DTOs/contacts/phone/getPhoneDto';
import { CreateOrSelectBusinessClaimDto } from 'src/DTOs/insurances/businessClaim/createOrSelectBusinessClaimDto';
import { GetBusinessClaimDto } from 'src/DTOs/insurances/businessClaim/getBusinessClaimDto';
import { AddressService } from 'src/services/components/contactInfo/address.service';
import { ContactInfoService } from 'src/services/components/contactInfo/contact-info.service';
import { EmailService } from 'src/services/components/contactInfo/email.service';
import { PhoneService } from 'src/services/components/contactInfo/phone.service';
import { AccountService } from 'src/services/components/accounts/account.service';
import { AuthorityService } from 'src/services/components/carriers/authority.service';
import { CarrierStatusService } from 'src/services/components/carriers/carrier-status.service';
import { CarrierService } from 'src/services/components/carriers/carriers.service';
import { FileService } from 'src/services/shared/fileHandling/file.service';
import { UserService } from 'src/services/shared/user.service';
import { CreateContactAddressFormComponent } from '../../contacts/create-contact/create-contact-address-form/create-contact-address-form.component';
import { CreateContactEmailFormComponent } from '../../contacts/create-contact/create-contact-email-form/create-contact-email-form.component';
import { CreateContactPhoneFormComponent } from '../../contacts/create-contact/create-contact-phone-form/create-contact-phone-form.component';
import { ContactInfoDropdownComponent } from '../../shared/contact-info-dropdown/contact-info-dropdown.component';
import { ContactInfoInlineFormComponent } from '../../shared/contact-info-inline-form/contact-info-inline-form.component';
import { AccountSelectorComponent } from '../shared/account-selector/account-selector.component';
import { AuthoritySelectorComponent } from '../shared/authority-selector/authority-selector.component';
import { BusinessClaimSelectorComponent } from '../shared/business-claim-selector/business-claim-selector.component';

@Component({
  selector: 'app-edit-carrier',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    BusinessClaimSelectorComponent,
    AccountSelectorComponent,
    AuthoritySelectorComponent,
    CreateContactAddressFormComponent,
    CreateContactEmailFormComponent,
    CreateContactPhoneFormComponent,
    ContactInfoDropdownComponent,
    ContactInfoInlineFormComponent
  ],
  templateUrl: './edit-carrier.component.html',
  styleUrl: './edit-carrier.component.css'
})
export class EditCarrierComponent implements OnInit, DoCheck, OnDestroy {
  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;

  carrierId = 0;
  carrier!: GetCarrierDto;
  updateDto!: UpdateCarrierDto;

  carrierStatuses: GetCarrierStatusDto[] = [];

  defaultAvatar = 'assets/avatar/customer.png';
  imageFile: File | null = null;
  imagePreviewUrl: string | null = null;

  isLoading = true;
  isSaving = false;
  hasChanges = false;

  editedAddresses = new Map<number, GetAddressDto>();
  editedEmails = new Map<number, GetEmailDto>();
  editedPhones = new Map<number, GetPhoneDto>();

  newAddresses: GetAddressDto[] = [];
  newEmails: GetEmailDto[] = [];
  newPhones: GetPhoneDto[] = [];
  creatingInlineContact = false;
  showContactSelector = false;

  selectedBusinessClaim: CreateOrSelectBusinessClaimDto | null = null;
  selectedParentAccountInput: CreateOrSelectAccountDto | null = null;
  selectedParentAccountDisplay: GetAccountDto | null = null;
  selectedAuthorityInput: CreateOrSelectAuthorityDto | null = null;
  selectedAuthorityDisplay: GetAuthorityDto | null = null;

  deletedAddressIds = new Set<number>();
  deletedEmailIds = new Set<number>();
  deletedPhoneIds = new Set<number>();

  sections = {
    relationships: true,
    contacts: true,
    addresses: true,
    emails: true,
    phones: true
  };

  private originalCarrier!: GetCarrierDto;
  private originalUpdateDto!: UpdateCarrierDto;
  private readonly destroy$ = new Subject<void>();

  constructor(
    private readonly carrierService: CarrierService,
    private readonly carrierStatusService: CarrierStatusService,
    private readonly addressService: AddressService,
    private readonly contactInfoService: ContactInfoService,
    private readonly emailService: EmailService,
    private readonly phoneService: PhoneService,
    private readonly accountService: AccountService,
    private readonly authorityService: AuthorityService,
    private readonly userService: UserService,
    private readonly fileService: FileService,
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.carrierId = Number(this.route.snapshot.paramMap.get('carrierId'));

    if (!this.carrierId) {
      void this.router.navigate(['/carriers']);
      return;
    }

    this.loadCarrierStatuses();
    this.loadCarrier();
  }

  ngDoCheck(): void {
    this.newAddresses.forEach(address => address.isPrimary ??= false);
    this.newEmails.forEach(email => email.isPrimary ??= false);
    this.newPhones.forEach(phone => phone.isPrimary ??= false);
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  toggleSection(section: keyof typeof this.sections): void {
    this.sections[section] = !this.sections[section];
  }

  markDirty(): void {
    this.hasChanges = true;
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
        this.carrier.carrierContacts = [
          ...this.carrier.carrierContacts,
          {
            carrierContactId: 0,
            carrierId: this.carrierId,
            name: contactInfo.name || this.carrier.name,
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
    this.carrier.carrierContacts = this.carrier.carrierContacts.filter(contact => contact.contactInfoId !== contactInfoId);
    this.updateDto.contactInfoIds = this.updateDto.contactInfoIds.filter(id => id !== contactInfoId);
    this.showContactSelector = this.carrier.carrierContacts.length === 0;
    this.markDirty();
  }

  editContact(contactInfoId: number): void {
    void this.router.navigate(['/contacts/edit', contactInfoId]);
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
    return this.carrierStatuses.find(status => status.carrierStatusId === this.updateDto.carrierStatusId)?.statusName
      ?? this.carrier?.carrierStatus?.statusName
      ?? 'Unassigned';
  }

  getPrimaryEmail(): string {
    const email = this.carrier?.emails?.find(item => item.isPrimary) ?? this.carrier?.emails?.[0];
    return this.getDisplayValue(email?.emailAddress);
  }

  getPrimaryPhone(): string {
    const phone = this.carrier?.phones?.find(item => item.isPrimary) ?? this.carrier?.phones?.[0];
    return this.getDisplayValue(phone?.number);
  }

  onClaimSelected(claim: GetBusinessClaimDto | CreateOrSelectBusinessClaimDto): void {
    this.selectedBusinessClaim = {
      claimName: claim.claimName,
      description: claim.description,
      faxNumber: claim.faxNumber,
      contactInfoId: claim.contactInfoId,
      ...('claimId' in claim ? { claimId: claim.claimId } : {})
    };

    this.updateDto.claimId = this.selectedBusinessClaim.claimId ?? 0;
    this.updateDto.claim = this.selectedBusinessClaim;
    this.markDirty();
  }

  onParentAccountSelected(account: CreateOrSelectAccountDto): void {
    this.selectedParentAccountInput = account;
    this.updateDto.parentAccountId = account.accountId ?? null;
    this.updateDto.parentAccount = account;
    this.markDirty();

    if (account.accountId) {
      this.accountService.getAccountById(account.accountId).subscribe({
        next: data => this.selectedParentAccountDisplay = data,
        error: () => this.toastr.error('Failed to load account details')
      });
      return;
    }

    this.selectedParentAccountDisplay = {
      accountId: 0,
      name: account.name ?? '',
      type: account.type ?? '',
      accountDetailId: account.accountDetailId,
      accountDetail: account.accountDetail ? { accountDetailId: 0, ...account.accountDetail } : null
    };
  }

  onAuthoritySelected(authority: CreateOrSelectAuthorityDto): void {
    this.selectedAuthorityInput = authority;
    this.updateDto.authorityId = authority.authorityId ?? null;
    this.updateDto.authority = authority;
    this.markDirty();

    if (authority.authorityId) {
      this.authorityService.getAuthorityById(authority.authorityId).subscribe({
        next: data => this.selectedAuthorityDisplay = data,
        error: () => this.toastr.error('Failed to load authority details')
      });
      return;
    }

    this.selectedAuthorityDisplay = {
      authorityId: 0,
      commonAuthority: authority.commonAuthority ?? '',
      contractAuthority: authority.contractAuthority ?? ''
    };
  }

  goBack(): void {
    void this.router.navigate(['/carriers/view', this.carrierId]);
  }

  cancel(): void {
    this.carrier = structuredClone(this.originalCarrier);
    this.updateDto = structuredClone(this.originalUpdateDto);
    this.imageFile = null;
    this.imagePreviewUrl = this.carrier.imageUrl || null;
    this.resetRelationshipSelections();
    this.resetEditState();
    this.creatingInlineContact = false;
    this.showContactSelector = this.carrier.carrierContacts.length === 0;

    if (this.fileInput) {
      this.fileInput.nativeElement.value = '';
    }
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

  async save(): Promise<void> {
    if (!this.hasChanges || this.isSaving) {
      return;
    }

    if (!this.updateDto.name?.trim()) {
      this.toastr.error('Carrier name is required.');
      return;
    }

    this.isSaving = true;

    try {
      const userId = await this.requireCurrentUserId();
      let imageUrl = this.updateDto.imageUrl;

      if (this.imageFile) {
        const uploadedFile = await firstValueFrom(
          this.fileService.uploadFile(this.imageFile, 'CarrierImage', userId)
        );
        imageUrl = this.fileService.constructFileUrl(uploadedFile.filePath);
      }

      const payload: UpdateCarrierDto = {
        createdById: this.updateDto.createdById,
        updatedById: userId,
        createdDate: this.updateDto.createdDate ?? new Date(this.carrier.createdDate),
        name: this.updateDto.name.trim(),
        carrierStatusId: this.updateDto.carrierStatusId,
        federalEIN: this.updateDto.federalEIN?.trim() || '',
        arb: this.updateDto.arb?.trim() || '',
        type: this.updateDto.type?.trim() || '',
        mcNumber: this.updateDto.mcNumber?.trim() || '',
        dotNumber: this.updateDto.dotNumber?.trim() || '',
        vatNumber: this.updateDto.vatNumber?.trim() || '',
        claimId: this.selectedBusinessClaim?.claimId ?? this.carrier.claimId ?? 0,
        billingId: this.updateDto.billingId ?? this.carrier.billingId ?? 0,
        claim: this.selectedBusinessClaim && !this.selectedBusinessClaim.claimId ? this.selectedBusinessClaim : null,
        parentAccountId: this.selectedParentAccountInput?.accountId ?? this.carrier.parentAccountId ?? null,
        parentAccount: this.selectedParentAccountInput && !this.selectedParentAccountInput.accountId
          ? this.selectedParentAccountInput
          : null,
        authorityId: this.selectedAuthorityInput?.authorityId ?? this.carrier.authorityId ?? null,
        authority: this.selectedAuthorityInput && !this.selectedAuthorityInput.authorityId
          ? this.selectedAuthorityInput
          : null,
        imageUrl,
        contactInfoIds: this.updateDto.contactInfoIds,
        addressIds: this.carrier.addresses.map(address => address.addressId).filter(id => id > 0),
        emailIds: this.carrier.emails.map(email => email.emailId).filter(id => id > 0),
        phoneIds: this.carrier.phones.map(phone => phone.phoneId).filter(id => id > 0),
        scacIds: this.updateDto.scacIds ?? [],
        equipmentIds: this.updateDto.equipmentIds ?? [],
        insuranceIds: this.updateDto.insuranceIds ?? [],
        paymentMethodIds: this.updateDto.paymentMethodIds ?? [],
        paymentTermIds: this.updateDto.paymentTermIds ?? [],
        modeIds: this.updateDto.modeIds ?? [],
        carrierServiceIds: this.updateDto.carrierServiceIds ?? [],
        allowedCurrencyIds: this.updateDto.allowedCurrencyIds ?? [],
        offerContactIds: this.updateDto.offerContactIds ?? []
      };

      await firstValueFrom(this.carrierService.updateCarrier(this.carrierId, payload));

      for (const id of this.deletedAddressIds) {
        await firstValueFrom(this.addressService.deleteAddress(id));
      }
      for (const id of this.deletedEmailIds) {
        await firstValueFrom(this.emailService.deleteEmail(id));
      }
      for (const id of this.deletedPhoneIds) {
        await firstValueFrom(this.phoneService.deletePhone(id));
      }

      for (const address of this.editedAddresses.values()) {
        await firstValueFrom(this.addressService.updateAddress(address.addressId, this.updateAddressPayload(address)));
      }
      for (const email of this.editedEmails.values()) {
        await firstValueFrom(this.emailService.updateEmail(email.emailId, this.updateEmailPayload(email)));
      }
      for (const phone of this.editedPhones.values()) {
        await firstValueFrom(this.phoneService.updatePhone(phone.phoneId, this.updatePhonePayload(phone)));
      }

      for (const address of this.newAddresses) {
        await firstValueFrom(this.addressService.createAddress({
          ...address,
          carrierId: this.carrierId,
          customerId: null,
          contactInfoId: null
        }));
      }
      for (const email of this.newEmails) {
        await firstValueFrom(this.emailService.createEmail({
          ...email,
          carrierId: this.carrierId,
          customerId: null,
          contactInfoId: null
        }));
      }
      for (const phone of this.newPhones) {
        await firstValueFrom(this.phoneService.createPhone({
          ...phone,
          carrierId: this.carrierId,
          customerId: null,
          contactInfoId: null
        }));
      }

      this.toastr.success('Carrier updated');
      this.isSaving = false;
      this.goBack();
    } catch {
      this.isSaving = false;
      this.toastr.error('Failed to update carrier');
    }
  }

  triggerFileInput(event: Event): void {
    event.stopPropagation();
    this.fileInput.nativeElement.click();
  }

  async onAvatarSelected(event: Event): Promise<void> {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (!file) {
      return;
    }

    try {
      this.imagePreviewUrl = await this.fileService.generatePreview(file);
      this.imageFile = file;
      this.markDirty();
    } catch {
      this.toastr.error('Failed to load carrier image preview');
    }
  }

  onAvatarError(event: Event): void {
    const image = event.target as HTMLImageElement;

    if (image.src.includes(this.defaultAvatar)) {
      image.onerror = null;
      return;
    }

    image.onerror = null;
    image.src = this.defaultAvatar;
  }

  onAddressChanged(address: GetAddressDto): void {
    if (!address.addressId || this.deletedAddressIds.has(address.addressId)) {
      return;
    }

    this.editedAddresses.set(address.addressId, { ...address });
    this.markDirty();
  }

  onEmailChanged(email: GetEmailDto): void {
    if (!email.emailId || this.deletedEmailIds.has(email.emailId)) {
      return;
    }

    this.editedEmails.set(email.emailId, { ...email });
    this.markDirty();
  }

  onPhoneChanged(phone: GetPhoneDto): void {
    if (!phone.phoneId || this.deletedPhoneIds.has(phone.phoneId)) {
      return;
    }

    this.editedPhones.set(phone.phoneId, { ...phone });
    this.markDirty();
  }

  onNewAddressesChanged(): void {
    if (this.newAddresses.length > 0) {
      this.markDirty();
    }
  }

  onNewEmailsChanged(): void {
    if (this.newEmails.length > 0) {
      this.markDirty();
    }
  }

  onNewPhonesChanged(): void {
    if (this.newPhones.length > 0) {
      this.markDirty();
    }
  }

  removeAddress(address: GetAddressDto): void {
    if (!address.addressId) {
      this.newAddresses = this.newAddresses.filter(item => item !== address);
      this.markDirty();
      return;
    }

    this.deletedAddressIds.add(address.addressId);
    this.carrier.addresses = this.carrier.addresses.filter(item => item.addressId !== address.addressId);
    this.editedAddresses.delete(address.addressId);
    this.markDirty();
  }

  removeEmail(email: GetEmailDto): void {
    if (!email.emailId) {
      this.newEmails = this.newEmails.filter(item => item !== email);
      this.markDirty();
      return;
    }

    this.deletedEmailIds.add(email.emailId);
    this.carrier.emails = this.carrier.emails.filter(item => item.emailId !== email.emailId);
    this.editedEmails.delete(email.emailId);
    this.markDirty();
  }

  removePhone(phone: GetPhoneDto): void {
    if (!phone.phoneId) {
      this.newPhones = this.newPhones.filter(item => item !== phone);
      this.markDirty();
      return;
    }

    this.deletedPhoneIds.add(phone.phoneId);
    this.carrier.phones = this.carrier.phones.filter(item => item.phoneId !== phone.phoneId);
    this.editedPhones.delete(phone.phoneId);
    this.markDirty();
  }

  setPrimaryAddress(target: GetAddressDto): void {
    this.carrier.addresses.forEach(address => {
      address.isPrimary = address.addressId === target.addressId;
      this.onAddressChanged(address);
    });
  }

  setPrimaryEmail(target: GetEmailDto): void {
    this.carrier.emails.forEach(email => {
      email.isPrimary = email.emailId === target.emailId;
      this.onEmailChanged(email);
    });
  }

  setPrimaryPhone(target: GetPhoneDto): void {
    this.carrier.phones.forEach(phone => {
      phone.isPrimary = phone.phoneId === target.phoneId;
      this.onPhoneChanged(phone);
    });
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

  private loadCarrier(): void {
    this.carrierService.getCarrierById(this.carrierId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: carrier => {
          this.carrier = carrier;
          this.updateDto = this.mapToUpdateDto(carrier);
          this.imagePreviewUrl = carrier.imageUrl || null;
          this.originalCarrier = structuredClone(carrier);
          this.originalUpdateDto = structuredClone(this.updateDto);
          this.resetRelationshipSelections();
          this.showContactSelector = carrier.carrierContacts.length === 0;
          this.isLoading = false;
          this.resetEditState();
        },
        error: () => {
          this.toastr.error('Failed to load carrier.');
          void this.router.navigate(['/carriers']);
        }
      });
  }

  private loadCarrierStatuses(): void {
    this.carrierStatusService.getAllCarrierStatuses()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: statuses => this.carrierStatuses = statuses,
        error: () => this.toastr.error('Failed to load carrier statuses.')
      });
  }

  private mapToUpdateDto(carrier: GetCarrierDto): UpdateCarrierDto {
    return {
      createdById: carrier.createdById ?? '',
      updatedById: carrier.updatedById ?? '',
      createdDate: carrier.createdDate ? new Date(carrier.createdDate) : new Date(),
      lastUpdatedOn: carrier.lastUpdatedOn ? new Date(carrier.lastUpdatedOn) : undefined,
      name: carrier.name ?? '',
      carrierStatusId: carrier.carrierStatusId ?? undefined,
      federalEIN: carrier.federalEIN ?? '',
      arb: carrier.arb ?? '',
      type: carrier.type ?? '',
      mcNumber: carrier.mcNumber ?? '',
      dotNumber: carrier.dotNumber ?? '',
      vatNumber: carrier.vatNumber ?? '',
      claimId: carrier.claimId ?? 0,
      billingId: carrier.billingId ?? 0,
      claim: carrier.claim ? {
        claimId: carrier.claim.claimId,
        claimName: carrier.claim.claimName,
        description: carrier.claim.description,
        faxNumber: carrier.claim.faxNumber,
        contactInfoId: carrier.claim.contactInfoId
      } : null,
      parentAccountId: carrier.parentAccountId ?? null,
      parentAccount: carrier.parentAccount ? {
        accountId: carrier.parentAccount.accountId,
        name: carrier.parentAccount.name,
        type: carrier.parentAccount.type,
        accountDetailId: carrier.parentAccount.accountDetailId,
        accountDetail: carrier.parentAccount.accountDetail ?? undefined
      } : null,
      authorityId: carrier.authorityId ?? null,
      authority: carrier.authority ? {
        authorityId: carrier.authority.authorityId,
        commonAuthority: carrier.authority.commonAuthority,
        contractAuthority: carrier.authority.contractAuthority
      } : null,
      imageUrl: carrier.imageUrl ?? '',
      contactInfoIds: carrier.contactInfoIds ?? carrier.carrierContacts.map(contact => contact.contactInfoId),
      addressIds: carrier.addressIds ?? [],
      emailIds: carrier.emailIds ?? [],
      phoneIds: carrier.phoneIds ?? [],
      scacIds: carrier.scacIds ?? [],
      equipmentIds: carrier.equipmentIds ?? [],
      insuranceIds: carrier.insuranceIds ?? [],
      paymentMethodIds: [],
      paymentTermIds: [],
      modeIds: carrier.modeIds ?? [],
      carrierServiceIds: carrier.carrierServiceIds ?? [],
      allowedCurrencyIds: carrier.allowedCurrencyIds ?? [],
      offerContactIds: carrier.offerContactIds ?? []
    };
  }

  private resetEditState(): void {
    this.hasChanges = false;
    this.editedAddresses.clear();
    this.editedEmails.clear();
    this.editedPhones.clear();
    this.deletedAddressIds.clear();
    this.deletedEmailIds.clear();
    this.deletedPhoneIds.clear();
    this.newAddresses = [];
    this.newEmails = [];
    this.newPhones = [];
  }

  private resetRelationshipSelections(): void {
    this.selectedBusinessClaim = null;
    this.selectedParentAccountInput = null;
    this.selectedParentAccountDisplay = null;
    this.selectedAuthorityInput = null;
    this.selectedAuthorityDisplay = null;
  }

  private async requireCurrentUserId(): Promise<string> {
    const currentUser = await firstValueFrom(
      this.userService.currentUser$.pipe(filter(user => !!user?.userId))
    );

    return currentUser!.userId;
  }
}
