import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CreateDocumentInstanceDto } from 'src/DTOs/document/documentInstance/createDocumentInstanceDto';
import { TruckManifestTemplateDataDto } from 'src/models/documents/truckManifest/truckManifestTemplateDataDto';
import { DocumentInstanceService } from 'src/services/components/documents/document-instance.service';
import { OrderAuditLogService } from 'src/services/components/orders/order-audit-log.service';
import { OrderService } from 'src/services/components/orders/order.service';
import { UserService } from 'src/services/shared/user.service';
import { OverlayLoaderComponent } from 'src/app/components/shared/loaders/overlay-loader/overlay-loader.component';

@Component({
  selector: 'app-truck-manifest-generator',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    OverlayLoaderComponent
  ],
  templateUrl: './truck-manifest-generator.component.html',
  styleUrl: './truck-manifest-generator.component.css'
})
export class TruckManifestGeneratorComponent implements OnInit {

  @Input() model!: TruckManifestTemplateDataDto;
  @Input() orderId!: number;

  @Output() cancelled = new EventEmitter<void>();
  @Output() generated = new EventEmitter<void>();

  generating = false;

  constructor(
    private documentInstanceService: DocumentInstanceService,
    private orderAuditLogService: OrderAuditLogService,
    private orderService: OrderService,
    private userService: UserService
  ) { }

  ngOnInit() {
    if (this.model) {
      this.model.shipDate = this.toDateInputString(this.model.shipDate);
      this.model.arrivalDate = this.toDateInputString(this.model.arrivalDate);
    }
  }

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

  addItem() {
    this.model.items.push({
      pickupNumber: '',
      vendor: '',
      quantity: 0,
      description: '',
      wrhsPhone: '',
      address: '',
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

  submit() {
    this.generating = true;

    // Coerce numeric fields — text inputs coerce model values to strings in Angular forms.
    // This runs last, after all change detection, so the serialized JSON always contains numbers.
    this.model.items.forEach(item => {
      item.quantity = Number(item.quantity) || 0;  // decimal in C#
      item.pallets  = Number(item.pallets)  || 0;  // double in C#
      item.weight   = Number(item.weight)   || 0;  // decimal in C#
    });

    const dto: CreateDocumentInstanceDto = {
      documentTemplateId: 1,
      title: `Truck Manifest ${this.model.invoiceNumber}`,
      dataJson: JSON.stringify(this.model),
      userId: this.userService.currentUserValue?.userId!,
      orderId: this.orderId,
      mode: 'truckManifest'
    };

    this.documentInstanceService.create(dto).subscribe({
      next: (instance) => {
        this.generating = false;
        this.documentInstanceService.addInstanceToList(instance);

        const userId = this.userService.currentUserValue?.userId;
        if (userId) {
          this.orderAuditLogService.batchCreate({ logs: [{
            orderId: this.orderId, userId, eventType: 'DocumentGenerated',
            entityLabel: 'Truck Manifest', entityId: instance.documentInstanceId
          }]}).subscribe();
        }

        this.generated.emit();
      },
      error: err => {
        console.error('Truck Manifest generation failed', err);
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
  }

  onFreightRateBlur(event: FocusEvent) {
    const input = event.target as HTMLInputElement;
    const raw = input.value.replace(/[^0-9.]/g, '');
    if (!raw) { this.model.freightRate = ''; input.value = ''; return; }
    const num = parseFloat(raw);
    if (isNaN(num)) { this.model.freightRate = ''; input.value = ''; return; }
    const formatted = '$' + num.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    this.model.freightRate = formatted;
    input.value = formatted;
  }

  onNumericFocus(event: FocusEvent) {
    const input = event.target as HTMLInputElement;
    setTimeout(() => input.select(), 0);
  }
}
