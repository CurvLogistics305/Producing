import { NgIf, NgFor, NgClass, DatePipe } from '@angular/common';
import { Component, ElementRef, EventEmitter, OnInit, Output, ViewChild } from '@angular/core';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { GetCarrierStatusDto } from 'src/DTOs/carriers/carrierStatus/getCarrierStatusDto';
import { CreateCarrierDto } from 'src/DTOs/carriers/createCarrierDto';
import { CreateCompleteCarrierDto } from 'src/DTOs/carriers/createCompleteCarrierDto';
import { CreateBusinessClaimDto } from 'src/DTOs/insurances/businessClaim/createBusinessClaimDto';
import { CarrierStatusService } from 'src/services/components/carriers/carrier-status.service';
import { CarrierService } from 'src/services/components/carriers/carriers.service';
import { FileService } from 'src/services/shared/fileHandling/file.service';
import { BusinessClaimSelectorComponent } from '../shared/business-claim-selector/business-claim-selector.component';
import { AccountSelectorComponent } from '../shared/account-selector/account-selector.component';
import { FormsModule } from '@angular/forms';
import { AuthoritySelectorComponent } from '../shared/authority-selector/authority-selector.component';
import { GetBusinessClaimDto } from 'src/DTOs/insurances/businessClaim/getBusinessClaimDto';
import { GetAuthorityDto } from 'src/DTOs/carriers/authority/getAuthorityDto';
import { CreateCarrierStatusDto } from 'src/DTOs/carriers/carrierStatus/createCarrierStatusDto';
import { ContactInfoDropdownComponent } from '../../shared/contact-info-dropdown/contact-info-dropdown.component';
import { CreateOrSelectAccountDto } from 'src/DTOs/accounts/createOrSelectAccountDto';
import { CreateOrSelectAuthorityDto } from 'src/DTOs/carriers/authority/createOrSelectAuthorityDto';
import { UserService } from 'src/services/shared/user.service';
import { GetContactInfoDto } from 'src/DTOs/contacts/contactInfo/getContactInfoDto';
import { ContactInfoService } from 'src/services/components/contactInfo/contact-info.service';
import { ContactInfoInlineFormComponent } from '../../shared/contact-info-inline-form/contact-info-inline-form.component';
import { AuthorityService } from 'src/services/components/carriers/authority.service';
import { AccountService } from 'src/services/components/accounts/account.service';
import { GetAccountDto } from 'src/DTOs/accounts/getAccountDto';
import { GetCarrierDto } from 'src/DTOs/carriers/getCarrierDto';
import { GetAddressDto } from 'src/DTOs/contacts/address/getAddressDto';
import { GetEmailDto } from 'src/DTOs/contacts/email/getEmailDto';
import { GetPhoneDto } from 'src/DTOs/contacts/phone/getPhoneDto';
import { CreateContactAddressFormComponent } from '../../contacts/create-contact/create-contact-address-form/create-contact-address-form.component';
import { CreateContactEmailFormComponent } from '../../contacts/create-contact/create-contact-email-form/create-contact-email-form.component';
import { CreateContactPhoneFormComponent } from '../../contacts/create-contact/create-contact-phone-form/create-contact-phone-form.component';
import { JwtService } from 'src/services/auth/jwt.service';
import { UpdateCarrierStatusDto } from 'src/DTOs/carriers/carrierStatus/updateCarrierStatusDto';
import { filter, firstValueFrom } from 'rxjs';

@Component({
  selector: 'app-create-carrier',
  standalone: true,
  imports: [
    FormsModule,
    NgIf,
    NgFor,
    NgClass,
    BusinessClaimSelectorComponent,
    AccountSelectorComponent,
    AuthoritySelectorComponent,
    ContactInfoDropdownComponent,
    ContactInfoInlineFormComponent,
    CreateContactAddressFormComponent,
    CreateContactPhoneFormComponent,
    CreateContactEmailFormComponent,
    DatePipe
  ],
  templateUrl: './create-carrier.component.html',
  styleUrl: './create-carrier.component.css'
})
export class CreateCarrierComponent implements OnInit {

