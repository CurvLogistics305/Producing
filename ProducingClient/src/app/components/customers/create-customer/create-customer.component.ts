import { DatePipe, NgFor, NgIf } from '@angular/common';
import { Component, ElementRef, EventEmitter, OnInit, Output, ViewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { CreateCustomerDto } from 'src/DTOs/customers/createCustomerDto';
import { CreateCustomerContactDto } from 'src/DTOs/customers/customerContact/createCustomerContactDto';
import { CreateCustomerGroupDto } from 'src/DTOs/customers/customerGroup/createCustomerGroupDto';
import { GetCustomerStatusDto } from 'src/DTOs/customers/customerStatus/getCustomerStatusDto';
import { CreateBillingDto } from 'src/DTOs/payments/billing/createBillingDto';
import { CustomerStatusesService } from 'src/services/components/customers/customer-status.service';
import { CustomerService } from 'src/services/components/customers/customer.service';
import { GetContactInfoDto } from 'src/DTOs/contacts/contactInfo/getContactInfoDto';
import { ContactInfoService } from 'src/services/components/contactInfo/contact-info.service';
import { ToastrService } from 'ngx-toastr';
import { CreateCompleteCustomerDto } from 'src/DTOs/customers/createCompleteCustomerDto';
import { FileService } from 'src/services/shared/fileHandling/file.service';
import { CreateCustomerStatusDto } from 'src/DTOs/customers/customerStatus/createCustomerStatusDto';
import { ContactInfoDropdownComponent } from '../../shared/contact-info-dropdown/contact-info-dropdown.component';
import { UserService } from 'src/services/shared/user.service';
import { ContactInfoInlineFormComponent } from '../../shared/contact-info-inline-form/contact-info-inline-form.component';
import { GetCustomerDto } from 'src/DTOs/customers/getCustomerDto';
import { CreateContactAddressFormComponent } from '../../contacts/create-contact/create-contact-address-form/create-contact-address-form.component';
import { CreateContactEmailFormComponent } from '../../contacts/create-contact/create-contact-email-form/create-contact-email-form.component';
import { CreateContactPhoneFormComponent } from '../../contacts/create-contact/create-contact-phone-form/create-contact-phone-form.component';
import { GetAddressDto } from 'src/DTOs/contacts/address/getAddressDto';
import { GetEmailDto } from 'src/DTOs/contacts/email/getEmailDto';
import { GetPhoneDto } from 'src/DTOs/contacts/phone/getPhoneDto';
import { CreateCustomerCreditApplicationDto } from 'src/DTOs/customers/customerCredit/createCustomerCreditApplicationDto';
import { CreditApplicationCreatorComponent } from './credit-application-creator/credit-application-creator.component';
import { CustomerCreditApplicationsService } from 'src/services/components/customers/customerCredit/customer-credit-applications.service';
import { CustomerRolesService } from 'src/services/components/customers/customer-roles.service';
import { GetCustomerRoleDto } from 'src/DTOs/customers/customerRoles/getCustomerRoleDto';
import { UpdateCustomerStatusDto } from 'src/DTOs/customers/customerStatus/updateCustomerStatusDto';
import { filter, firstValueFrom } from 'rxjs';

@Component({
  standalone: true,
  imports: [
    FormsModule,
    NgFor,
    NgIf,
    ContactInfoDropdownComponent,
    ContactInfoInlineFormComponent,
    CreateContactAddressFormComponent,
    CreateContactPhoneFormComponent,
    CreateContactEmailFormComponent,
    CreditApplicationCreatorComponent,
    DatePipe
  ],
  selector: 'app-create-customer',
  templateUrl: './create-customer.component.html',
  styleUrls: ['./create-customer.component.css'],
})
export class CreateCustomerComponent implements OnInit {
  @Output() customerCreated = new EventEmitter<GetCustomerDto>();
  returnToList = true;

  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;

  imageFile: File | null = null;
  imagePreviewUrl: string | null = null;

  customerDto: CreateCustomerDto = {
    name: '',
    roles: [],
    taxId: '',
    customerStatusId: 0,
    paysUnloading: false,
    autoInvoice: false,
    invoiceWithoutDocument: false,
    extraInformation: '',
    customerContactId: 0,
    // contactOwnerId: 0,
    parentAccountId: undefined,
    // customerPO: '',
    imageUrl: '',
    contactInfoIds: []
  };

  customerRoles: GetCustomerRoleDto[] = [];

  creatingInlineContact = false;

  selectedContactInfos: GetContactInfoDto[] = [];

  addresses: GetAddressDto[] = [];
  emails: GetEmailDto[] = [];
  phones: GetPhoneDto[] = [];

  currentStep: number = 1;

  contactInfoExists = false;

  isLoading = false;

  billings: CreateBillingDto[] = [];
  customerContacts: CreateCustomerContactDto[] = [];
  groups: CreateCustomerGroupDto[] = [];

  customerStatuses: GetCustomerStatusDto[] = [];
  creatingNewStatus = false;

  selectedStatusName: string = '';

  canManageStatuses = false;

  editingStatus = false;

  editStatus: UpdateCustomerStatusDto = {
    statusName: '',
    notes: ''
  };

  newStatus: CreateCustomerStatusDto = {
    statusName: '',
    notes: ''
  };

  //Customer Credit
  creditApplicationDto: CreateCustomerCreditApplicationDto | null = null;
  creditSetupMode: 'later' | 'now' = 'later';

  validationErrors: string[] = [];
  submitErrorSummary: string | null = null;

  constructor(
    private customerService: CustomerService,
    private customerRolesService: CustomerRolesService,
    private contactInfoService: ContactInfoService,
    private customerStatusesService: CustomerStatusesService,
    private customerCreditApplicationService: CustomerCreditApplicationsService,
    private fileService: FileService,
    private userService: UserService,
    private router: Router,
    private toastr: ToastrService
  ) { }

  ngOnInit() {
    this.loadCustomerStatuses();
    this.loadCustomerRoles();
    this.userService.currentUser$.subscribe(user => {
      this.canManageStatuses = !!(
        user?.roles?.includes('Admin') ||
        user?.roles?.includes('SuperAdmin')
      );
    });
  }

  // Step Navigation
  // nextStep(): void {
  //   if (this.currentStep < 5) {
  //     this.currentStep++;
  //   }
  // }

  nextStep(): void {

    const errors = this.validateStep(this.currentStep);

    if (errors.length) {
      this.validationErrors = errors;
      return;
    }

    this.validationErrors = [];

    if (this.currentStep < 4) {
      this.currentStep++;
    }
  }

  previousStep(): void {
    if (this.currentStep > 1) {
      this.currentStep--;
    }
  }

  loadCustomerRoles() {
    this.customerRolesService.getAllCustomerRoles().subscribe({
      next: roles => this.customerRoles = roles,
      error: err => this.toastr.error("Failed to load roles")
    });
  }

  getRoleLabel(roleValue: number): string {
    const match = this.customerRoles.find(r => r.customerRoleId === roleValue);
    return match ? match.name : "Unknown";
  }

  toggleRole(roleId: number) {
    const roles = this.customerDto.roles;

    if (roles.includes(roleId)) {
      this.customerDto.roles = roles.filter(r => r !== roleId);
    } else {
      this.customerDto.roles = [...roles, roleId];
    }
  }

  toggleInlineContact(event: Event) {
    event.preventDefault();
    this.creatingInlineContact = true;
  }

  cancelInlineContact() {
    this.creatingInlineContact = false;
  }

  onContactSelected(contactInfoId: number | null) {
    if (!contactInfoId) return;

    // Avoid duplicates
    if (!this.customerDto.contactInfoIds.includes(contactInfoId)) {
      this.customerDto.contactInfoIds.push(contactInfoId);

      this.contactInfoService.getContactInfo(contactInfoId).subscribe({
        next: info => this.selectedContactInfos.push(info),
        error: () => this.toastr.error("Failed to load contact info")
      });
    }

    this.showContactSelector = false;
  }

  showContactSelector = true;

  addAnotherContact() {
    this.creatingInlineContact = false;
    this.showContactSelector = true;
  }

  onContactCreated(contactInfoId: number) {
    this.customerDto.contactInfoIds.push(contactInfoId);

    this.contactInfoService.getContactInfo(contactInfoId).subscribe({
      next: info => this.selectedContactInfos.push(info),
      error: () => this.toastr.error("Failed to load created contact info")
    });

    this.creatingInlineContact = false;
    this.showContactSelector = false;
  }

  clearContactInfo() {
    // this.customerDto.contactInfoId = 0;
    this.customerDto.contactInfoIds = [];

    this.selectedContactInfos = [];
    this.creatingInlineContact = false;
  }

  removeContactInfo(index: number) {
    const removed = this.selectedContactInfos[index];

    this.selectedContactInfos.splice(index, 1);

    this.customerDto.contactInfoIds =
      this.customerDto.contactInfoIds.filter(id => id !== removed.contactInfoId);

    if (this.selectedContactInfos.length === 0) {
      this.showContactSelector = true;
    }
  }

  loadCustomerStatuses() {
    this.customerStatusesService.getAllCustomerStatuses().subscribe({
      next: (statuses) => (this.customerStatuses = statuses),
      error: (err) => console.error('Error fetching customer statuses:', err)
    });
  }

  onCustomerStatusSelect(event: any) {
    this.customerDto.customerStatusId = +event.target.value;
  }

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
    const selected = this.customerStatuses.find(
      s => s.customerStatusId === this.customerDto.customerStatusId
    );

    if (!selected) return;

    this.editStatus = {
      statusName: selected.statusName,
      notes: selected.notes ?? ''
    };

    this.editingStatus = true;
    this.creatingNewStatus = false;
  }

  cancelEditStatus() {
    this.editingStatus = false;
    this.editStatus = { statusName: '', notes: '' };
  }

  updateCustomerStatus() {
    if (!this.canManageStatuses) return;

    const statusId = this.customerDto.customerStatusId;
    if (!statusId) return;

    this.customerStatusesService
      .updateCustomerStatus(statusId, this.editStatus)
      .subscribe({
        next: () => {
          // 🔑 update list in-place (NO refresh)
          const index = this.customerStatuses.findIndex(
            s => s.customerStatusId === statusId
          );

          if (index !== -1) {
            this.customerStatuses = [
              ...this.customerStatuses.slice(0, index),
              {
                ...this.customerStatuses[index],
                statusName: this.editStatus.statusName,
                notes: this.editStatus.notes
              },
              ...this.customerStatuses.slice(index + 1)
            ];
          }

          this.toastr.success('Customer status updated');
          this.cancelEditStatus();
        },
        error: () => this.toastr.error('Failed to update customer status')
      });
  }

  createCustomerStatus() {
    // if (!this.newStatus.notes?.trim()) {
    //   this.toastr.warning("Please provide status notes.");
    //   return;
    // }

    this.customerStatusesService.createCustomerStatus(this.newStatus).subscribe({
      next: (createdStatus) => {
        this.toastr.success("Customer Status created");
        this.loadCustomerStatuses(); // 🔁 fresh fetch
        this.customerDto.customerStatusId = createdStatus.customerStatusId;
        this.creatingNewStatus = false;
        this.newStatus = { statusName: '', notes: '' };
      },
      error: () => this.toastr.error("Failed to create status")
    });
  }

  get getSelectedStatusName() {
    return this.customerStatuses.find(x => x.customerStatusId == this.customerDto.customerStatusId)?.statusName;
  }

  get stepTitle(): string {
    switch (this.currentStep) {
      case 1:
        return 'Customer Details';
      case 2:
        return 'Contact Information';
      case 3:
        return 'Customer Credit';
      case 4:
        return 'Review & Submit';
      default:
        return 'Customer';
    }
  }

  get stepDescription(): string {
    switch (this.currentStep) {
      case 1:
        return 'Set the customer profile, roles, status, avatar, and direct communication records.';
      case 2:
        return 'Link one or more contact records so the customer has real people attached.';
      case 3:
        return 'Optionally stage the customer credit application before final submission.';
      case 4:
        return 'Review the full payload and submit when everything looks right.';
      default:
        return '';
    }
  }

  addBilling() {
    this.billings.push({
      faxNumber: '',
      toName: '',
      creditLimit: 0,
      thirdParty: false,
      careOf: '',
      paymentTermId: 0,
      billingAddressId: 0,
      billingEmailId: 0,
      billingPhoneId: 0,
      instructions: '',
      customerPaysUnloading: false,
      billingContactId: 0,
      deleted: false,
      customerId: 0,
    });
  }

  addGroup() {
    this.groups.push({
      assignedOn: new Date(),
      role: '',
      status: '',
      customerId: 0,
      groupId: 0,
    });
  }

  //Customer Credit
  onCreditApplicationCreated(dto: CreateCustomerCreditApplicationDto) {
    this.creditApplicationDto = dto;
    this.toastr.success("Credit application stored (pending final submission).");
  }

  chooseCreditSetup(mode: 'later' | 'now'): void {
    this.creditSetupMode = mode;
  }

  // Trigger file input
  triggerFileInput(): void {
    this.fileInput.nativeElement.click();
  }

  // Handle image selection and preview generation
  async onImageSelect(event: Event): Promise<void> {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (!file) return;

    // Validate file size (e.g., max 5MB)
    if (file.size > 5 * 1024 * 1024) {
      this.toastr.error('Image size must be less than 5MB');
      return;
    }

    // Generate a preview URL
    try {
      this.imagePreviewUrl = await this.fileService.generatePreview(file);
      this.imageFile = file;
    } catch (error) {
      console.error('Error generating image preview:', error);
      this.toastr.error('Failed to load image preview.');
    }
  }

  private validateStep(step: number): string[] {

    const errors: string[] = [];

    if (step === 1) {

      if (!this.customerDto.name?.trim()) {
        errors.push("Customer Name is required.");
      }

      if (!this.customerDto.customerStatusId) {
        errors.push("Customer Status is required.");
      }

    }

    if (step === 2) {

      if (!this.customerDto.contactInfoIds || this.customerDto.contactInfoIds.length === 0) {
        errors.push("At least one Contact Information is required.");
      }

    }

    return errors;
  }

  private validateCustomer(): string[] {

    const errors: string[] = [];

    if (!this.customerDto.name?.trim()) {
      errors.push("You're missing the Customer Name.");
    }

    if (!this.customerDto.customerStatusId) {
      errors.push("You're missing the Customer Status.");
    }

    if (!this.customerDto.contactInfoIds || this.customerDto.contactInfoIds.length === 0) {
      errors.push("You're missing Contact Information.");
    }

    return errors;
  }

  async submitCustomer(): Promise<void> {

    if (this.currentStep !== 4) {
      console.warn("Submit triggered outside of Step 4");
      return;
    }

    this.validationErrors = this.validateCustomer();
    this.submitErrorSummary = null;

    if (this.validationErrors.length) {
      this.submitErrorSummary = "Please fix the errors below.";
      // this.toastr.error(this.submitErrorSummary);
      return;
    }

    try {
      this.isLoading = true;

      //NOTE: Kqyre qite nfile service
      let uploadedImageUrl: string | undefined = undefined;
      if (this.imageFile) {
        try {
          const userId = await this.requireCurrentUserId();

          const uploadedFile = await firstValueFrom(
            this.fileService.uploadFile(this.imageFile, 'CustomerImage', userId)
          );
          uploadedImageUrl = this.fileService.constructFileUrl(uploadedFile.filePath);
          this.customerDto.imageUrl = uploadedImageUrl; // Save the image URL in the DTO
        } catch (error) {
          this.toastr.error("Failed to upload the image. Please try again.");
          console.error("Image upload error:", error);
          return;
        }
      }

      // const selectedIds = this.customerDto.contactInfoIds ?? [];
      // if (selectedIds.length === 0) {
      //   this.toastr.error("Please select a Contact Info");
      //   return;
      // }

      // const selectedContactInfoId = this.customerDto.contactInfoId || 0;

      const completeCustomerDto: CreateCompleteCustomerDto = {
        name: this.customerDto.name,
        roleIds: this.customerDto.roles,
        taxId: this.customerDto.taxId,
        customerStatusId: this.customerDto.customerStatusId,
        paysUnloading: this.customerDto.paysUnloading,
        autoInvoice: this.customerDto.autoInvoice,
        invoiceWithoutDocument: this.customerDto.invoiceWithoutDocument,
        extraInformation: this.customerDto.extraInformation,
        // customerPO: this.customerDto.customerPO,
        imageUrl: this.customerDto.imageUrl,

        createdById: await this.requireCurrentUserId(),

        // contactInfoId: this.customerDto.contactInfoId,
        // contactInfoIds: selectedContactInfoId ? [selectedContactInfoId] : [],
        // contactInfoIds: selectedIds,
        contactInfoIds: this.customerDto.contactInfoIds ?? [],

        addressIds: this.addresses.filter(a => a.addressId > 0).map(a => a.addressId),
        addresses: this.addresses.filter(a => a.addressId === 0),

        emailIds: this.emails.filter(e => e.emailId > 0).map(e => e.emailId),
        emails: this.emails.filter(e => e.emailId === 0),

        phoneIds: this.phones.filter(p => p.phoneId > 0).map(p => p.phoneId),
        phones: this.phones.filter(p => p.phoneId === 0),

        // customerContact: { name: this.customerDto.name, contactInfoId: this.customerDto.contactInfoId },
        // contactOwner: { name: this.customerDto.name, contactInfoId: selectedContactInfoId }//this.customerDto.contactInfoId
        // contactOwner: {
        //   name: this.customerDto.name,
        //   contactInfoId: selectedIds[0]
        // }
      };

      this.customerService.createCompleteCustomer(completeCustomerDto).subscribe({
        next: (createdCustomer) => {
          this.toastr.success(`🎉 Customer "${createdCustomer?.name}" created successfully!`);
          this.customerService.addCustomerToList(createdCustomer);
          this.customerService.invalidateCustomerCaches();

          if (this.creditSetupMode === 'now' && this.creditApplicationDto) {
            const creditDto: CreateCustomerCreditApplicationDto = {
              ...this.creditApplicationDto,
              customerId: createdCustomer.customerId
            };

            this.customerCreditApplicationService.createCreditApplication(creditDto)
              .subscribe({
                next: () => this.toastr.success("Customer credit application saved."),
                error: (err) => {
                  this.toastr.error("Customer saved, but credit application failed.");
                  console.error("Credit application creation failed:", err);
                }
              });
          }

          if (this.returnToList) {
            // Default behavior (standalone page)
            this.router.navigate(['/customers']);
          } else {
            // Dialog / inline creation mode
            this.customerCreated.emit(createdCustomer);
          }
        },
        error: (error) => {
          console.error("❌ Failed to create customer:", error);
          this.toastr.error("❌ Customer creation failed!");
        },
        complete: () => {
          this.isLoading = false;
        }
      });
    } catch (error) {
      this.toastr.error("Failed to create customer.");
      console.error(error);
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
