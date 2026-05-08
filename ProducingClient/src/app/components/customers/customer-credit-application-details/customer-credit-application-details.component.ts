import { Component, Inject, OnInit } from '@angular/core';
import { CreditSupplierListComponent } from '../create-customer/credit-supplier-list/credit-supplier-list.component';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { GetCustomerCreditApplicationDto } from 'src/DTOs/customers/customerCredit/getCustomerCreditApplicationDto';
import { UpdateCustomerCreditApplicationDto } from 'src/DTOs/customers/customerCredit/updateCustomerCreditApplicationDto';
import { CreditApplicationEditorComponent } from '../create-customer/credit-application-editor/credit-application-editor.component';
import { CustomerCreditApplicationsService } from 'src/services/components/customers/customerCredit/customer-credit-applications.service';
import { CustomerCreditStatusesService } from 'src/services/components/customers/customerCredit/customer-credit-statuses.service';
import { GetCustomerCreditStatusDto } from 'src/DTOs/customers/customerCredit/customerCreditStatus/getCustomerCreditStatusDto';
import { CustomerCreditStatusBadgeComponent } from '../shared/customer-credit-status-badge/customer-credit-status-badge.component';
import { DocumentInstanceService } from 'src/services/components/documents/document-instance.service';
import { MAT_DIALOG_DATA, MatDialog, MatDialogModule } from '@angular/material/dialog';
import { FileService } from 'src/services/shared/fileHandling/file.service';
import { GetDocumentInstanceDto } from 'src/DTOs/document/documentInstance/getDocumentInstanceDto';
import { DocumentViewerComponent } from '../../shared/document-viewer/document-viewer.component';
import { UserService } from 'src/services/shared/user.service';
import { DocumentViewerService } from 'src/services/shared/document-viewer.service';

@Component({
  selector: 'app-customer-credit-application-details',
  imports: [
    CommonModule,
    FormsModule,
    MatDialogModule,
    CreditApplicationEditorComponent,
    CreditSupplierListComponent,
    CustomerCreditStatusBadgeComponent
  ],
  templateUrl: './customer-credit-application-details.component.html',
  styleUrl: './customer-credit-application-details.component.css'
})
export class CustomerCreditApplicationDetailsComponent implements OnInit {

  appId!: number;

  creditApp: GetCustomerCreditApplicationDto | null = null;
  loading = true;

  /** Edit session state */
  original: UpdateCustomerCreditApplicationDto | null = null;
  editable: UpdateCustomerCreditApplicationDto | null = null;

  editing = false;
  hasChanges = false;

  statusList: GetCustomerCreditStatusDto[] = [];

  documents$ = this.documentInstanceService.instances$;
  documentsLoading$ = this.documentInstanceService.loading$;

  constructor(
    private route: ActivatedRoute,
    private customerCreditApplicationsService: CustomerCreditApplicationsService,
    private customerCreditStatusesService: CustomerCreditStatusesService,
    private documentInstanceService: DocumentInstanceService,
    private fileService: FileService,
    private userService: UserService,
    private dialog: MatDialog,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.appId = Number(this.route.snapshot.paramMap.get('id'));

    this.customerCreditStatusesService.getAll().subscribe(statuses => {
      this.statusList = statuses;
    });

    this.route.queryParamMap.subscribe(params => {
      const mode = params.get('mode');
      if (mode === 'edit') {
        this.editing = true;
      }
    });

    this.load();

    console.log(this.creditApp)
  }

  /* =========================
     Load / Refresh
     ========================= */

  load() {
    this.loading = true;

    this.customerCreditApplicationsService
      .getCreditApplicationById(this.appId)
      .subscribe({
        next: res => {
          this.creditApp = res;
          this.loading = false;

          if (this.editing) {
            this.startEdit(); // extract enableEdit logic here
          }

          this.loadDocuments();
        },
        error: err => {
          console.error(err);
          this.loading = false;
        }
      });
  }

  startEdit() {
    if (!this.creditApp) return;

    this.original = this.mapToUpdateDto(this.creditApp);
    this.editable = structuredClone(this.original);
    this.hasChanges = false;
    this.editing = true;
  }

