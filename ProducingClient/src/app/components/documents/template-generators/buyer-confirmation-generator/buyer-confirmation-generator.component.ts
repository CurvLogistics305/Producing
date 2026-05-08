import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CreateDocumentInstanceDto } from 'src/DTOs/document/documentInstance/createDocumentInstanceDto';
import { BuyerConfirmationTemplateDataDto } from 'src/models/documents/buyerConfirmation/buyerConfirmationTemplateDataDto';
import { DocumentInstanceService } from 'src/services/components/documents/document-instance.service';
import { OrderAuditLogService } from 'src/services/components/orders/order-audit-log.service';
import { OrderService } from 'src/services/components/orders/order.service';
import { UserService } from 'src/services/shared/user.service';
import { InlineLoaderComponent } from 'src/app/components/shared/loaders/inline-loader/inline-loader.component';
import { OverlayLoaderComponent } from 'src/app/components/shared/loaders/overlay-loader/overlay-loader.component';

@Component({
  selector: 'app-buyer-confirmation-generator',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    InlineLoaderComponent,
    OverlayLoaderComponent
  ],
  templateUrl: './buyer-confirmation-generator.component.html',
  styleUrl: './buyer-confirmation-generator.component.css'
})
export class BuyerConfirmationGeneratorComponent implements OnInit {

  @Input() model!: BuyerConfirmationTemplateDataDto;
  @Input() orderId!: number;

  @Output() cancelled = new EventEmitter<void>();
  @Output() generated = new EventEmitter<void>();

  loading = true;
  generating = false;

  // Price display strings — prevents Angular from overwriting input while typing
  priceDisplays: string[] = [];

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
      .getBuyerConfirmationData(orderId)
      .subscribe({
        next: data => {
          data.shipDate = this.toDateInputString(data.shipDate);
          data.arrivalDate = this.toDateInputString(data.arrivalDate);
          this.model = data;
          this.priceDisplays = this.model.items.map(item => this.formatPrice(item.price));
          this.loading = false;
        },
        error: err => {
          console.error('Failed to load buyer confirmation data:', err);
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

  // ======================== FREIGHT RATE HANDLERS ========================

  onFreightRateFocus(event: FocusEvent) {
    const input = event.target as HTMLInputElement;
    const raw = this.model.freightRate.replace(/[$,]/g, '');
    input.value = raw;
  }

  onFreightRateInput(event: Event) {
    const input = event.target as HTMLInputElement;
    const raw = input.value.replace(/[^0-9.]/g, '');
    const parts = raw.split('.');
    const intPart = parts[0].replace(/\B(?=(\d{3})+(?!\d))/g, ',');
    const formatted = parts.length > 1 ? `${intPart}.${parts[1].slice(0, 2)}` : intPart;
    const cursor = input.selectionStart ?? 0;
    input.value = formatted;
    input.setSelectionRange(cursor, cursor);
    this.model.freightRate = formatted ? `$${formatted}` : '';
  }

  onFreightRateBlur(event: FocusEvent) {
    const input = event.target as HTMLInputElement;
    const raw = input.value.replace(/[^0-9.]/g, '');
    if (!raw) {
      input.value = '';
      this.model.freightRate = '';
      return;
    }
    const num = parseFloat(raw);
    const formatted = isNaN(num) ? '' : num.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    input.value = formatted;
    this.model.freightRate = formatted ? `$${formatted}` : '';
  }

  // ======================== PRICE HANDLERS ========================

  formatPrice(value: number): string {
    if (value === 0 || value == null) return '';
    return value.toLocaleString('en-US', { minimumFractionDigits: 4, maximumFractionDigits: 4 });
  }

  onPriceFocus(event: FocusEvent, i: number) {
    const input = event.target as HTMLInputElement;
    const raw = this.priceDisplays[i].replace(/,/g, '');
    input.value = raw;
  }

  onPriceInput(event: Event, item: any, i: number) {
    const input = event.target as HTMLInputElement;
    const raw = input.value.replace(/[^0-9.]/g, '');
    const parts = raw.split('.');
    const intPart = parts[0].replace(/\B(?=(\d{3})+(?!\d))/g, ',');
    const formatted = parts.length > 1 ? `${intPart}.${parts[1].slice(0, 4)}` : intPart;
    const cursor = input.selectionStart ?? 0;
    input.value = formatted;
    input.setSelectionRange(cursor, cursor);
    this.priceDisplays[i] = formatted;
    item.price = parseFloat(raw) || 0;
  }

  onPriceBlur(event: FocusEvent, item: any, i: number) {
    const input = event.target as HTMLInputElement;
    const raw = input.value.replace(/,/g, '');
    const num = parseFloat(raw);
    if (isNaN(num)) {
      this.priceDisplays[i] = '';
      item.price = 0;
      input.value = '';
      return;
    }
    const formatted = num.toLocaleString('en-US', { minimumFractionDigits: 4, maximumFractionDigits: 4 });
    this.priceDisplays[i] = formatted;
    item.price = num;
    input.value = formatted;
  }

  // ======================== ITEMS ========================

  addItem() {
    this.model.items.push({
      pickupNumber: '',
      vendor: '',
      quantity: 0,
      description: '',
      stCountry: '',
      label: '',
      contract: '',
      price: 0,
      brkg: ''
    });
    this.priceDisplays.push('');
  }

  removeItem(i: number) {
    this.model.items.splice(i, 1);
    this.priceDisplays.splice(i, 1);
  }

  onNumericFocus(event: FocusEvent) {
    const input = event.target as HTMLInputElement;
    if (input.value === '0') input.value = '';
  }

  // ======================== ACTIONS ========================

  cancel() {
    this.cancelled.emit();
  }

  submit() {
    this.generating = true;

    const dto: CreateDocumentInstanceDto = {
      documentTemplateId: 1,
      title: `Buyer Confirmation ${this.model.invoiceNumber}`,
      dataJson: JSON.stringify(this.model),
      userId: this.userService.currentUserValue?.userId!,
      orderId: this.orderId,
      mode: 'buyerConfirmation'
    };

    this.documentInstanceService.create(dto).subscribe({
      next: created => {
        this.generating = false;
        this.documentInstanceService.addInstanceToList(created);

        const userId = this.userService.currentUserValue?.userId;
        if (userId) {
          this.orderAuditLogService.batchCreate({ logs: [{
            orderId: this.orderId, userId, eventType: 'DocumentGenerated',
            entityLabel: 'Buyer Confirmation', entityId: created.documentInstanceId
          }]}).subscribe();
        }

        this.generated.emit();
      },
      error: err => {
        console.error('Buyer Confirmation generation failed:', err);
        this.generating = false;
      }
    });
  }
}
