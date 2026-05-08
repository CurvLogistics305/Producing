import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CreateCustomerCreditApplicationDto } from 'src/DTOs/customers/customerCredit/createCustomerCreditApplicationDto';
import { CreateCreditSupplierReferenceDto } from 'src/DTOs/customers/customerCredit/creditSupplierReference/createCreditSupplierReferenceDto';
import { CreditSupplierEditorComponent } from '../credit-supplier-editor/credit-supplier-editor.component';
import { CreditSupplierListComponent } from '../credit-supplier-list/credit-supplier-list.component';
import { ToastrService } from 'ngx-toastr';
import { CustomerDropdownComponent } from 'src/app/components/orders/shared/customer-dropdown/customer-dropdown.component';
import { ActivatedRoute, Router } from '@angular/router';
import { CustomerCreditApplicationsService } from 'src/services/components/customers/customerCredit/customer-credit-applications.service';
import { UserService } from 'src/services/shared/user.service';

@Component({
  selector: 'app-credit-application-creator',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    CreditSupplierEditorComponent,
    CreditSupplierListComponent,
    CustomerDropdownComponent
  ],
  templateUrl: './credit-application-creator.component.html',
  styleUrls: ['./credit-application-creator.component.css'],
})
export class CreditApplicationCreatorComponent {
  // @Input() customerId!: number;
  @Input() customerId?: number;  // Provided only when embedded
  @Input() context: "embedded" | "standalone" = "embedded";

  @Output() create = new EventEmitter<CreateCustomerCreditApplicationDto>();

  model: CreateCustomerCreditApplicationDto = {
    customerId: 0,

    applicationDate: new Date(),

    companyName: '',
    businessAddress: '',
    city: '',
    state: '',
    zipCode: '',
    phoneNumber: '',
    faxNumber: '',
    ein: '',

    businessType: '',
    parentCompany: '',
    yearEstablished: 0,
    typeOfBusiness: '',

    estimatedMonthlyPurchases: 0,
    creditAmountRequested: 0,

    accountsPayableContact: '',
    invoiceEmail: '',

    ownerName: '',
    partner1Name: '',
    partner2Name: '',
    president: '',
    vicePresident: '',
    controller: '',
    apSupervisor: '',

    bankName: '',
    bankAddress: '',
    bankCity: '',
    bankState: '',
    bankPhone: '',
    bankContactPerson: '',
    bankAccountNumber: '',

    supplierReferences: [],

    agreedToTerms: false,

    authorizedName: '',
    authorizedTitle: '',
    authorizedSignature: '',

    achEnabled: false,
    achContactName: '',
    achContactPhone: '',
    achContactFax: '',
    achAccountType: '',
    achBankName: '',
    achBankAddress: '',
    achRoutingNumber: '',
    achAccountNumber: '',
    createdById: ''
  };

  saving = false;

  embeddedSaved = false;

  constructor(private route: ActivatedRoute,
    private toastr: ToastrService,
    private creditAppService: CustomerCreditApplicationsService,
    private userService: UserService,
    private router: Router) { }

  ngOnInit() {
    const contextFromRoute = this.route.snapshot.data['context'];
    if (contextFromRoute) {
      this.context = contextFromRoute;
    }

    if (this.context === 'embedded' && this.customerId) {
      this.model.customerId = this.customerId;
    }
  }

  onCustomerSelected(customerId: number | null) {
    this.model.customerId = customerId ?? 0;
  }

  onSuppliersChanged(list: CreateCreditSupplierReferenceDto[]) {
    this.model.supplierReferences = list;
  }

  onSave() {
    this.model.createdById = this.userService.currentUserValue?.userId!;

    // EMBEDDED → send to parent only
    if (this.context === 'embedded') {
      this.embeddedSaved = true;
      this.create.emit(this.model);
      return;
    }

    // STANDALONE → must save to backend
    if (this.model.customerId <= 0) {
      this.toastr.error("Please select a customer first.");
      return;
    }

    this.saving = true;

    this.creditAppService.createCreditApplication(this.model).subscribe({
      next: (createdId) => {
        this.toastr.success("Credit application created.");
        this.creditAppService.invalidateCache();
        this.router.navigate(['/customers/credit-applications', createdId]);
      },
      error: (err) => {
        console.error("Create credit application failed", err);
        this.toastr.error("Failed to create credit application.");
      },
      complete: () => {
        this.saving = false;
      }
    });
  }

  onNumericFocus(event: FocusEvent) {
    const input = event.target as HTMLInputElement;

    // Select entire value so typing replaces 0 instead of appending
    setTimeout(() => input.select(), 0);
  }

  onMoneyChanged(
    field: 'estimatedMonthlyPurchases' | 'creditAmountRequested',
    value: string
  ): void {
    this.model[field] = this.parseMoney(value);
  }

  formatNumber(value: number | null): string {
    if (value == null) return '';
    return value.toLocaleString('en-US', {
      minimumFractionDigits: 0,
      maximumFractionDigits: 2
    });
  }

  formatMoney(value: number | null): string {
    return this.formatNumber(value);
  }

  parseNumber(value: string): number | null {
    if (!value) return null;
    const cleaned = value.replace(/,/g, '');
    const parsed = Number(cleaned);
    return isNaN(parsed) ? null : parsed;
  }

  parseMoney(value: string): number {
    if (!value) return 0;

    const digitsOnly = value.replace(/[^\d.]/g, '');
    const firstDotIndex = digitsOnly.indexOf('.');
    const normalized =
      firstDotIndex === -1
        ? digitsOnly
        : `${digitsOnly.slice(0, firstDotIndex + 1)}${digitsOnly
            .slice(firstDotIndex + 1)
            .replace(/\./g, '')}`;

    const [wholePart, decimalPart] = normalized.split('.');
    const limited = decimalPart != null
      ? `${wholePart}.${decimalPart.slice(0, 2)}`
      : wholePart;

    return this.parseNumber(limited) ?? 0;
  }
}