  @Output() carrierCreated = new EventEmitter<GetCarrierDto>();
  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;

  returnToList = true;

  imageFile: File | null = null;
  imagePreviewUrl: string | null = null;

  currentStep = 1;
  isLoading = false;

  /** -------------------------
   *  MULTI CONTACT INFO SUPPORT
   *  ------------------------- */
  selectedContactInfos: GetContactInfoDto[] = [];
  contactInfoIds: number[] = [];
  creatingInlineContact = false;

  addresses: GetAddressDto[] = [];
  emails: GetEmailDto[] = [];
  phones: GetPhoneDto[] = [];

  /** -------------------------
   *  CLAIM, ACCOUNT, AUTHORITY
   *  ------------------------- */
  selectedBusinessClaim: CreateBusinessClaimDto | null = null;

  selectedParentAccountInput: CreateOrSelectAccountDto | null = null;
  selectedParentAccountDisplay: GetAccountDto | null = null;

  selectedAuthorityInput: CreateOrSelectAuthorityDto | null = null;
  selectedAuthorityDisplay: GetAuthorityDto | null = null;

  /** -------------------------
   *  CARRIER BASIC INFO (FORM)
   *  ------------------------- */
  carrierBasicInfo: CreateCarrierDto = {
    name: '',
    // carrierStatusId: 0,
    federalEIN: '',
    arb: '',
    type: '',
    mcNumber: '',
    dotNumber: '',
    vatNumber: '',
    imageUrl: '',

    claimId: 0,
    billingId: 0,
    parentAccountId: undefined,
    authorityId: undefined,

    contactInfoIds: [],

    scacIds: [],
    equipmentIds: [],
    insuranceIds: [],
    paymentMethodIds: [],
    paymentTermIds: [],
    modeIds: [],
    carrierServiceIds: [],
    allowedCurrencyIds: [],
    offerContactIds: []
  };

  /** -------------------------
   *  CARRIER STATUS CREATION
   *  ------------------------- */
  canManageStatuses = false;

  editingStatus = false;

  // renderCarrierStatusSelect = true;

  editStatus: UpdateCarrierStatusDto = {
    statusName: '',
    notes: ''
  };

  carrierStatuses: GetCarrierStatusDto[] = [];
  creatingNewStatus = false;

  newStatus: CreateCarrierStatusDto = {
    statusName: '',
    notes: ''
  };

  constructor(
    private carrierService: CarrierService,
    private carrierStatusService: CarrierStatusService,
    private contactInfoService: ContactInfoService,
    private accountService: AccountService,
    private authorityService: AuthorityService,
    private fileService: FileService,
    private toastr: ToastrService,
    private userService: UserService,
    private jwtService: JwtService,
    private router: Router
  ) { }

  ngOnInit() {
    this.loadCarrierStatuses();

    this.canManageStatuses =
      this.jwtService.hasRole('Admin') ||
      this.jwtService.hasRole('SuperAdmin');
  }

  /** -------------------------
   *  LOAD CARRIER STATUSES
   *  ------------------------- */
  loadCarrierStatuses() {
    this.carrierStatusService.getAllCarrierStatuses().subscribe({
      next: (statuses) => this.carrierStatuses = statuses,
      error: () => this.toastr.error('Failed to load carrier statuses')
    });
  }

  onCarrierStatusSelect(event: any) {
    this.carrierBasicInfo.carrierStatusId = +event.target.value;
  }

  /** -------------------------
   *  CONTACT INFO — MULTI SELECT
   *  ------------------------- */
  toggleInlineContact(event: Event) {
    event.preventDefault();
    this.creatingInlineContact = true;
  }

  cancelInlineContact() {
    this.creatingInlineContact = false;
  }

  onContactSelected(contactInfoId: number | null) {
    if (!contactInfoId) return;
    if (this.contactInfoIds.includes(contactInfoId)) return;

    this.contactInfoIds.push(contactInfoId);
    this.carrierBasicInfo.contactInfoIds = [...this.contactInfoIds];

    this.contactInfoService.getContactInfo(contactInfoId).subscribe({
      next: (info) => this.selectedContactInfos.push(info),
      error: () => this.toastr.error("Failed to load contact info")
    });
  }

