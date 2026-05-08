import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CreateCreditSupplierReferenceDto } from 'src/DTOs/customers/customerCredit/creditSupplierReference/createCreditSupplierReferenceDto';

@Component({
  selector: 'app-credit-supplier-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './credit-supplier-list.component.html',
  styleUrls: ['./credit-supplier-list.component.css'],
})
export class CreditSupplierListComponent {
  @Input() suppliers: CreateCreditSupplierReferenceDto[] = [];
  @Output() suppliersChange =
    new EventEmitter<CreateCreditSupplierReferenceDto[]>();

  delete(index: number) {
    const next = this.suppliers.filter((_, i) => i !== index);
    this.suppliers = next;
    this.suppliersChange.emit(this.suppliers);
  }
}