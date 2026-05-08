import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CreateCreditSupplierReferenceDto } from 'src/DTOs/customers/customerCredit/creditSupplierReference/createCreditSupplierReferenceDto';
import { UpdateCustomerCreditApplicationDto } from 'src/DTOs/customers/customerCredit/updateCustomerCreditApplicationDto';
import { CreditSupplierEditorComponent } from '../credit-supplier-editor/credit-supplier-editor.component';
import { CreditSupplierListComponent } from '../credit-supplier-list/credit-supplier-list.component';

@Component({
  selector: 'app-credit-application-editor',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    CreditSupplierEditorComponent,
    CreditSupplierListComponent,
  ],
  templateUrl: './credit-application-editor.component.html',
  styleUrls: ['./credit-application-editor.component.css'],
})
export class CreditApplicationEditorComponent {
  @Input({ required: true })
  model!: UpdateCustomerCreditApplicationDto;

  @Output()
  modelChange = new EventEmitter<void>();

  /** Notify parent on ANY change */
  onFieldChanged(): void {
    this.modelChange.emit();
  }

  onSuppliersChanged(list: CreateCreditSupplierReferenceDto[]): void {
    this.model.supplierReferences = list;
    this.modelChange.emit();
  }

  onNumericFocus(event: FocusEvent) {
    const input = event.target as HTMLInputElement;

    // Select entire value so typing replaces 0 instead of appending
    setTimeout(() => input.select(), 0);
  }

  onMoneyChanged(
    field: 'estimatedMonthlyPurchases' | 'creditAmountRequested',
    value: string
  ): void {
    this.model[field] = this.parseMoney(value);
    this.onFieldChanged();
  }

  formatNumber(value: number | null): string {
    if (value == null) return '';
    return value.toLocaleString('en-US', {
      minimumFractionDigits: 0,
      maximumFractionDigits: 2
    });
  }

  formatMoney(value: number | null): string {
    return this.formatNumber(value);
  }

  parseNumber(value: string): number | null {
    if (!value) return null;
    const cleaned = value.replace(/,/g, '');
    const parsed = Number(cleaned);
    return isNaN(parsed) ? null : parsed;
  }

  parseMoney(value: string): number {
    if (!value) return 0;

    const digitsOnly = value.replace(/[^\d.]/g, '');
    const firstDotIndex = digitsOnly.indexOf('.');
    const normalized =
      firstDotIndex === -1
        ? digitsOnly
        : `${digitsOnly.slice(0, firstDotIndex + 1)}${digitsOnly
            .slice(firstDotIndex + 1)
            .replace(/\./g, '')}`;

    const [wholePart, decimalPart] = normalized.split('.');
    const limited = decimalPart != null
      ? `${wholePart}.${decimalPart.slice(0, 2)}`
      : wholePart;

    return this.parseNumber(limited) ?? 0;
  }
}
