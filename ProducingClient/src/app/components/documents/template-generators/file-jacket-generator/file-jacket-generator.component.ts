import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CreateDocumentInstanceDto } from 'src/DTOs/document/documentInstance/createDocumentInstanceDto';
import { FileJacketTemplateDataDto } from 'src/models/documents/fileJacket/fileJacketTemplateDataDto';
import { DocumentInstanceService } from 'src/services/components/documents/document-instance.service';
import { OrderAuditLogService } from 'src/services/components/orders/order-audit-log.service';
import { UserService } from 'src/services/shared/user.service';
import { OverlayLoaderComponent } from 'src/app/components/shared/loaders/overlay-loader/overlay-loader.component';

@Component({
  selector: 'app-file-jacket-generator',
  standalone: true,
  imports: [CommonModule, FormsModule, OverlayLoaderComponent],
  templateUrl: './file-jacket-generator.component.html',
  styleUrl: './file-jacket-generator.component.css'
})
export class FileJacketGeneratorComponent implements OnInit {

  @Input() model!: FileJacketTemplateDataDto;
  @Input() orderId!: number;

  @Output() cancelled = new EventEmitter<void>();
  @Output() generated = new EventEmitter<void>();

  generating = false;

  constructor(
    private documentInstanceService: DocumentInstanceService,
    private orderAuditLogService: OrderAuditLogService,
    private userService: UserService
  ) { }

  ngOnInit() {
    this.model.shipDate = this.toDateInput(this.model.shipDate);
    this.model.workOrderAdjDate = this.toDateInput(this.model.workOrderAdjDate);
    this.model.printedDate = this.toDateInput(this.model.printedDate);

    if (this.model.soldToAddress)
      this.model.soldToAddress = this.model.soldToAddress.replace(/\r\n/g, '\n');
    if (this.model.shipToAddress)
      this.model.shipToAddress = this.model.shipToAddress.replace(/\r\n/g, '\n');

    this.model.vendorGroups.forEach((group, gi) => {
      group.items.forEach((item, ii) => {
        // Format cost/price on load, then compute totals
        const cost  = parseFloat((item.cost  || '').replace(/,/g, '')) || 0;
        const price = parseFloat((item.price || '').replace(/,/g, '')) || 0;
        item.cost  = cost  ? cost.toLocaleString('en-US',  { minimumFractionDigits: 4, maximumFractionDigits: 4 }) : '';
        item.price = price ? price.toLocaleString('en-US', { minimumFractionDigits: 4, maximumFractionDigits: 4 }) : '';
        this.recalculate(gi, ii);
      });
    });
  }

  private toDateInput(val: string | null | undefined): string {
    if (!val) return '';
    const d = new Date(val);
    if (isNaN(d.getTime())) return '';
    return d.toISOString().substring(0, 10);
  }

  // ======================== FREIGHT RATE HANDLERS ========================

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

  // ======================== ITEM COST / PRICE INPUT + BLUR ========================
  // Live comma formatting while typing; 4-decimal normalisation on blur only.

  onCostInput(event: Event, groupIndex: number, itemIndex: number) {
    const input = event.target as HTMLInputElement;
    const cursorPos = input.selectionStart ?? input.value.length;
    const charsBeforeCursor = input.value.slice(0, cursorPos).replace(/,/g, '').length;

    const raw = input.value.replace(/[^0-9.]/g, '');
    const parts = raw.split('.');
    const intPart = parts[0].replace(/\B(?=(\d{3})+(?!\d))/g, ',');
    const formatted = parts.length > 1 ? `${intPart}.${parts[1]}` : intPart;

    input.value = formatted;
    this.model.vendorGroups[groupIndex].items[itemIndex].cost = formatted;
    input.setSelectionRange(
      this.restoreCursor(formatted, charsBeforeCursor),
      this.restoreCursor(formatted, charsBeforeCursor)
    );
    this.recalculate(groupIndex, itemIndex);
  }

  onPriceInput(event: Event, groupIndex: number, itemIndex: number) {
    const input = event.target as HTMLInputElement;
    const cursorPos = input.selectionStart ?? input.value.length;
    const charsBeforeCursor = input.value.slice(0, cursorPos).replace(/,/g, '').length;

    const raw = input.value.replace(/[^0-9.]/g, '');
    const parts = raw.split('.');
    const intPart = parts[0].replace(/\B(?=(\d{3})+(?!\d))/g, ',');
    const formatted = parts.length > 1 ? `${intPart}.${parts[1]}` : intPart;

    input.value = formatted;
    this.model.vendorGroups[groupIndex].items[itemIndex].price = formatted;
    input.setSelectionRange(
      this.restoreCursor(formatted, charsBeforeCursor),
      this.restoreCursor(formatted, charsBeforeCursor)
    );
    this.recalculate(groupIndex, itemIndex);
  }