  loadDocuments(): void {
    if (!this.creditApp) return;

    this.documentInstanceService
      .getByCreditApplication(this.creditApp.customerCreditApplicationId)
      .subscribe();
  }

  /* =========================
     Edit session lifecycle
     ========================= */

  enableEdit(): void {
    if (!this.creditApp) return;

    const mapped = this.mapToUpdateDto(this.creditApp);

    // Snapshot
    this.original = structuredClone(mapped);
    this.editable = structuredClone(mapped);

    this.editing = true;
    this.hasChanges = false;
  }

  cancelEdit(): void {
    this.editable = null;
    this.original = null;
    this.editing = false;
    this.hasChanges = false;
  }

  // saveEdit(): void {
  //   if (!this.editable) return;

  //   this.editable.updatedById =
  //     this.userService.currentUserValue?.userId!;

  //   this.customerCreditApplicationsService
  //     .updateCreditApplication(
  //       this.editable.customerCreditApplicationId,
  //       this.editable
  //     )
  //     .subscribe({
  //       next: () => {
  //         this.editing = false;
  //         this.hasChanges = false;
  //         this.original = null;
  //         this.editable = null;

  //         this.load();
  //       },
  //       error: err => console.error(err)
  //     });
  // }
  saveEdit(): void {
    if (!this.editable || !this.original) return;

    this.editable.updatedById =
      this.userService.currentUserValue?.userId!;

    const statusChanged =
      this.original.customerCreditStatusId !==
      this.editable.customerCreditStatusId;

    if (statusChanged) {
      const newStatus = this.editable.customerCreditStatusId;

      if (newStatus == null) {
        console.error('Status change detected but new status is undefined');
        return;
      }

      this.customerCreditApplicationsService
        .updateStatus(this.editable.customerCreditApplicationId, newStatus)
        .subscribe({
          next: () => this.saveDataChanges(),
          error: err => console.error(err)
        });
    } else {
      this.saveDataChanges();
    }
  }

  private saveDataChanges(): void {
    this.customerCreditApplicationsService
      .updateCreditApplication(
        this.editable!.customerCreditApplicationId,
        this.editable!
      )
      .subscribe({
        next: () => {
          this.editing = false;
          this.hasChanges = false;
          this.original = null;
          this.editable = null;
          this.load();
        },
        error: err => console.error(err)
      });
  }

  /* =========================
     Change tracking
     ========================= */

  onEditableChanged(): void {
    if (!this.original || !this.editable) {
      this.hasChanges = false;
      return;
    }

    this.hasChanges =
      JSON.stringify(this.original) !== JSON.stringify(this.editable);
  }

  /* =========================
     Status helpers
     ========================= */

  get currentStatusName(): string {
    if (!this.creditApp || !this.statusList.length) return '';
    const match = this.statusList.find(
      s => s.customerCreditStatusId === this.creditApp!.customerCreditStatusId
    );
    return match?.name ?? '';
  }

  getStatusClass(statusId?: number): string {
    switch (statusId) {
      case 1: return 'status-pending';
      case 2: return 'status-approved';
      case 3: return 'status-rejected';
      default: return 'status-default';
    }
  }

  get editableStatusName(): string {
    if (!this.editable || !this.statusList.length) return '';
    return (
      this.statusList.find(
        s => s.customerCreditStatusId === this.editable!.customerCreditStatusId
      )?.name ?? ''
    );
  }

  get editableStatusClass(): string {
    if (!this.editable) return 'status-default';

    switch (this.editable.customerCreditStatusId) {
      case 1:
        return 'status-pending';
      case 2:
        return 'status-approved';
      case 3:
        return 'status-rejected';
      default:
        return 'status-default';
    }
  }

  updateStatus(statusId: number) {
    if (!this.creditApp) return;

    this.customerCreditApplicationsService
      .updateStatus(this.creditApp.customerCreditApplicationId, statusId)
      .subscribe(() => {
        this.load();
      });
  }

  /* =========================
     Mapping
     ========================= */