  onContactCreated(contactInfoId: number) {
    this.creatingInlineContact = false;

    this.contactInfoIds.push(contactInfoId);
    this.carrierBasicInfo.contactInfoIds = [...this.contactInfoIds];

    this.contactInfoService.getContactInfo(contactInfoId).subscribe({
      next: (info) => this.selectedContactInfos.push(info),
      error: () => this.toastr.error("Failed to load created contact info")
    });
  }

  removeContact(contactInfoId: number) {
    this.contactInfoIds = this.contactInfoIds.filter(id => id !== contactInfoId);
    this.carrierBasicInfo.contactInfoIds = [...this.contactInfoIds];

    this.selectedContactInfos = this.selectedContactInfos.filter(c => c.contactInfoId !== contactInfoId);
  }

  /** -------------------------
   *  STATUS CREATION
   *  ------------------------- */
  toggleCreateStatus(event: Event) {
    event.preventDefault();
    this.creatingNewStatus = true;
  }

  cancelCreateStatus(event: Event) {
    event.preventDefault();
    this.creatingNewStatus = false;
    this.newStatus = { statusName: '', notes: '' };
  }

  startEditStatus() {
    const selected = this.carrierStatuses.find(
      s => s.carrierStatusId === this.carrierBasicInfo.carrierStatusId
    );

    if (!selected) return;

    this.editStatus = {
      statusName: selected.statusName,
      notes: selected.notes ?? ''
    };

    this.editingStatus = true;
  }

  cancelEditStatus() {
    this.editingStatus = false;
    this.editStatus = { statusName: '', notes: '' };
  }

  // updateCarrierStatus() {
  //   if (!this.canManageStatuses) return;

  //   const statusId = this.carrierBasicInfo.carrierStatusId;
  //   if (!statusId) return;

  //   this.carrierStatusService
  //     .updateCarrierStatus(statusId, this.editStatus)
  //     .subscribe({
  //       next: () => {
  //         this.toastr.success('Status updated');
  //         this.editingStatus = false;
  //         this.loadCarrierStatuses();
  //         this.carrierBasicInfo.carrierStatusId = statusId;
  //       },
  //       error: () => this.toastr.error('Failed to update status')
  //     });
  // }
  updateCarrierStatus() {
    if (!this.canManageStatuses) return;

    const statusId = this.carrierBasicInfo.carrierStatusId;
    if (!statusId) return;

    this.carrierStatusService.updateCarrierStatus(statusId, this.editStatus).subscribe({
      next: () => {
        this.toastr.success('Status updated');
        this.editingStatus = false;

        // ✅ update the local list so UI changes immediately
        const index = this.carrierStatuses.findIndex(s => s.carrierStatusId === statusId);
        if (index !== -1) {
          const updated: GetCarrierStatusDto = {
            ...this.carrierStatuses[index],
            statusName: this.editStatus.statusName,
            notes: this.editStatus.notes
          };

          // 🔑 new array reference
          this.carrierStatuses = [
            ...this.carrierStatuses.slice(0, index),
            updated,
            ...this.carrierStatuses.slice(index + 1)
          ];
        }
      },
      error: () => this.toastr.error('Failed to update status')
    });
  }

  createCarrierStatus() {
    if (!this.newStatus.notes?.trim()) {
      this.toastr.warning("Please provide status notes.");
      return;
    }

    this.carrierStatusService.createCarrierStatus(this.newStatus).subscribe({
      next: (createdStatus) => {
        this.toastr.success("Status created");

        // ✅ update local list immediately
        this.carrierStatuses = [...this.carrierStatuses, createdStatus];

        // ✅ select it immediately
        this.carrierBasicInfo.carrierStatusId = createdStatus.carrierStatusId;

        this.creatingNewStatus = false;
        this.newStatus = { statusName: '', notes: '' };
      },
      error: () => this.toastr.error("Failed to create status")
    });
  }
  // createCarrierStatus() {
  //   if (!this.newStatus.notes?.trim()) {
  //     this.toastr.warning("Please provide status notes.");
  //     return;
  //   }

