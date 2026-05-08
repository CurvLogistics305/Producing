import { CommonModule } from '@angular/common';
import { Component, Input, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatIconModule } from '@angular/material/icon';
import { ToastrService } from 'ngx-toastr';
import { Subscription } from 'rxjs';
import { OrderProductSelection } from 'src/DTOs/orders/orderProduct/ad-hoc/orderProductSelection';
import { GetProductDto } from 'src/DTOs/products/getProductDto';
import { ProductsService } from 'src/services/components/products/products.service';
import { SelectedProductsService } from 'src/services/shared/selected-products.service';
import { CustomerDropdownComponent } from '../customer-dropdown/customer-dropdown.component';
import { CustomerRoleEnum } from 'src/app/components/shared/enums/customerRoleEnum';

@Component({
  selector: 'app-commodities-handler',
  imports: [
    CommonModule,
    FormsModule,
    MatIconModule,
    CustomerDropdownComponent
  ],
  templateUrl: './commodities-handler.component.html',
  styleUrl: './commodities-handler.component.css',
  standalone: true
})
export class CommoditiesHandlerComponent implements OnInit {
  readonly NA_UNIT = 'N/A';

  @Input() editMode = false;

  readonly INITIAL_ROWS = 5;

  rows: CommodityRow[] = [];

  products: GetProductDto[] = [];
  // filteredProducts: GetProductDto[] = [];

  availableUnits = ['Bins', 'Pallets', 'Cases', 'Boxes'];

  customerRoles: Array<'shipperVendor'> = ['shipperVendor'];
  customerRoleTypes = CustomerRoleEnum;
  private selectionsSubscription?: Subscription;

  constructor(
    private productsService: ProductsService,
    private selectedProductsService: SelectedProductsService,
    private toastr: ToastrService
  ) { }

  // ngOnInit(): void {
  //   this.initRows();
  //   this.loadProducts();
  // }
  ngOnInit(): void {

    this.loadProducts();

    if (this.editMode) {
      this.syncRowsFromSelections(this.selectedProductsService.orderProductSelections);
      this.selectionsSubscription = this.selectedProductsService.orderProductSelections$
        .subscribe(selections => this.syncRowsFromSelections(selections));

      if (this.rows.length) {
        return;
      }
    }

    this.initRows();
  }

  ngOnDestroy(): void {
    this.selectionsSubscription?.unsubscribe();
  }

  // ---------------------------
  // Initialization
  // ---------------------------

  private initRows(): void {
    this.rows = Array.from({ length: this.INITIAL_ROWS })
      .map(() => this.createEmptyRow());
  }

  private createEmptyRow(): CommodityRow {
    return {
      rowId: `row-${Date.now()}-${Math.random().toString(36).slice(2)}`,
      productId: null,
      searchText: '',
      pickupNumberInput: '',
      labelInput: ''
    };
  }

  private syncRowsFromSelections(selections: OrderProductSelection[]): void {
    const populatedRows = selections.map(s => ({
      rowId: s.rowId ?? crypto.randomUUID(),
      productId: s.productId,
      searchText: s.productName ? `${s.productName}` : '',
      pickupNumberInput: s.pickupNumber ?? '',
      labelInput: s.label ?? ''
    }));

    // Reuse the existing trailing empty row so its rowId stays stable across
    // every change-detection cycle — a fresh createEmptyRow() would produce a
    // new random rowId each time, making signatures always differ and causing
    // *ngFor to tear down focused inputs on every keystroke.
    const lastRow = this.rows[this.rows.length - 1];
    const trailingEmpty = (lastRow && !lastRow.productId)
      ? lastRow
      : this.createEmptyRow();

    const expectedRows = populatedRows.length
      ? [...populatedRows, trailingEmpty]
      : [];

    const currentSignature = JSON.stringify(
      this.rows.map(r => ({ rowId: r.rowId, productId: r.productId, searchText: r.searchText }))
    );
    const nextSignature = JSON.stringify(
      expectedRows.map(r => ({ rowId: r.rowId, productId: r.productId, searchText: r.searchText }))
    );

    if (currentSignature === nextSignature) {
      return;
    }

    this.rows = expectedRows;
  }

  private loadProducts(): void {
    this.productsService.getAllProducts().subscribe(products => {
      this.products = products ?? [];
    });
  }

  // ---------------------------
  // Product lookup
  // ---------------------------

  filterProducts(searchText: string): GetProductDto[] {
    if (!searchText) return [];

    const term = searchText.toLowerCase();

    return this.products.filter(p =>
      p.name.toLowerCase().includes(term) ||
      (p.customId && p.customId.toLowerCase().includes(term))
    );
  }

  onSearch(row: CommodityRow): void {

    if (!row.searchText) {
      row.filteredProducts = [];
      return;
    }

    const term = row.searchText.toLowerCase();

    row.filteredProducts = this.products.filter(p =>
      p.name.toLowerCase().includes(term) ||
      (p.customId && p.customId.toLowerCase().includes(term))
    );
  }

  selectProduct(row: CommodityRow, product: GetProductDto): void {

    // clear previous selection for this row
    this.selectedProductsService.removeByRowId(row.rowId);

    // assign product to row
    row.productId = product.productId;
    row.searchText = `${product.name} (${product.customId ?? ''})`;

    // create selection
    this.selectedProductsService.addRowSelection(
      row.rowId,
      product.productId,
      `${product.name} (${product.customId ?? ''})`
    );

    // auto add new row if last
    const isLastRow = this.rows[this.rows.length - 1] === row;
    if (isLastRow) this.addRow();
  }

  clearProduct(row: CommodityRow): void {
    this.selectedProductsService.removeByRowId(row.rowId);

    row.productId = null;
    row.searchText = '';
  }