  private mapToUpdateDto(
    src: GetCustomerCreditApplicationDto
  ): UpdateCustomerCreditApplicationDto {
    return {
      customerCreditApplicationId: src.customerCreditApplicationId,
      customerCreditStatusId: src.customerCreditStatusId,

      customerId: src.customerId,
      documentId: src.documentId,

      applicationDate: new Date(src.applicationDate),

      companyName: src.companyName,
      businessAddress: src.businessAddress,
      city: src.city,
      state: src.state,
      zipCode: src.zipCode,
      phoneNumber: src.phoneNumber,
      faxNumber: src.faxNumber,
      ein: src.ein,

      businessType: src.businessType,
      parentCompany: src.parentCompany,
      yearEstablished: src.yearEstablished,
      typeOfBusiness: src.typeOfBusiness,

      estimatedMonthlyPurchases: src.estimatedMonthlyPurchases,
      creditAmountRequested: src.creditAmountRequested,

      accountsPayableContact: src.accountsPayableContact,
      invoiceEmail: src.invoiceEmail,

      ownerName: src.ownerName,
      partner1Name: src.partner1Name,
      partner2Name: src.partner2Name,
      president: src.president,
      vicePresident: src.vicePresident,
      controller: src.controller,
      apSupervisor: src.apSupervisor,

      bankName: src.bankName,
      bankAddress: src.bankAddress,
      bankCity: src.bankCity,
      bankState: src.bankState,
      bankPhone: src.bankPhone,
      bankContactPerson: src.bankContactPerson,
      bankAccountNumber: src.bankAccountNumber,

      supplierReferences: src.supplierReferences.map(s => ({
        supplierName: s.supplierName,
        supplierAddress: s.supplierAddress,
        city: s.city,
        state: s.state
      })),

      agreedToTerms: src.agreedToTerms,

      authorizedName: src.authorizedName,
      authorizedTitle: src.authorizedTitle,
      authorizedSignature: src.authorizedSignature,

      achEnabled: src.achEnabled,
      achContactName: src.achContactName,
      achContactPhone: src.achContactPhone,
      achContactFax: src.achContactFax,
      achAccountType: src.achAccountType,
      achBankName: src.achBankName,
      achBankAddress: src.achBankAddress,
      achRoutingNumber: src.achRoutingNumber,
      achAccountNumber: src.achAccountNumber,

      // base entity fields (backend authoritative)
      updatedById: this.userService.currentUserValue?.userId!,
      createdById: src.createdById,
      createdDate: src.createdDate
    };
  }

  /* =========================
     Documents (unchanged)
     ========================= */

  viewDocument(doc: GetDocumentInstanceDto): void {
    let fileUrl: string | null = null;

    if (doc.filePath) {
      fileUrl = this.fileService.constructFileUrl(doc.filePath);
    } else if (doc.fileId) {
      fileUrl = this.fileService.constructFileUrlFromId(doc.fileId);
    }

    if (!fileUrl) return;

    this.dialog.open(DocumentViewerComponent, {
      data: {
        fileUrl,
        contentType: 'application/pdf'
      },
      width: '80%',
      height: '80%'
    });
  }

  downloadDocument(doc: GetDocumentInstanceDto): void {
    if (!doc.filePath) return;

    const url = this.fileService.constructFileUrl(doc.filePath);
    window.open(url, '_blank');
  }

  generateCreditApplication(): void {
    if (!this.creditApp) return;

    this.documentInstanceService.create({
      title: 'Customer Credit Application',
      mode: 'customerCreditApplication',
      customerCreditApplicationId: this.creditApp.customerCreditApplicationId,
      userId: this.userService.currentUserValue?.userId!,
      dataJson: '{}'
    }).subscribe(created => {
      this.documentInstanceService.addInstanceToList(created);
      this.viewDocument(created);
    });
  }

  generateAch(): void {
    if (!this.creditApp) return;

    this.documentInstanceService.create({
      title: 'Customer Credit ACH Authorization',
      mode: 'customerCreditAch',
      customerCreditApplicationId: this.creditApp.customerCreditApplicationId,
      userId: this.userService.currentUserValue?.userId!,
      dataJson: '{}'
    }).subscribe(created => {
      this.documentInstanceService.addInstanceToList(created);
      this.viewDocument(created);
    });
  }
}