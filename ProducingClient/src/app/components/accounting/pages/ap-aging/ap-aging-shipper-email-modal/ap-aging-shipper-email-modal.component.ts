import { CommonModule } from '@angular/common';
import { Component, Inject, OnInit, OnDestroy } from '@angular/core';
import { filter, Subject, take, takeUntil } from 'rxjs';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialog, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { GenerateShipperConfirmationDto } from 'src/DTOs/accounting/generateShipperConfirmationDto';
import { SendShipperConfirmationEmailDto } from 'src/DTOs/accounting/sendShipperConfirmationEmailDto';
import { GetEmailDto } from 'src/DTOs/contacts/email/getEmailDto';
import { GetDocumentInstanceDto } from 'src/DTOs/document/documentInstance/getDocumentInstanceDto';
import { AccountingService } from 'src/app/components/accounting/services/accounting.service';
import { EmailChipInputComponent } from 'src/app/components/shared/inputs/email-chip-input/email-chip-input.component';
import { DocumentViewerComponent } from 'src/app/components/shared/document-viewer/document-viewer.component';
import { DocumentInstanceService } from 'src/services/components/documents/document-instance.service';
import { CustomerService } from 'src/services/components/customers/customer.service';
import { OrderAuditLogService } from 'src/services/components/orders/order-audit-log.service';
import { FileService } from 'src/services/shared/fileHandling/file.service';
import { UserService } from 'src/services/shared/user.service';

export interface ApAgingShipperEmailModalData {
  orderId: number;
  vendorCustomerId: number;
  vendorName: string;
  poNumber: number | null;
  pickupNumber: string | null;
}

@Component({
  selector: 'app-ap-aging-shipper-email-modal',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatDialogModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    EmailChipInputComponent,
  ],
  templateUrl: './ap-aging-shipper-email-modal.component.html',
  styleUrl: './ap-aging-shipper-email-modal.component.css'
})
export class ApAgingShipperEmailModalComponent implements OnInit, OnDestroy {

  allEmails: GetEmailDto[] = [];
  toChips: string[] = [];
  ccChips: string[] = [];

  message = '';
  senderName = '';
  senderEmail = '';

  private destroy$ = new Subject<void>();

  documents: GetDocumentInstanceDto[] = [];
  selectedDocumentInstanceId: number | null = null;

  isLoadingEmails = true;
  isLoadingDocuments = true;
  isGenerating = false;
  isSending = false;
  sendError: string | null = null;

  editingDocId: number | null = null;
  editingDocTitle = '';
  isRenamingDoc = false;

  constructor(
    public dialogRef: MatDialogRef<ApAgingShipperEmailModalComponent>,
    @Inject(MAT_DIALOG_DATA) public data: ApAgingShipperEmailModalData,
    private customerService: CustomerService,
    private documentInstanceService: DocumentInstanceService,
    private accountingService: AccountingService,
    private orderAuditLogService: OrderAuditLogService,
    private matDialog: MatDialog,
    private fileService: FileService,
    private userService: UserService,
    private router: Router,
    private toastr: ToastrService
  ) { }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  ngOnInit(): void {
    this.userService.currentUser$.pipe(
      filter(u => !!u),
      take(1),
      takeUntil(this.destroy$)
    ).subscribe(user => {
      this.senderName = `${user!.firstName} ${user!.lastName}`.trim();
      this.senderEmail = user!.email;
      const ref = this.data.pickupNumber ?? '—';
      this.message =
        `Greetings ${this.data.vendorName},\n\n` +
        `${this.senderName} has sent you the Shipper Confirmation for Reference: ${ref}.\n\n` +
        `Best regards,\n${this.senderName}\nProducing Inc.`;
    });

    this.customerService.getAllEmails(this.data.vendorCustomerId).subscribe({
      next: emails => {
        this.allEmails = emails;
        if (emails.length > 0) {
          const primary = emails.find(e => e.isPrimary) ?? emails[0];
          this.toChips = [primary.emailAddress];
        }
        this.isLoadingEmails = false;
      },
      error: () => {
        this.isLoadingEmails = false;
      }
    });

    const vendorNameLower = this.data.vendorName.toLowerCase();
    this.documentInstanceService.getByOrder(this.data.orderId).subscribe({
      next: docs => {
        this.documents = docs.filter(d =>
          d.mode === 'shipperConfirmation' &&
          d.title.toLowerCase().includes(vendorNameLower)
        );
        if (this.documents.length > 0) {
          this.selectedDocumentInstanceId = this.documents[0].documentInstanceId;
        }
        this.isLoadingDocuments = false;
      },
      error: () => {
        this.isLoadingDocuments = false;
      }
    });
  }

