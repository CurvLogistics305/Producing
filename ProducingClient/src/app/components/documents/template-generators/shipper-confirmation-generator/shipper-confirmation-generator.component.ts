import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CreateShipperConfirmationsRequestDto } from 'src/models/documents/shipperConfirmation/createShipperConfirmationsRequestDto';
import { ShipperConfirmationTemplateDataDto } from 'src/models/documents/shipperConfirmation/shipperConfirmationTemplateDataDto';
import { DocumentInstanceService } from 'src/services/components/documents/document-instance.service';
import { OrderAuditLogService } from 'src/services/components/orders/order-audit-log.service';
import { UserService } from 'src/services/shared/user.service';
import { OverlayLoaderComponent } from 'src/app/components/shared/loaders/overlay-loader/overlay-loader.component';

@Component({
  selector: 'app-shipper-confirmation-generator',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    OverlayLoaderComponent
  ],
  templateUrl: './shipper-confirmation-generator.component.html',
  styleUrl: './shipper-confirmation-generator.component.css'
})
export class ShipperConfirmationGeneratorComponent implements OnInit {

  @Input() models: ShipperConfirmationTemplateDataDto[] = [];
  @Input() orderId!: number;

  @Output() cancelled = new EventEmitter<void>();
  @Output() generated = new EventEmitter<void>();

  generating = false;
  collapsed: boolean[] = [];
  priceDisplays: string[][] = [];

  constructor(
    private documentInstanceService: DocumentInstanceService,
    private orderAuditLogService: OrderAuditLogService,
    private userService: UserService
  ) { }

  ngOnInit() {
    this.models.forEach(model => {
      model.shipDate = this.toDateInputString(model.shipDate);
      model.arrivalDate = this.toDateInputString(model.arrivalDate);
      this.updateTotalsForModel(model);
    });

    this.collapsed = this.models.map(() => false);
    this.priceDisplays = this.models.map(m => m.items.map(item => this.formatPrice(item.price)));
  }

  toggleVendor(index: number) {
    this.collapsed[index] = !this.collapsed[index];
  }

  // =========================
  // DATE HELPERS
  // =========================
  private toDateInputString(dateStr: string | null | undefined): string {
    if (!dateStr) return '';

    const parts = dateStr.split('/');
    if (parts.length === 3) {
      const [MM, DD, YY] = parts;
      const YYYY = YY.length === 2 ? `20${YY}` : YY;
      return `${YYYY}-${MM.padStart(2, '0')}-${DD.padStart(2, '0')}`;
    }

    const d = new Date(dateStr);
    return isNaN(d.getTime()) ? '' : d.toISOString().substring(0, 10);
  }

  // =========================
  // ITEM MANAGEMENT (PER MODEL)
  // =========================
  addItem(modelIndex: number) {
    this.models[modelIndex].items.push({
      pickupNumber: '',
      quantity: 0,
      description: '',
      label: '',
      problem: '',
      contract: '',
      price: 0,
      brkg: null,
      extension: 0
    });
    this.priceDisplays[modelIndex].push('');
  }

  removeItem(modelIndex: number, itemIndex: number) {
    this.models[modelIndex].items.splice(itemIndex, 1);
    this.priceDisplays[modelIndex].splice(itemIndex, 1);
    this.updateTotals(modelIndex);
  }

  // =========================
  // TOTALS
  // =========================
  updateTotals(modelIndex: number) {
    const model = this.models[modelIndex];
    this.updateTotalsForModel(model);
  }

  private updateTotalsForModel(model: ShipperConfirmationTemplateDataDto) {
    model.items.forEach(item => {
      item.extension = (item.quantity || 0) * (item.price || 0);
    });

    model.totalAmount = model.items.reduce(
      (sum, x) => sum + (x.extension || 0),
      0
    );
  }

  // =========================
  // PRICE HELPERS
  // =========================
  private formatPrice(value: number): string {
    if (!value) return '';
    return value.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 4 });
  }

  onPriceFocus(event: FocusEvent, item: any, mi: number, i: number) {
    const raw = String(item.price || '').replace(/[^0-9.]/g, '');
    this.priceDisplays[mi][i] = raw === '0' ? '' : raw;
    const input = event.target as HTMLInputElement;
    setTimeout(() => input.select(), 0);
  }

  onPriceInput(event: Event, item: any, mi: number, i: number) {
    const input = event.target as HTMLInputElement;
    const cursorPos = input.selectionStart ?? 0;
    const raw = input.value.replace(/[^0-9.]/g, '');
    const parts = raw.split('.');
    const intPart = parts[0].replace(/\B(?=(\d{3})+(?!\d))/g, ',');
    const formatted = parts.length > 1 ? intPart + '.' + parts[1] : intPart;
    const commasBefore = (input.value.slice(0, cursorPos).match(/,/g) || []).length;
    const commasAfter = (formatted.slice(0, cursorPos).match(/,/g) || []).length;
    const newCursor = cursorPos + (commasAfter - commasBefore);
    this.priceDisplays[mi][i] = formatted;
    item.price = parseFloat(raw) || 0;
    this.updateTotals(mi);
    setTimeout(() => input.setSelectionRange(newCursor, newCursor), 0);
  }

  onPriceBlur(event: FocusEvent, item: any, mi: number, i: number) {
    this.priceDisplays[mi][i] = this.formatPrice(item.price);
    this.updateTotals(mi);
  }

  onNumericFocus(event: FocusEvent) {
    const input = event.target as HTMLInputElement;
    setTimeout(() => input.select(), 0);
  }

  // =========================
  // ACTIONS
  // =========================
  cancel() {
    this.cancelled.emit();
  }

  submit() {
    this.generating = true;
    this.models.forEach(m => this.updateTotalsForModel(m));

    const dto: CreateShipperConfirmationsRequestDto = {
      orderId: this.orderId,
      titlePrefix: `Shipper Confirmation ${this.models[0]?.invoiceNumber ?? ''}`,
      userId: this.userService.currentUserValue?.userId!,
      models: this.models
    };

    this.documentInstanceService.createShipperConfirmations(dto).subscribe({
      next: (ids) => {
        this.generating = false;
        console.log(`${ids.length} shipper confirmations created`);

        const userId = this.userService.currentUserValue?.userId;
        if (userId && ids.length) {
          this.orderAuditLogService.batchCreate({ logs: [{
            orderId: this.orderId, userId, eventType: 'DocumentGenerated',
            entityLabel: 'Shipper Confirmation', entityId: ids[0]
          }]}).subscribe();
        }

        this.documentInstanceService.invalidateCache();
        this.generated.emit();
      },
      error: err => {
        this.generating = false;
        console.error('Error generating shipper confirmations:', err);
      }
    });
  }
}