  //   this.carrierStatusService.createCarrierStatus(this.newStatus).subscribe({
  //     next: (createdStatus) => {
  //       this.toastr.success("Status created");
  //       this.loadCarrierStatuses();
  //       this.carrierBasicInfo.carrierStatusId = createdStatus.carrierStatusId;
  //       this.creatingNewStatus = false;
  //       this.newStatus = { statusName: '', notes: '' };
  //     },
  //     error: () => this.toastr.error("Failed to create status")
  //   });
  // }

  get getSelectedStatusName() {
    return this.carrierStatuses.find(x => x.carrierStatusId == this.carrierBasicInfo.carrierStatusId)?.statusName;
  }

  get stepTitle(): string {
    switch (this.currentStep) {
      case 1:
        return 'Carrier Details';
      case 2:
        return 'Contact Information';
      case 3:
        return 'Business Claim';
      case 4:
        return 'Parent Account & Authority';
      case 5:
        return 'Review & Submit';
      default:
        return 'Carrier';
    }
  }

  get stepDescription(): string {
    switch (this.currentStep) {
      case 1:
        return 'Set the carrier profile, identifiers, avatar, and direct communication records.';
      case 2:
        return 'Link one or more contact records so the carrier has real people behind it.';
      case 3:
        return 'Attach a business claim when one applies.';
      case 4:
        return 'Review the account hierarchy and authority details.';
      case 5:
        return 'Check the full payload before you submit it.';
      default:
        return '';
    }
  }

  /** -------------------------
   *  IMAGE UPLOAD
   *  ------------------------- */
  triggerFileInput(): void {
    this.fileInput.nativeElement.click();
  }

  async onImageSelect(event: Event): Promise<void> {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;

    if (file.size > 5 * 1024 * 1024) {
      this.toastr.error('Image size must be less than 5MB');
      return;
    }

    try {
      this.imagePreviewUrl = await this.fileService.generatePreview(file);
      this.imageFile = file;
    } catch {
      this.toastr.error('Failed to load image preview.');
    }
  }

  /** -------------------------
   *  CLAIM / ACCOUNT / AUTHORITY
   *  ------------------------- */
  onClaimSelected(claim: GetBusinessClaimDto | CreateBusinessClaimDto) {
    const mappedClaim: CreateBusinessClaimDto = {
      claimName: claim.claimName,
      description: claim.description,
      faxNumber: claim.faxNumber,
      contactInfoId: claim.contactInfoId,
      ...(('claimId' in claim) ? { claimId: claim.claimId } : {})
    };

    this.selectedBusinessClaim = mappedClaim;
  }

  onParentAccountSelected(account: CreateOrSelectAccountDto) {
    this.selectedParentAccountInput = account;

    if (account.accountId) {
      this.accountService.getAccountById(account.accountId).subscribe({
        next: (data) => this.selectedParentAccountDisplay = data,
        error: () => this.toastr.error("Failed to load account details")
      });
    } else {
      this.selectedParentAccountDisplay = {
        accountId: 0,
        name: account.name ?? '',
        type: account.type ?? '',
        accountDetailId: account.accountDetailId,
        accountDetail: account.accountDetail
          ? { accountDetailId: 0, ...account.accountDetail }
          : null
      };
    }
  }

  onAuthoritySelected(authority: CreateOrSelectAuthorityDto) {
    this.selectedAuthorityInput = authority;

    if (authority.authorityId) {
      this.authorityService.getAuthorityById(authority.authorityId).subscribe({
        next: (data) => this.selectedAuthorityDisplay = data,
        error: () => this.toastr.error("Failed to load authority details")
      });
    } else {
      this.selectedAuthorityDisplay = {
        authorityId: 0,
        commonAuthority: authority.commonAuthority ?? '',
        contractAuthority: authority.contractAuthority ?? ''
      };
    }
  }

  /** -------------------------
   *  FORM NAVIGATION
   *  ------------------------- */
  nextStep() {
    if (this.currentStep < 5) this.currentStep++;
  }