  startRenameDoc(doc: GetDocumentInstanceDto): void {
    this.editingDocId = doc.documentInstanceId;
    this.editingDocTitle = doc.title;
  }

  cancelRenameDoc(): void {
    this.editingDocId = null;
    this.editingDocTitle = '';
  }

  saveRenameDoc(doc: GetDocumentInstanceDto): void {
    const newTitle = this.editingDocTitle.trim();
    if (!newTitle) return;
    this.isRenamingDoc = true;
    this.documentInstanceService.update(doc.documentInstanceId, { title: newTitle }).subscribe({
      next: () => {
        doc.title = newTitle;
        this.isRenamingDoc = false;
        this.editingDocId = null;
        this.editingDocTitle = '';
        this.toastr.success('Document renamed.');
      },
      error: () => {
        this.isRenamingDoc = false;
        this.toastr.error('Failed to rename document.');
      }
    });
  }

  addEmailChip(email: string): void {
    if (!this.toChips.includes(email)) {
      this.toChips = [...this.toChips, email];
    }
  }

  previewDocument(doc: GetDocumentInstanceDto): void {
    if (!doc.filePath) return;
    this.matDialog.open(DocumentViewerComponent, {
      data: {
        fileUrl: this.fileService.constructFileUrl(doc.filePath),
        contentType: 'application/pdf'
      },
      width: '80%',
      height: '80%'
    });
  }

  onGenerateNow(): void {
    this.isGenerating = true;
    const dto: GenerateShipperConfirmationDto = {
      orderId: this.data.orderId,
      vendorCustomerId: this.data.vendorCustomerId,
      userId: this.userService.currentUserValue?.userId ?? ''
    };

    this.accountingService.generateShipperConfirmation(dto).subscribe({
      next: doc => {
        this.documents.push(doc);
        this.selectedDocumentInstanceId = doc.documentInstanceId;
        this.isGenerating = false;
      },
      error: () => {
        this.toastr.error('Failed to generate the document. Please try again.');
        this.isGenerating = false;
      }
    });
  }

  onViewOrder(): void {
    this.router.navigate(['/orders/view', this.data.orderId]);
    this.dialogRef.close();
  }

  onSend(): void {
    if (this.toChips.length === 0) {
      this.sendError = 'At least one recipient email is required.';
      return;
    }

    this.isSending = true;
    this.sendError = null;

    const dto: SendShipperConfirmationEmailDto = {
      orderId: this.data.orderId,
      vendorCustomerId: this.data.vendorCustomerId,
      vendorName: this.data.vendorName,
      toEmails: this.toChips,
      ccEmails: this.ccChips,
      message: this.message,
      documentInstanceId: this.selectedDocumentInstanceId,
      replyToEmail: this.senderEmail || null
    };

    this.accountingService.sendShipperConfirmationEmail(dto).subscribe({
      next: () => {
        const userId = this.userService.currentUserValue?.userId;
        if (userId && this.selectedDocumentInstanceId) {
          this.orderAuditLogService.batchCreate({ logs: [{
            orderId: this.data.orderId,
            userId,
            eventType: 'DocumentEmailed',
            entityLabel: 'Shipper Confirmation',
            entityId: this.selectedDocumentInstanceId,
            description: this.toChips.join(', ')
          }]}).subscribe();
        }
        this.dialogRef.close(true);
      },
      error: () => {
        this.sendError = 'Failed to send. Please try again.';
        this.isSending = false;
      }
    });
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}
