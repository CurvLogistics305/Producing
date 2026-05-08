import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { BillOfLadingTemplateDataDto } from 'src/models/documents/billOfLading/billOfLadingTemplateDataDto';
import { DocumentInstanceService } from 'src/services/components/documents/document-instance.service';
import { OrderAuditLogService } from 'src/services/components/orders/order-audit-log.service';
import { OrderService } from 'src/services/components/orders/order.service';
import { UserService } from 'src/services/shared/user.service';
import { InlineLoaderComponent } from 'src/app/components/shared/loaders/inline-loader/inline-loader.component';
import { OverlayLoaderComponent } from 'src/app/components/shared/loaders/overlay-loader/overlay-loader.component';
import { UpdateOrderStatusRequestDto } from 'src/DTOs/orders/orderStatusHistory/updateOrderStatusRequestDto';

@Component({
  selector: 'app-bol-generator',
  standalone: true,
  imports: [FormsModule, CommonModule, InlineLoaderComponent, OverlayLoaderComponent],
  templateUrl: './bol-generator.component.html',
  styleUrl: './bol-generator.component.css'
})
export class BolGeneratorComponent implements OnInit {
  @Input() model!: BillOfLadingTemplateDataDto;
  @Input() orderId!: number;

  @Output() cancelled = new EventEmitter<void>();
  @Output() generated = new EventEmitter<void>();

  loading = true;
  generating = false;

  constructor(
    private documentInstanceService: DocumentInstanceService,
    private orderAuditLogService: OrderAuditLogService,
    private orderService: OrderService,
    private userService: UserService
  ) { }

  ngOnInit() {
    if (this.orderId) {
      this.loadInitialData(this.orderId);
    }
  }

  loadInitialData(orderId: number) {
    this.loading = true;
    this.orderService
      .getBolData(orderId)
      .subscribe({
        next: data => {
          data.shipDate = this.toDateInputString(data.shipDate);
          data.arrivalDate = this.toDateInputString(data.arrivalDate);
          this.model = data;
          this.loading = false;
        },
        error: () => {
          this.loading = false;
        }
      });
  }

  toDateInputString(dateStr: string | null): string {
    if (!dateStr) return '';

    const parts = dateStr.split('/');
    if (parts.length !== 3) return '';

    const [MM, DD, YYYY] = parts;
    return `${YYYY}-${MM.padStart(2, '0')}-${DD.padStart(2, '0')}`;
  }

  addItem() {
    this.model.items.push({
      qty: 0,
      description: '',
      uom: '',
      stCountry: '',
      label: '',
      pickupNumber: '',
      pallets: 0,
      weight: 0
    });
  }

  removeItem(i: number) {
    this.model.items.splice(i, 1);
  }

  cancel() {
    this.cancelled.emit();
  }

  calculateTotals() {
    // Optional: compute total pallets/weight here if needed for footer
  }

  submit() {
    this.generating = true;

    // Coerce numeric fields — text inputs coerce model values to strings in Angular forms.
    // This runs last, after all change detection, so the serialized JSON always contains numbers.
    this.model.items.forEach(item => {
      item.qty     = Number(item.qty)     || 0;
      item.pallets = Number(item.pallets) || 0;
      item.weight  = Number(item.weight)  || 0;
    });

    const dto = {
      title: `Bill of Lading ${this.model.invoiceNo}`,
      dataJson: JSON.stringify(this.model),
      userId: this.userService.currentUserValue?.userId!,
      orderId: this.orderId,
      mode: 'bol',
      documentTemplateId: 1
    };

    this.documentInstanceService.create(dto).subscribe({
      next: (createdInstance) => {
        this.documentInstanceService.addInstanceToList(createdInstance);

        const userId = this.userService.currentUserValue?.userId;
        if (userId) {
          this.orderAuditLogService.batchCreate({ logs: [{
            orderId: this.orderId, userId, eventType: 'DocumentGenerated',
            entityLabel: 'Bill of Lading', entityId: createdInstance.documentInstanceId
          }]}).subscribe();
        }

        const statusDto: UpdateOrderStatusRequestDto = {
          newStatusId: 3,
          updatedByUserId: this.userService.currentUserValue?.userId!,
          comment: 'Bill of Lading Generated'
        };
        this.orderService.updateOrderStatus(this.orderId, statusDto).subscribe({
          next: () => { this.generating = false; this.generated.emit(); },
          error: () => { this.generating = false; this.generated.emit(); }
        });
      },
      error: err => {
        console.error('BOL generation failed', err);
        this.generating = false;
      },
    });
  }

  onFreightRateFocus(event: FocusEvent) {
    const input = event.target as HTMLInputElement;
    const raw = input.value.replace(/[^0-9.]/g, '');
    input.value = raw;
    setTimeout(() => input.select(), 0);
  }

  onFreightRateInput(event: Event) {
    const input = event.target as HTMLInputElement;
    const cursor = input.selectionStart ?? 0;
    const raw = input.value.replace(/[^0-9.]/g, '');
    const parts = raw.split('.');
    const intPart = parts[0].replace(/\B(?=(\d{3})+(?!\d))/g, ',');
    const formatted = parts.length > 1 ? intPart + '.' + parts[1] : intPart;
    input.value = formatted;
    const diff = formatted.length - input.value.length;
    input.setSelectionRange(cursor + diff, cursor + diff);
    this.model.freightRate = formatted ? '$' + formatted : '';
  }

  onFreightRateBlur(event: FocusEvent) {
    const input = event.target as HTMLInputElement;
    const raw = input.value.replace(/[^0-9.]/g, '');
    if (!raw) {
      this.model.freightRate = '';
      input.value = '';
      return;
    }
    const num = parseFloat(raw);
    if (isNaN(num)) {
      this.model.freightRate = '';
      input.value = '';
      return;
    }
    const formatted = '$' + num.toLocaleString('en-US', {
      minimumFractionDigits: 2,
      maximumFractionDigits: 2
    });
    this.model.freightRate = formatted;
    input.value = formatted;
  }

  onNumericFocus(event: FocusEvent) {
    const input = event.target as HTMLInputElement;
    setTimeout(() => input.select(), 0);
  }
}