  // ---------------------------
  // Row management
  // ---------------------------

  addRow(): void {
    this.rows.push(this.createEmptyRow());
  }

  removeRow(index: number) {
    const row = this.rows[index];
    if (!row) return;

    this.selectedProductsService.removeByRowId(row.rowId);
    this.rows.splice(index, 1);
  }

  // ---------------------------
  // Selection helpers
  // ---------------------------

  getSelection(row: CommodityRow): OrderProductSelection | undefined {
    return this.selectedProductsService.orderProductSelections
      .find(s => s.rowId === row.rowId);
  }

  updateSelection(row: CommodityRow, updated: Partial<OrderProductSelection>): void {
    const selection = this.getSelection(row);
    if (!selection) return;

    this.selectedProductsService.updateRowSelection(row.rowId, updated);
  }

  onQuantityUnitChange(row: CommodityRow, quantityUnit: string): void {
    const selection = this.getSelection(row);
    if (!selection) return;

    const isAdjustmentLine = quantityUnit === this.NA_UNIT;

    this.updateSelection(row, {
      quantityUnit,
      orderedQuantity: isAdjustmentLine
        ? (selection.orderedQuantity != null ? selection.orderedQuantity : 1)
        : selection.orderedQuantity,
      uom: isAdjustmentLine ? null : selection.uom,
      pallets: isAdjustmentLine ? null : selection.pallets,
      temperature: isAdjustmentLine ? null : selection.temperature,
    });
  }

  handleEnter(event: Event, rowIndex: number) {
    event.preventDefault();

    const keyboardEvent = event as KeyboardEvent;
    const target = keyboardEvent.target as HTMLElement;

    const currentCol = target.getAttribute('data-col');
    if (!currentCol) return;

    const colOrder = [
      'commodity',
      'qty',
      'unit',
      'temp',
      'pallets',
      'uom',
      'price',
      'cost',
      'vendor',
      'pickup',
      'label'
    ];

    const currentIndex = colOrder.indexOf(currentCol);
    if (currentIndex === -1) return;

    const rowEl = target.closest('.table-row');
    if (!rowEl) return;

    // Move to next cell in same row
    const nextCol = colOrder[currentIndex + 1];
    if (nextCol) {
      const nextInput = rowEl.querySelector(
        `[data-col="${nextCol}"]`
      ) as HTMLElement;

      if (nextInput) {
        nextInput.focus();
        return;
      }
    }

    // Otherwise move to next row
    this.focusFirstCellOfRow(rowIndex + 1);
  }

  focusFirstCellOfRow(rowIndex: number) {
    const rows = document.querySelectorAll('.table-row');
    const nextRow = rows[rowIndex] as HTMLElement;

    if (!nextRow) return;

    const firstInput = nextRow.querySelector(
      '[data-col="commodity"]'
    ) as HTMLElement;

    firstInput?.focus();
  }

  onNumericFocus(event: FocusEvent): void {
    const input = event.target as HTMLInputElement;
    if (!input) return;

    // Select entire value so typing replaces 0 instead of appending
    setTimeout(() => input.select(), 0);
  }

  getCostDisplay(row: CommodityRow): string {
    const selection = this.getSelection(row);
    if (!selection) return '';

    return selection.cost === 0 ? 'P.A.S' : String(selection.cost ?? '');
  }

  onCostInput(event: Event, row: CommodityRow): void {
    const input = event.target as HTMLInputElement;
    if (!input) return;

    // Remove anything that's not digit, dot, or leading minus
    let v = input.value.replace(/[^0-9.\-]/g, '');
    if (v.indexOf('-') > 0) v = v.replace(/-/g, '');
    else if (v.split('-').length > 2) v = '-' + v.replace(/-/g, '');
    input.value = v;

    const value = input.value;

    if (!value) {
      this.updateSelection(row, { cost: 0 });
      return;
    }

    const parsed = Number(value);
    this.updateSelection(row, { cost: Number.isFinite(parsed) ? parsed : 0 });
  }

  onCostFocus(event: FocusEvent, row: CommodityRow): void {
    const input = event.target as HTMLInputElement;
    const selection = this.getSelection(row);

    if ((selection?.cost ?? 0) === 0) {
      input.value = '';
    }

    setTimeout(() => input.select(), 0);
  }

  onCostBlur(event: FocusEvent, row: CommodityRow): void {
    const input = event.target as HTMLInputElement;
    const selection = this.getSelection(row);

    if ((selection?.cost ?? 0) === 0) {
      input.value = 'P.A.S';
    }
  }

  onCostKeyDown(event: KeyboardEvent, row: CommodityRow): void {
    const input = event.target as HTMLInputElement;
    const selection = this.getSelection(row);

    if (!input || !selection) return;

    const allowedControlKeys = [
      'Backspace',
      'Delete',
      'ArrowLeft',
      'ArrowRight',
      'Tab',
      'Enter'
    ];

    if (allowedControlKeys.includes(event.key)) return;

    // If cost is 0 and P.A.S is showing → clear before typing
    if ((selection.cost ?? 0) === 0 && input.value === 'P.A.S') {
      input.value = '';
    }

    // Allow minus only at position 0 when not already present
    if (event.key === '-' && input.value === '') return;

    // Allow digits
    if (/^[0-9]$/.test(event.key)) return;

    // Allow one decimal
    if (event.key === '.' && !input.value.includes('.')) return;

    // Block everything else
    event.preventDefault();
  }
}

export interface CommodityRow {
  rowId: string;
  productId: number | null;
  searchText: string;
  pickupNumberInput: string;  // local buffer — pushed to store on blur only
  labelInput: string;         // local buffer — pushed to store on blur only
  filteredProducts?: GetProductDto[];
}
