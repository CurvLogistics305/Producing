import { Component, Input, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { GetOrderAuditLogDto } from 'src/DTOs/orders/orderAuditLog/getOrderAuditLogDto';
import { CreateOrderPhytoCertificateDto } from 'src/DTOs/orders/orderPhytoCertificate/createOrderPhytoCertificateDto';
import { UpdateOrderPhytoCertificateDto } from 'src/DTOs/orders/orderPhytoCertificate/updateOrderPhytoCertificateDto';
import { OrderAuditLogService } from 'src/services/components/orders/order-audit-log.service';
import { OrderPhytoCertificateService } from 'src/services/components/orders/order-phyto-certificate.service';
import { UserService } from 'src/services/shared/user.service';

@Component({
  selector: 'app-order-phyto-customs',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './order-phyto-customs.component.html',
  styleUrl: './order-phyto-customs.component.css'
})
export class OrderPhytoCustomsComponent implements OnInit {
  @Input() orderId!: number;

  isNew = true;
  isSaving = false;
  certificateId: number | null = null;
  lastSavedAt: Date | null = null;

  // Phyto fields
  inspectionDate: string = '';
  inspectionTime: string = '';
  transportMethod: string = '';
  loadingPort: string = '';
  countryOfDest: string = '';
  portOfEntry: string = '';
  inspectionCo: string = '';
  commentsAndCustomDescription: string = '';

  // Customs fields
  origin: string = '';
  fda: string = '';
  exportCarrier: string = '';
  flightNumber: string = '';
  irsNumber: string = '';
  portOfEntryCustoms: string = '';
  customs: string = '';

  saveHistory: GetOrderAuditLogDto[] = [];

  constructor(
    private phytoService: OrderPhytoCertificateService,
    private auditLogService: OrderAuditLogService,
    private userService: UserService,
    private toastr: ToastrService
  ) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.phytoService.getByOrderId(this.orderId).subscribe({
      next: (cert) => {
        if (cert) {
          this.isNew = false;
          this.certificateId = cert.orderPhytoCertificateId;
          this.lastSavedAt = cert.lastUpdatedOn ? new Date(cert.lastUpdatedOn) : null;

          this.inspectionDate = cert.inspectionDate ? cert.inspectionDate.substring(0, 10) : '';
          this.inspectionTime = cert.inspectionTime ?? '';
          this.transportMethod = cert.transportMethod ?? '';
          this.loadingPort = cert.loadingPort ?? '';
          this.countryOfDest = cert.countryOfDest ?? '';
          this.portOfEntry = cert.portOfEntry ?? '';
          this.inspectionCo = cert.inspectionCo ?? '';
          this.commentsAndCustomDescription = cert.commentsAndCustomDescription ?? '';

          this.origin = cert.origin ?? '';
          this.fda = cert.fda ?? '';
          this.exportCarrier = cert.exportCarrier ?? '';
          this.flightNumber = cert.flightNumber ?? '';
          this.irsNumber = cert.irsNumber ?? '';
          this.portOfEntryCustoms = cert.portOfEntryCustoms ?? '';
          this.customs = cert.customs ?? '';
        }
      }
    });

    this.auditLogService.getByOrderId(this.orderId).subscribe({
      next: (all) => {
        this.saveHistory = all.filter(l => l.entityLabel === 'Phyto/Customs');
      }
    });
  }

  onSave(): void {
    const userId = this.userService.currentUserValue?.userId;
    if (!userId) {
      this.toastr.error('User session not available.');
      return;
    }

    this.isSaving = true;

    const baseFields = {
      inspectionDate: this.inspectionDate || null,
      inspectionTime: this.inspectionTime || null,
      transportMethod: this.transportMethod || null,
      loadingPort: this.loadingPort || null,
      countryOfDest: this.countryOfDest || null,
      portOfEntry: this.portOfEntry || null,
      inspectionCo: this.inspectionCo || null,
      commentsAndCustomDescription: this.commentsAndCustomDescription || null,
      origin: this.origin || null,
      fda: this.fda || null,
      exportCarrier: this.exportCarrier || null,
      flightNumber: this.flightNumber || null,
      irsNumber: this.irsNumber || null,
      portOfEntryCustoms: this.portOfEntryCustoms || null,
      customs: this.customs || null
    };

    if (this.isNew) {
      const dto: CreateOrderPhytoCertificateDto = { orderId: this.orderId, updatedById: userId, ...baseFields };

      this.phytoService.create(dto).subscribe({
        next: (id) => {
          this.certificateId = id;
          this.isNew = false;
          this.isSaving = false;
          this.lastSavedAt = new Date();
          this.toastr.success('Phyto/Customs saved.');
          this.postSaveAuditLog(userId);
        },
        error: () => {
          this.isSaving = false;
          this.toastr.error('Failed to save.');
        }
      });
    } else {
      const dto: UpdateOrderPhytoCertificateDto = { updatedById: userId, ...baseFields };

      this.phytoService.update(this.certificateId!, dto).subscribe({
        next: () => {
          this.isSaving = false;
          this.lastSavedAt = new Date();
          this.toastr.success('Phyto/Customs updated.');
          this.postSaveAuditLog(userId);
        },
        error: () => {
          this.isSaving = false;
          this.toastr.error('Failed to update.');
        }
      });
    }
  }

  private postSaveAuditLog(userId: string): void {
    this.auditLogService.batchCreate({ logs: [{
      orderId: this.orderId,
      userId,
      eventType: 'HeaderChanged',
      entityLabel: 'Phyto/Customs',
      fieldName: 'Saved'
    }]}).subscribe({
      next: () => {
        this.auditLogService.getByOrderId(this.orderId).subscribe({
          next: (all) => {
            this.saveHistory = all.filter(l => l.entityLabel === 'Phyto/Customs');
          }
        });
      }
    });
  }
}
