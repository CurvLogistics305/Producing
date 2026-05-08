import { CommonModule, NgFor, NgIf } from '@angular/common';
import { Component, EventEmitter, Input, Output, ViewChild, ChangeDetectionStrategy } from '@angular/core';
import { TableColumnDef } from '../../types/table.types';
import { FormsModule } from '@angular/forms';
import { EntityActionsConfig } from '../../types/entity-actions-config.types';
import { ChildRowConfig } from '../../types/child-row.types';

@Component({
  selector: 'app-entity-table',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NgFor,
    NgIf
  ],
  templateUrl: './entity-table.component.html',
  styleUrls: ['./entity-table.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EntityTableComponent<T extends Record<string, any> & { selected?: boolean }> {
  @Input() data: T[] = [];
  @Input() columns: TableColumnDef[] = [];

  @Input() loading: boolean = false;

  @Output() sort = new EventEmitter<string>();
  @Output() rowClicked = new EventEmitter<T>();
  @Output() viewClicked = new EventEmitter<T>();
  @Output() editClicked = new EventEmitter<T>();

  @Input() actions: EntityActionsConfig = {};
  @Output() deleteClicked = new EventEmitter<T>();
  @Output() printClicked = new EventEmitter<T>();
  @Output() builderClicked = new EventEmitter<T>();
  @Output() emailClicked = new EventEmitter<T>();

  @Input() sortField: string = '';
  @Input() sortDirection: 'asc' | 'desc' = 'asc';

  //For child rows such as in Order-ChildOrder
  @Input() enableRowExpansion: boolean = false;
  @Input() expandedRows: Set<number | string> = new Set();

  @Input() childRowSelector?: (parent: T) => T[]; // callback to get children

  @Input() childRowConfig?: ChildRowConfig<T>;

  @Output() selectionChanged = new EventEmitter<T[]>(); // bubble up selected rows
  @Output() rowExpanded = new EventEmitter<T>();

  // trackById = (_: number, row: any) => row.id ?? row.key ?? row.orderId ?? row.carrierId;

  allSelected = false;
  isIndeterminate = false;

  trackByRow = (_: number, row: any) => this.getRowId(row);

  getRowId(row: any): number | string {
    return (
      row.id
      ?? row.key
      ?? row.orderId
      ?? row.documentId
      ?? row.customerId
      ?? row.productId
      ?? row.carrierId
    );
  }

  hasChildren(row: any): boolean {
    if (!this.childRowConfig?.enabled) return false;

    // Prefer fileIds if available
    if (row.fileIds) {
      return row.fileIds.length > 0;
    }

    if (row.fileCount !== undefined) {
      return row.fileCount > 0;
    }

    return false;
  }

  getChildren(row: T): any[] {
    return (
      this.childRowConfig?.getChildren(row)
      ?? this.childRowSelector?.(row)
      ?? []
    );
  }

  onHeaderClick(field: string, sortable: boolean): void {
    if (!sortable) return;
    this.sort.emit(field);
  }

  onRowClick(row: T): void {
    this.rowClicked.emit(row);
  }

  onViewClick(row: T, event?: Event) {
    if (event) event.stopPropagation();
    this.viewClicked.emit(row);
  }

  toggleRowExpansion(row: T, rowId: number | string): void {
    if (this.expandedRows.has(rowId)) {
      this.expandedRows.delete(rowId);
    } else {
      this.expandedRows.add(rowId);
      this.rowExpanded.emit(row);
    }
  }

  onPrint(row: any) {
    console.log('Print row:', row);
  }

  onEdit(row: T, event?: Event) {
    if (event) event.stopPropagation();
    this.editClicked.emit(row);
  }

  // Toggle all rows
  toggleAllSelection(): void {
    this.data.forEach(row => {
      row.selected = this.allSelected;
    });

    this.isIndeterminate = false;
    this.selectionChanged.emit(this.data.filter(r => r.selected));
  }

  // Toggle a single row
  toggleRowSelection(row: T): void {
    this.allSelected = this.data.length > 0 && this.data.every(r => r.selected);

    this.isIndeterminate = this.data.some(r => r.selected) && !this.allSelected;
    this.selectionChanged.emit(this.data.filter(r => r.selected));
  }
}

//PARENT ORDER SPECIFIC - OLD LOGIC REMOVED
// get parentRows(): T[] {
//   return this.data.filter((row) => !row['parentOrderId']);
// }

// getChildren(parentOrderId: number): T[] {
//   return this.data.filter((row) => row['parentOrderId'] === parentOrderId);
// }

// get shouldRenderFlat(): boolean {
//   return (
//     this.enableRowExpansion &&
//     this.parentRows.length === 0 &&
//     this.data.length > 0
//   );
// }