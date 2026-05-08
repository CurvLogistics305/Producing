import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CreateDocumentInstanceDto } from 'src/DTOs/document/documentInstance/createDocumentInstanceDto';
import { CanadianConfirmationTemplateDataDto } from 'src/models/documents/canadianConfirmation/canadianConfirmationTemplateDataDto';
import { DocumentInstanceService } from 'src/services/components/documents/document-instance.service';
import { OrderAuditLogService } from 'src/services/components/orders/order-audit-log.service';
import { OrderService } from 'src/services/components/orders/order.service';
import { UserService } from 'src/services/shared/user.service';

@Component({
  selector: 'app-canadian-confirmation-generator',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './canadian-confirmation-generator.component.html',
  styleUrl: './canadian-confirmation-generator.component.css'
})
export class CanadianConfirmationGeneratorComponent implements OnInit {

  @Input() model!: CanadianConfirmationTemplateDataDto;
  @Input() orderId!: number;

  @Output() cancelled = new EventEmitter<void>();
  @Output() generated = new EventEmitter<void>();

  loading = false;

  constructor(
    private documentInstanceService: DocumentInstanceService,
    private orderAuditLogService: OrderAuditLogService,
    private orderService: OrderService,
    private userService: UserService
  ) { }

  ngOnInit() {
    // Parent already provides the model
    if (this.model) {
      this.normalizeDates();
    }
  }

  normalizeDates() {
    this.model.dateDirectShipmentToCanada =
      this.toDateInput(this.model.dateDirectShipmentToCanada);

    this.model.datePurchased =
      this.toDateInput(this.model.datePurchased);

    this.model.dateOfDeliveryIfDeliveredSale =
      this.toDateInput(this.model.dateOfDeliveryIfDeliveredSale);
  }

  toDateInput(dateStr: string | null | undefined): string {
    if (!dateStr) return '';

    // Expected backend PDF format: MM/dd/yy
    const parts = dateStr.split('/');
    if (parts.length !== 3) return '';

    const [MM, DD, YY] = parts;
    const YYYY = YY.length === 2 ? `20${YY}` : YY;

    return `${YYYY}-${MM.padStart(2, '0')}-${DD.padStart(2, '0')}`;
  }

  addItem() {
    this.model.items.push({
      harmonizedCode: '',
      specification: '',
      countryOfOrigin: '',
      netWeight: 0,
      numberOfPackages: 0,
      pricePerPackage: 0,
      totalCost: 0
    });
  }

  removeItem(i: number) {
    this.model.items.splice(i, 1);
    this.updateTotals();
  }

  updateTotals() {
    let totalWeight = 0;
    let totalCost = 0;

    for (const item of this.model.items) {
      item.totalCost =
        (item.pricePerPackage || 0) * (item.numberOfPackages || 0);

      totalWeight += (item.netWeight || 0) * (item.numberOfPackages || 0);
      totalCost += item.totalCost;
    }

    this.model.totalNetWeight = totalWeight;
    this.model.totalCostAllCommodities = totalCost;
  }

  cancel() {
    this.cancelled.emit();
  }

  submit() {
    this.loading = true;
    this.updateTotals();

    const dto: CreateDocumentInstanceDto = {
      documentTemplateId: 1, // This will later map to actual template
      title: `Canadian Confirmation ${this.model.commercialInvoiceNumber}`,
      dataJson: JSON.stringify(this.model),
      userId: this.userService.currentUserValue?.userId!,
      orderId: this.orderId,
      mode: 'canadianConfirmation'
    };

    this.documentInstanceService.create(dto).subscribe({
      next: (createdInstance) => {
        this.loading = false;
        this.documentInstanceService.addInstanceToList(createdInstance);

        const userId = this.userService.currentUserValue?.userId;
        if (userId) {
          this.orderAuditLogService.batchCreate({ logs: [{
            orderId: this.orderId, userId, eventType: 'DocumentGenerated',
            entityLabel: 'Canadian Confirmation', entityId: createdInstance.documentInstanceId
          }]}).subscribe();
        }

        this.generated.emit();
      },
      error: err => {
        console.error('Error generating Canadian Confirmation:', err);
        this.loading = false;
      }
    });
  }
}