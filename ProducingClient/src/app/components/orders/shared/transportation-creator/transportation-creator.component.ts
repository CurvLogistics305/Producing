import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormGroup, FormBuilder, Validators, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { CreateTransportationDto } from 'src/DTOs/shipments/transportation/createTransportationDto';

@Component({
  selector: 'app-transportation-creator',
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatCheckboxModule,
    MatButtonModule
  ],
  templateUrl: './transportation-creator.component.html',
  styleUrl: './transportation-creator.component.css',
  standalone: true
})
export class TransportationCreatorComponent implements OnInit {
  @Input() initialValue: CreateTransportationDto | null = null;
  // @Input() carrierId!: number;
  @Input() carrierId: number | null = null;
  @Input() carrierName: string | null | undefined = null;
  @Input() carrierEmail: string | null | undefined = null;

  @Output() save = new EventEmitter<CreateTransportationDto>();
  @Output() cancel = new EventEmitter<void>();

  form!: FormGroup;

  validationErrors: string[] = [];

  freightCostDisplay = '';
  freightPriceDisplay = '';

  constructor(private fb: FormBuilder) { }

  ngOnInit() {
    this.form = this.fb.group({
      transportCode: [this.initialValue?.transportCode ?? ''],

      carrierId: [this.carrierId],
      carrierEmail: [this.carrierEmail],

      freightUOM: [this.initialValue?.freightUOM ?? 'Flat', Validators.required],
      freightCost: [this.initialValue?.freightCost ?? 0, Validators.required],
      freightPrice: [this.initialValue?.freightPrice ?? 0, Validators.required],
      freightBilling: [this.initialValue?.freightBilling ?? 'FOB', Validators.required],

      vehicleNumber: [this.initialValue?.vehicleNumber ?? ''],
      trailerNumber: [this.initialValue?.trailerNumber ?? ''],
      invoiceNumber: [this.initialValue?.invoiceNumber ?? ''],

      accountingHold: [this.initialValue?.accountingHold ?? false],
      hideCarrier: [this.initialValue?.hideCarrier ?? false],

      carrierName: [this.carrierName],
      freightMethod: [this.initialValue?.freightMethod ?? 'Truck'],
      recorderNumber: [this.initialValue?.recorderNumber ?? ''],
      temperature: [this.initialValue?.temperature ?? '']
    });

    this.freightCostDisplay = this.formatCurrency(this.initialValue?.freightCost ?? 0);
    this.freightPriceDisplay = this.formatCurrency(this.initialValue?.freightPrice ?? 0);
  }

  private validate(): string[] {
    const errors: string[] = [];
    const v = this.form.value;

    if (!v.freightBilling?.trim()) {
      errors.push("Freight Billing is required.");
    }

    if (!v.freightUOM?.trim()) {
      errors.push("Freight UOM is required.");
    }

    if (v.freightCost < 0) {
      errors.push("Freight Cost cannot be negative.");
    }

    if (v.freightPrice < 0) {
      errors.push("Freight Price cannot be negative.");
    }

    return errors;
  }

  onSave() {
    this.validationErrors = [];

    this.form.patchValue({
      freightCost: this.form.value.freightCost ?? 0,
      freightPrice: this.form.value.freightPrice ?? 0
    }, { emitEvent: false });

    const errors = this.validate();

    if (errors.length) {
      this.validationErrors = errors;
      this.form.markAllAsTouched();
      return;
    }

    const raw = this.form.value;

    const dto: CreateTransportationDto = {
      transportCode: raw.transportCode?.trim() || undefined,

      carrierId: raw.carrierId ?? null,
      carrierEmail: raw.carrierEmail ?? '',

      freightUOM: raw.freightUOM.trim(),
      freightCost: raw.freightCost ?? 0,
      freightPrice: raw.freightPrice ?? 0,
      freightBilling: raw.freightBilling,

      vehicleNumber: raw.vehicleNumber ?? '',
      trailerNumber: raw.trailerNumber ?? '',
      invoiceNumber: raw.invoiceNumber ?? '',

      accountingHold: raw.accountingHold ?? false,
      hideCarrier: raw.hideCarrier ?? false,

      carrierName: raw.carrierName?.trim() ?? '',
      freightMethod: raw.freightMethod?.trim() ?? '',
      recorderNumber: raw.recorderNumber ?? '',
      temperature: raw.temperature ?? null
    };

    this.save.emit(dto);
  }

  onCancel() {
    this.cancel.emit();
  }

  // Currency display formatting for Freight Cost and Freight Price
  onFreightCostInput(event: Event): void {
    const { display, parsed } = this.parseCurrencyInput(event);
    this.freightCostDisplay = display;
    this.form.patchValue({ freightCost: parsed }, { emitEvent: false });
  }

  onFreightCostBlur(event: Event): void {
    if (this.form.value.freightCost == null) {
      this.form.patchValue({ freightCost: 0 }, { emitEvent: false });
    }

    this.freightCostDisplay = this.formatCurrency(this.form.value.freightCost);
    (event.target as HTMLInputElement).value = this.freightCostDisplay;
  }

  onFreightPriceInput(event: Event): void {
    const { display, parsed } = this.parseCurrencyInput(event);
    this.freightPriceDisplay = display;
    this.form.patchValue({ freightPrice: parsed }, { emitEvent: false });
  }

  onFreightPriceBlur(event: Event): void {
    if (this.form.value.freightPrice == null) {
      this.form.patchValue({ freightPrice: 0 }, { emitEvent: false });
    }

    this.freightPriceDisplay = this.formatCurrency(this.form.value.freightPrice);
    (event.target as HTMLInputElement).value = this.freightPriceDisplay;
  }

  private parseCurrencyInput(event: Event): { display: string; parsed: number | null } {
    const el = event.target as HTMLInputElement;
    const selStart = el.selectionStart ?? 0;

    const rawBefore = el.value.substring(0, selStart).replace(/[$,]/g, '');
    const charsBeforeCursor = rawBefore.length;

    let cleaned = el.value.replace(/[$,]/g, '').replace(/[^0-9.]/g, '');

    const dotIdx = cleaned.indexOf('.');
    if (dotIdx !== -1) {
      cleaned = cleaned.substring(0, dotIdx + 1)
        + cleaned.substring(dotIdx + 1).replace(/\./g, '').substring(0, 2);
    }

    const dotPos = cleaned.indexOf('.');
    const intStr = dotPos === -1 ? cleaned : cleaned.substring(0, dotPos);
    const hasDecimal = dotPos !== -1;
    const decStr = hasDecimal ? cleaned.substring(dotPos + 1) : '';

    const formattedInt = intStr.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
    const display = cleaned !== '' ? '$' + formattedInt + (hasDecimal ? '.' + decStr : '') : '';

    let count = 0;
    let newCursor = display.length;
    for (let i = 0; i < display.length; i++) {
      if (count >= charsBeforeCursor) { newCursor = i; break; }
      if (display[i] !== '$' && display[i] !== ',') count++;
    }

    el.value = display;
    el.setSelectionRange(newCursor, newCursor);

    const numStr = intStr + (hasDecimal ? '.' + decStr : '');
    const parsed = numStr !== '' ? parseFloat(numStr) : null;
    return { display, parsed };
  }

  private formatCurrency(value: number | null | undefined): string {
    if (value == null) return '';
    return new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(value);
  }

}
