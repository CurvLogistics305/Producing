import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnChanges, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CreateDocumentInstanceDto } from 'src/DTOs/document/documentInstance/createDocumentInstanceDto';
import { InvoiceTemplateDataDto } from 'src/models/documents/invoice/invoiceTemplateDataDto';
import { DocumentInstanceService } from 'src/services/components/documents/document-instance.service';
import { OrderAuditLogService } from 'src/services/components/orders/order-audit-log.service';
import { OrderService } from 'src/services/components/orders/order.service';
import { UserService } from 'src/services/shared/user.service';
import { InlineLoaderComponent } from 'src/app/components/shared/loaders/inline-loader/inline-loader.component';
import { OverlayLoaderComponent } from 'src/app/components/shared/loaders/overlay-loader/overlay-loader.component';
import { UpdateOrderStatusRequestDto } from 'src/DTOs/orders/orderStatusHistory/updateOrderStatusRequestDto';

@Component({
  selector: 'app-invoice-generator',
  standalone: true,
  imports: [FormsModule, CommonModule, InlineLoaderComponent, OverlayLoaderComponent],
  templateUrl: './invoice-generator.component.html',
  styleUrl: './invoice-generator.component.css'
})
export class InvoiceGeneratorComponent implements OnInit, OnChanges {
  @Input() model!: InvoiceTemplateDataDto;
  @Input() orderId!: number;

  @Output() cancelled = new EventEmitter<void>();
  @Output() generated = new EventEmitter<void>();

  loading = true;
  generating = false;
  unitPriceDisplays: string[] = [];

  constructor(
    private orderService: OrderService,
    private documentInstanceService: DocumentInstanceService,
    private orderAuditLogService: OrderAuditLogService,
    private userService: UserService
  ) { }

  ngOnInit() {
    if (this.orderId) {
      this.loadInitialData(this.orderId);
    }
  }

  ngOnChanges() {
    if (this.model) {
      if (!this.model.items) this.model.items = [];
    }
  }

  loadInitialData(orderId: number) {
    this.loading = true;
    this.orderService.getInvoiceData(orderId).subscribe({
      next: data => {
        data.shipDate = this.convertToInputDate(data.shipDate);
        data.arrivalDate = this.convertToInputDate(data.arrivalDate);
        this.model = data;
        this.unitPriceDisplays = this.model.items.map(item => this.formatPrice(item.unitPrice));
        this.updateTotals();
        this.loading = false;
      },
      error: () => {
        this.loading = false;
      }
    });
  }

  private convertToInputDate(dateStr: string | null): string {
    if (!dateStr) return '';
    const d = new Date(dateStr);
    return isNaN(d.getTime()) ? '' : d.toISOString().substring(0, 10);
  }

  addItem() {
    this.model.items.push({
      refNumber: '',
      quantity: 0,
      description: '',
      stCountry: '',
      label: '',
      contract: '',
      unitPrice: 0,
      extension: 0
    });
    this.unitPriceDisplays.push('');
  }

  removeItem(i: number) {
    this.model.items.splice(i, 1);
    this.unitPriceDisplays.splice(i, 1);
    this.updateTotals();
  }

  updateTotals() {
    this.model.items.forEach(item => {
      item.extension = (item.quantity ?? 0) * (item.unitPrice ?? 0);
    });

    let total = this.model.items.reduce((sum, item) => sum + (item.extension ?? 0), 0);

    this.model.totalDue = total;
  }

  cancel() {
    this.cancelled.emit();
  }

  submit() {
    this.generating = true;
    this.updateTotals();

    // Coerce numeric fields — text inputs coerce model values to strings in Angular forms.
    // This runs last, after all change detection, so the serialized JSON always contains numbers.
    this.model.items.forEach(item => {
      item.quantity  = Number(item.quantity)  || 0;
      item.unitPrice = Number(item.unitPrice) || 0;
      item.extension = Number(item.extension) || 0;
    });
    this.model.totalDue = Number(this.model.totalDue) || 0;

    const dto: CreateDocumentInstanceDto = {
      title: `Invoice ${this.model.invoiceNumber ?? ''}`,
      dataJson: JSON.stringify(this.model),
      userId: this.userService.currentUserValue?.userId!,
      documentTemplateId: 1,
      mode: 'invoice',
      orderId: this.orderId ?? null
    };

    this.documentInstanceService.create(dto).subscribe({
      next: createdInstance => {
        this.documentInstanceService.addInstanceToList(createdInstance);

        const userId = this.userService.currentUserValue?.userId;
        if (userId) {
          this.orderAuditLogService.batchCreate({ logs: [{
            orderId: this.orderId, userId, eventType: 'DocumentGenerated',
            entityLabel: 'Invoice', entityId: createdInstance.documentInstanceId
          }]}).subscribe();
        }

        const statusDto: UpdateOrderStatusRequestDto = {
          newStatusId: 4,
          updatedByUserId: this.userService.currentUserValue?.userId!,
          comment: 'Invoice Generated'
        };
        this.orderService.updateOrderStatus(this.orderId, statusDto).subscribe({
          next: () => { this.generating = false; this.generated.emit(); },
          error: () => { this.generating = false; this.generated.emit(); }
        });
      },
      error: err => {
        console.error('Invoice generation failed', err);
        this.generating = false;
      }
    });
  }

  // ===== Freight Rate handlers =====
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
    this.updateTotals();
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
    const formatted = '$' + num.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    this.model.freightRate = formatted;
    input.value = formatted;
    this.updateTotals();
  }

  // ===== Unit Price helpers =====
  private formatPrice(value: number): string {
    if (!value) return '';
    return value.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 4 });
  }

  onUnitPriceFocus(event: FocusEvent, item: any, i: number) {
    const raw = String(item.unitPrice || '').replace(/[^0-9.]/g, '');
    this.unitPriceDisplays[i] = raw === '0' ? '' : raw;
    const input = event.target as HTMLInputElement;
    setTimeout(() => input.select(), 0);
  }

  onUnitPriceInput(event: Event, item: any, i: number) {
    const input = event.target as HTMLInputElement;
    const cursorPos = input.selectionStart ?? 0;

    const raw = input.value.replace(/[^0-9.]/g, '');
    const parts = raw.split('.');
    const intPart = parts[0].replace(/\B(?=(\d{3})+(?!\d))/g, ',');
    const formatted = parts.length > 1 ? intPart + '.' + parts[1] : intPart;

    // How many commas existed before cursor vs how many will be in the formatted string
    const commasBefore = (input.value.slice(0, cursorPos).match(/,/g) || []).length;
    const commasAfter = (formatted.slice(0, cursorPos).match(/,/g) || []).length;
    const newCursor = cursorPos + (commasAfter - commasBefore);

    this.unitPriceDisplays[i] = formatted;
    item.unitPrice = parseFloat(raw) || 0;
    this.updateTotals();

    // Restore cursor after Angular re-renders the input value
    setTimeout(() => input.setSelectionRange(newCursor, newCursor), 0);
  }

  onUnitPriceBlur(event: FocusEvent, item: any, i: number) {
    this.unitPriceDisplays[i] = this.formatPrice(item.unitPrice);
    this.updateTotals();
  }

  onNumericFocus(event: FocusEvent) {
    const input = event.target as HTMLInputElement;
    setTimeout(() => input.select(), 0);
  }
}
