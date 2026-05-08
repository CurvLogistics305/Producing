import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CreateCreditSupplierReferenceDto } from 'src/DTOs/customers/customerCredit/creditSupplierReference/createCreditSupplierReferenceDto';

@Component({
  selector: 'app-credit-supplier-editor',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './credit-supplier-editor.component.html',
  styleUrls: ['./credit-supplier-editor.component.css'],
})
export class CreditSupplierEditorComponent {
  @Input() suppliers: CreateCreditSupplierReferenceDto[] = [];
  @Output() suppliersChange =
    new EventEmitter<CreateCreditSupplierReferenceDto[]>();

  draft: CreateCreditSupplierReferenceDto = {
    supplierName: '',
    supplierAddress: '',
    city: '',
    state: '',
  };

  addSupplier() {
    if (!this.draft.supplierName?.trim()) {
      return;
    }

    const next: CreateCreditSupplierReferenceDto = {
      supplierName: this.draft.supplierName.trim(),
      supplierAddress: this.draft.supplierAddress?.trim() ?? '',
      city: this.draft.city?.trim() ?? '',
      state: this.draft.state?.trim() ?? '',
    };

    this.suppliers = [...this.suppliers, next];
    this.suppliersChange.emit(this.suppliers);

    this.draft = {
      supplierName: '',
      supplierAddress: '',
      city: '',
      state: '',
    };
  }
}