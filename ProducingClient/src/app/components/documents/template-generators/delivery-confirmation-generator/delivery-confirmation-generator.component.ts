import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CreateDocumentInstanceDto } from 'src/DTOs/document/documentInstance/createDocumentInstanceDto';
import { DeliveryConfirmationItemDto, DeliveryConfirmationTemplateDataDto } from 'src/models/documents/deliveryConfirmation/deliveryConfirmationTemplateDataDto';
import { DocumentInstanceService } from 'src/services/components/documents/document-instance.service';
import { OrderAuditLogService } from 'src/services/components/orders/order-audit-log.service';
import { UserService } from 'src/services/shared/user.service';
import { OverlayLoaderComponent } from 'src/app/components/shared/loaders/overlay-loader/overlay-loader.component';

@Component({
  selector: 'app-delivery-confirmation-generator',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    OverlayLoaderComponent
  ],
  templateUrl: './delivery-confirmation-generator.component.html',
  styleUrl: './delivery-confirmation-generator.component.css'
})
export class DeliveryConfirmationGeneratorComponent implements OnInit {

  @Input() model!: DeliveryConfirmationTemplateDataDto;
  @Input() orderId!: number;

  @Output() cancelled = new EventEmitter<void>();
  @Output() generated = new EventEmitter<void>();

  generating = false;

  // Per-item price display strings (prevents Angular from overwriting inputs during typing)
  fobDisplays: string[] = [];
  brkgDisplays: string[] = [];
  frtDisplays: string[] = [];
  delDisplays: string[] = [];

  constructor(
    private documentInstanceService: DocumentInstanceService,
    private orderAuditLogService: OrderAuditLogService,
    private userService: UserService
  ) { }

  ngOnInit() {
    if (this.model.shipDate)
      this.model.shipDate = this.toDateInputString(this.model.shipDate);
    if (this.model.arrivalDate)
      this.model.arrivalDate = this.toDateInputString(this.model.arrivalDate);
    if (this.model.printedDate)
      this.model.printedDate = this.toDateInputString(this.model.printedDate);

    this.fobDisplays  = this.model.items.map(i => this.formatMoney(i.fobPrice, 4));
    this.brkgDisplays = this.model.items.map(i => this.formatMoney(i.brkg, 2));
    this.frtDisplays  = this.model.items.map(i => this.formatMoney(i.freightRate, 2));
    this.delDisplays  = this.model.items.map(i => this.formatMoney(i.delPrice, 2));
  }

  toDateInputString(dateStr: string | null): string {
    if (!dateStr) return '';
    const parts = dateStr.split('/');
    if (parts.length !== 3) return '';
    const [MM, DD, YYYY] = parts;
    return `${YYYY}-${MM.padStart(2, '0')}-${DD.padStart(2, '0')}`;
  }

  formatMoney(value: number | null | undefined, decimals = 4): string {
    if (value == null || value === 0) return '';
    return value.toLocaleString('en-US', { minimumFractionDigits: decimals, maximumFractionDigits: decimals });
  }

  // ======================== FREIGHT RATE (carrier level) ========================

  onFreightRateFocus(event: FocusEvent) {
    const input = event.target as HTMLInputElement;
    input.value = this.model.freightRate.replace(/[$,]/g, '');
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
    if (!raw) { input.value = ''; this.model.freightRate = ''; return; }
    const num = parseFloat(raw);
    const formatted = isNaN(num) ? '' : num.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    input.value = formatted;
    this.model.freightRate = formatted ? `$${formatted}` : '';
  }

  // ======================== ITEM PRICE HANDLERS (generic) ========================

  onPriceFocus(event: FocusEvent, displays: string[], i: number) {
    const input = event.target as HTMLInputElement;
    input.value = displays[i].replace(/,/g, '');
  }

  onPriceInput(event: Event, displays: string[], i: number, item: DeliveryConfirmationItemDto, field: keyof DeliveryConfirmationItemDto, decimals = 4) {
    const input = event.target as HTMLInputElement;
    const raw = input.value.replace(/[^0-9.]/g, '');
    const parts = raw.split('.');
    const intPart = parts[0].replace(/\B(?=(\d{3})+(?!\d))/g, ',');
    const formatted = parts.length > 1 ? `${intPart}.${parts[1].slice(0, decimals)}` : intPart;
    const cursor = input.selectionStart ?? 0;
    input.value = formatted;
    input.setSelectionRange(cursor, cursor);
    displays[i] = formatted;
    (item as any)[field] = parseFloat(raw) || 0;
  }

  onPriceBlur(event: FocusEvent, displays: string[], i: number, item: DeliveryConfirmationItemDto, field: keyof DeliveryConfirmationItemDto, nullable = false, decimals = 4) {
    const input = event.target as HTMLInputElement;
    const raw = input.value.replace(/,/g, '');
    const num = parseFloat(raw);
    if (isNaN(num) || raw === '') {
      displays[i] = '';
      (item as any)[field] = nullable ? null : 0;
      input.value = '';
      return;
    }
    const formatted = num.toLocaleString('en-US', { minimumFractionDigits: decimals, maximumFractionDigits: decimals });
    displays[i] = formatted;
    (item as any)[field] = num;
    input.value = formatted;
  }

  // ======================== ITEMS ========================

  addItem() {
    this.model.items.push({
      pickupNumber: '', vendor: '', quantity: 0, description: '',
      stCountry: '', contract: '', fobPrice: 0,
      brkg: null, freightRate: null, delPrice: null
    });
    this.fobDisplays.push('');
    this.brkgDisplays.push('');
    this.frtDisplays.push('');
    this.delDisplays.push('');
  }

  removeItem(i: number) {
    this.model.items.splice(i, 1);
    this.fobDisplays.splice(i, 1);
    this.brkgDisplays.splice(i, 1);
    this.frtDisplays.splice(i, 1);
    this.delDisplays.splice(i, 1);
  }

  onNumericFocus(event: FocusEvent) {
    const input = event.target as HTMLInputElement;
    if (input.value === '0') input.value = '';
  }

  // ======================== ACTIONS ========================

  cancel() { this.cancelled.emit(); }

  submit() {
    this.generating = true;

    const dto: CreateDocumentInstanceDto = {
      documentTemplateId: 1,
      title: `Delivery Confirmation ${this.model.invoiceNo}`,
      userId: this.userService.currentUserValue?.userId!,
      orderId: this.orderId,
      mode: 'deliveryConfirmation',
      dataJson: JSON.stringify(this.model)
    };

    this.documentInstanceService.create(dto).subscribe({
      next: instance => {
        this.generating = false;
        this.documentInstanceService.addInstanceToList(instance);

        const userId = this.userService.currentUserValue?.userId;
        if (userId) {
          this.orderAuditLogService.batchCreate({ logs: [{
            orderId: this.orderId, userId, eventType: 'DocumentGenerated',
            entityLabel: 'Delivery Confirmation', entityId: instance.documentInstanceId
          }]}).subscribe();
        }

        this.generated.emit();
      },
      error: err => {
        this.generating = false;
        console.error('Error generating Delivery Confirmation', err);
      }
    });
  }
}