  /** Finds the cursor position in `formatted` after `charsBeforeCursor` non-comma characters. */
  private restoreCursor(formatted: string, charsBeforeCursor: number): number {
    let count = 0;
    for (let i = 0; i < formatted.length; i++) {
      if (formatted[i] !== ',') count++;
      if (count === charsBeforeCursor) return i + 1;
    }
    return formatted.length;
  }

  onCostBlur(groupIndex: number, itemIndex: number) {
    const item = this.model.vendorGroups[groupIndex].items[itemIndex];
    const cost = parseFloat((item.cost || '').replace(/,/g, '')) || 0;
    item.cost = cost ? cost.toLocaleString('en-US', { minimumFractionDigits: 4, maximumFractionDigits: 4 }) : '';
    this.recalculate(groupIndex, itemIndex);
  }

  onPriceBlur(groupIndex: number, itemIndex: number) {
    const item = this.model.vendorGroups[groupIndex].items[itemIndex];
    const price = parseFloat((item.price || '').replace(/,/g, '')) || 0;
    item.price = price ? price.toLocaleString('en-US', { minimumFractionDigits: 4, maximumFractionDigits: 4 }) : '';
    this.recalculate(groupIndex, itemIndex);
  }

  // ======================== ITEMS ========================

  addItem(groupIndex: number = 0) {
    const group = this.model.vendorGroups[groupIndex];
    if (!group) return;
    group.items.push({
      pickupNumber: '', quantity: 0, description: '',
      rpt: '', cost: '', price: '', bkg: '', inv: '',
      percentPB: '', contract: '',
      totalCost: '', totalSaleBkg: '', netProfit: ''
    });
  }

  removeItem(groupIndex: number, itemIndex: number) {
    this.model.vendorGroups[groupIndex].items.splice(itemIndex, 1);
    this.recalculateGroupTotals(groupIndex);
  }

  // Computes item row totals + updates group subtotals.
  // Does NOT reformat cost/price — that only happens on blur.
  recalculate(groupIndex: number, itemIndex: number) {
    const item = this.model.vendorGroups[groupIndex].items[itemIndex];
    const qty   = Number(item.quantity) || 0;
    const cost  = parseFloat((item.cost  || '').replace(/,/g, '')) || 0;
    const price = parseFloat((item.price || '').replace(/,/g, '')) || 0;

    const totalCost = qty * cost;
    const totalSale = qty * price;

    item.totalCost    = totalCost ? totalCost.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '';
    item.totalSaleBkg = totalSale ? totalSale.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '';

    this.recalculateGroupTotals(groupIndex);
  }

  recalculateGroupTotals(groupIndex: number) {
    const group = this.model.vendorGroups[groupIndex];
    let totalCost = 0, totalSale = 0, totalProfit = 0;
    group.items.forEach(item => {
      totalCost   += parseFloat((item.totalCost    || '').replace(/,/g, ''))  || 0;
      totalSale   += parseFloat((item.totalSaleBkg || '').replace(/,/g, ''))  || 0;
      totalProfit += parseFloat((item.netProfit    || '').replace(/[$,]/g, '')) || 0;
    });
    group.totalCost    = totalCost   ? totalCost.toLocaleString('en-US',   { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '0.00';
    group.totalSaleBkg = totalSale   ? totalSale.toLocaleString('en-US',   { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '0.00';
    group.netProfit    = totalProfit ? totalProfit.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 }) : '0.00';
  }

  // ======================== ACTIONS ========================

  cancel() { this.cancelled.emit(); }

  submit() {
    this.generating = true;
    const dto: CreateDocumentInstanceDto = {
      documentTemplateId: 1,
      title: `File Jacket ${this.model.invoiceNumber}`,
      userId: this.userService.currentUserValue?.userId!,
      orderId: this.orderId,
      mode: 'fileJacket',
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
            entityLabel: 'File Jacket', entityId: instance.documentInstanceId
          }]}).subscribe();
        }

        this.generated.emit();
      },
      error: err => {
        this.generating = false;
        console.error('Error generating File Jacket', err);
      }
    });
  }
}
