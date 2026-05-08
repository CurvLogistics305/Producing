import { CommonModule } from '@angular/common';
import { Component, Inject, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { EmailChipInputComponent } from 'src/app/components/shared/inputs/email-chip-input/email-chip-input.component';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ToastrService } from 'ngx-toastr';
import { filter, Subject, take, takeUntil } from 'rxjs';
import { SendDocumentEmailDto } from 'src/DTOs/document/documentInstance/sendDocumentEmailDto';
import { DocumentInstanceService } from 'src/services/components/documents/document-instance.service';
import { OrderAuditLogService } from 'src/services/components/orders/order-audit-log.service';
import { UserService } from 'src/services/shared/user.service';

export interface DocumentEmailModalData {
  documentInstanceId: number;
  documentTitle: string;
  orderId: number;
}

@Component({
  selector: 'app-document-email-modal',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatDialogModule,
    MatButtonModule,
    MatProgressSpinnerModule,
    EmailChipInputComponent,
  ],
  templateUrl: './document-email-modal.component.html',
  styleUrl: './document-email-modal.component.css'
})
export class DocumentEmailModalComponent implements OnInit, OnDestroy {

  toChips: string[] = [];
  ccChips: string[] = [];
  message = '';
  senderName = '';
  senderEmail = '';

  isSending = false;
  sendError: string | null = null;

  private destroy$ = new Subject<void>();

  constructor(
    public dialogRef: MatDialogRef<DocumentEmailModalComponent>,
    @Inject(MAT_DIALOG_DATA) public data: DocumentEmailModalData,
    private documentInstanceService: DocumentInstanceService,
    private orderAuditLogService: OrderAuditLogService,
    private userService: UserService,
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
      this.message =
        `Greetings!\n\n` +
        `${this.senderName} has sent you the ${this.data.documentTitle}.\n\n` +
        `Best regards,\n${this.senderName}\nProducing Inc.`;
    });
  }

  get hasValidTo(): boolean {
    return this.toChips.length > 0;
  }

  onSend(): void {
    if (this.toChips.length === 0) {
      this.sendError = 'At least one recipient email is required.';
      return;
    }

    this.isSending = true;
    this.sendError = null;

    const dto: SendDocumentEmailDto = {
      toEmails: this.toChips,
      ccEmails: this.ccChips,
      message: this.message,
      replyToEmail: this.senderEmail || null
    };

    this.documentInstanceService.sendEmail(this.data.documentInstanceId, dto).subscribe({
      next: () => {
        const userId = this.userService.currentUserValue?.userId;
        if (userId) {
          this.orderAuditLogService.batchCreate({ logs: [{
            orderId: this.data.orderId,
            userId,
            eventType: 'DocumentEmailed',
            entityLabel: this.data.documentTitle,
            entityId: this.data.documentInstanceId,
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