  previousStep() {
    if (this.currentStep > 1) this.currentStep--;
  }

  /** -------------------------
   *  SUBMIT CARRIER
   *  ------------------------- */
  async submitCarrier() {
    if (!this.carrierBasicInfo.name?.trim()) {
      this.toastr.error("Carrier Name is required.");
      return;
    }

    // if (!this.carrierBasicInfo.name || !this.carrierBasicInfo.carrierStatusId) {
    //   this.toastr.error("Carrier Name and Status are required.");
    //   return;
    // }

    // if (!this.selectedBusinessClaim) {
    //   this.toastr.error("Business Claim is required.");
    //   return;
    // }

    if (this.contactInfoIds.length === 0) {
      this.toastr.error("At least one Contact Info is required.");
      return;
    }

    try {
      this.isLoading = true;

      const userId = await this.requireCurrentUserId();
      /** Upload image if present */
      if (this.imageFile) {
        const uploadedFile = await firstValueFrom(
          this.fileService.uploadFile(this.imageFile, 'CarrierImage', userId)
        );

        this.carrierBasicInfo.imageUrl =
          this.fileService.constructFileUrl(uploadedFile.filePath);
      }

      /** Build final DTO */
      const completeCarrierDto: CreateCompleteCarrierDto = {
        name: this.carrierBasicInfo.name,
        carrierStatusId: this.carrierBasicInfo.carrierStatusId,
        federalEIN: this.carrierBasicInfo.federalEIN,
        arb: this.carrierBasicInfo.arb,
        type: this.carrierBasicInfo.type,
        mcNumber: this.carrierBasicInfo.mcNumber,
        dotNumber: this.carrierBasicInfo.dotNumber,
        vatNumber: this.carrierBasicInfo.vatNumber,
        imageUrl: this.carrierBasicInfo.imageUrl,

        createdById: userId,// this.userService.currentUserValue?.userId!,

        claim: this.selectedBusinessClaim,
        parentAccount: this.selectedParentAccountInput ?? null,
        authority: this.selectedAuthorityInput ?? null,

        contactInfoIds: [...this.contactInfoIds],

        addressIds: this.addresses.filter(a => a.addressId > 0).map(a => a.addressId),
        addresses: this.addresses.filter(a => a.addressId === 0),

        emailIds: this.emails.filter(e => e.emailId > 0).map(e => e.emailId),
        emails: this.emails.filter(e => e.emailId === 0),

        phoneIds: this.phones.filter(p => p.phoneId > 0).map(p => p.phoneId),
        phones: this.phones.filter(p => p.phoneId === 0),
      };

      const createdCarrier = await firstValueFrom(
        this.carrierService.createCompleteCarrier(completeCarrierDto)
      );

      this.toastr.success(`Carrier "${createdCarrier?.name}" created successfully!`);
      this.carrierService.addCarrierToList(createdCarrier);

      if (this.returnToList) {
        await this.router.navigate(['/carriers']);
      } else {
        this.carrierCreated.emit(createdCarrier);
      }

    } catch (err) {
      console.error(err);
      this.toastr.error("Carrier creation failed.");
    } finally {
      this.isLoading = false;
    }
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

  getAddressSummary(address: GetAddressDto): string {
    const parts = [address.line1, address.line2, address.city, address.state, address.zip]
      .filter(part => !!part?.trim());

    return parts.length > 0 ? parts.join(', ') : 'N/A';
  }

  getContactEmails(contact: GetContactInfoDto): string {
    const emails = contact.emails?.map(item => item.emailAddress).filter(Boolean) ?? [];
    return emails.length > 0 ? emails.join(', ') : 'N/A';
  }

  getContactPhones(contact: GetContactInfoDto): string {
    const phones = contact.phones?.map(item => item.number).filter(Boolean) ?? [];
    return phones.length > 0 ? phones.join(', ') : 'N/A';
  }

  private async requireCurrentUserId(): Promise<string> {
    const currentUser = await firstValueFrom(
      this.userService.currentUser$.pipe(filter(user => !!user?.userId))
    );

    return currentUser!.userId;
  }
}
