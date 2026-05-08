import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { CostLineItemsService } from 'src/services/components/costs/cost-line-items.service';
import { FormsModule } from '@angular/forms';
import { CommonModule, NgFor } from '@angular/common';
import { CreateCostLineItemDto } from 'src/DTOs/payments/costs/costLineItem/createCostLineItemDto';
import { GetCostLineItemDto } from 'src/DTOs/payments/costs/costLineItem/getCostLineItemDto';

@Component({
  selector: 'app-cost-line-item-selector',
  standalone: true,
  imports: [CommonModule, FormsModule, NgFor],
  templateUrl: './cost-line-item-selector.component.html',
  styleUrl: './cost-line-item-selector.component.css'
})
export class CostLineItemSelectorComponent implements OnInit {
  @Input() costId!: number;
  @Output() lineItemsSelected = new EventEmitter<number[]>();

  selectedLineItemIds: number[] = [];
  stagedLineItems: CreateCostLineItemDto[] = [];
  costLineItems: GetCostLineItemDto[] = [];

  newLineItem: CreateCostLineItemDto = this.getEmptyLineItem();
  isEditing: boolean = false;
  editIndex: number | null = null;

  @Output() formActive = new EventEmitter<boolean>();
  isFormVisible = false;

  constructor(private costLineItemService: CostLineItemsService) { }

  ngOnInit(): void {
    this.loadCostLineItems();
  }

  loadCostLineItems(): void {
    this.costLineItemService.getCostLineItems().subscribe((items) => {
      this.costLineItems = items;
    });
  }

  getEmptyLineItem(): CreateCostLineItemDto {
    return {
      type: '',
      code: '',
      rateQualifier: '',
      amount: 0,
      qty: 1,
      price: 0,
      billable: false,
      notes: '',
      costId: this.costId ?? 0,
    };
  }

  getStagedItems(): CreateCostLineItemDto[] {
    return [...this.stagedLineItems];
  }

  clearStagedItems(): void {
    this.stagedLineItems = [];
  }

  isLineItemValid(): boolean {
    return (
      this.newLineItem.type.trim() !== '' &&
      this.newLineItem.amount > 0 &&
      this.newLineItem.qty >= 1 &&
      this.newLineItem.price > 0
    );
  }

  showForm(): void {
    this.isFormVisible = true;
    this.formActive.emit(true);
  }

  hideForm(): void {
    this.resetForm();
    this.isFormVisible = false;
    this.formActive.emit(false);
  }

  addOrUpdateLineItem(): void {
    this.newLineItem.costId = this.costId ?? 0;

    if (this.isEditing && this.editIndex !== null) {
      this.stagedLineItems[this.editIndex] = { ...this.newLineItem };
    } else {
      this.stagedLineItems.push({ ...this.newLineItem });
    }

    this.hideForm();
  }

  editLineItem(index: number): void {
    this.newLineItem = { ...this.stagedLineItems[index] };
    this.isEditing = true;
    this.editIndex = index;
  }

  cancelEdit(): void {
    this.resetForm();
  }

  deleteLineItem(index: number): void {
    this.stagedLineItems.splice(index, 1);
    this.cancelEdit();
  }

  private resetForm(): void {
    this.newLineItem = this.getEmptyLineItem();
    this.isEditing = false;
    this.editIndex = null;
  }
}