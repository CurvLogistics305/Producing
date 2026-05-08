import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output, TemplateRef } from '@angular/core';
import { FilterConfig } from '../../types/filter.types';
import { TableColumnDef } from '../../types/table.types';
import { PaginationComponent } from '../../pagination/pagination/pagination.component';
import { PageEvent } from '@angular/material/paginator';
import { EntityTableComponent } from '../../table/entity-table/entity-table.component';
import { TableToolbarComponent } from '../../table/table-toolbar/table-toolbar.component';
import { EntityCardComponent } from '../../cards/entity-card/entity-card.component';
import { CardMeta, CardSectionDef } from '../../types/card.types';
import { EntityActionsConfig } from '../../types/entity-actions-config.types';
import { ChildRowConfig } from '../../types/child-row.types';

@Component({
  selector: 'app-entity-list',
  standalone: true,
  imports: [
    CommonModule,
    EntityTableComponent,
    EntityCardComponent,
    TableToolbarComponent,
    PaginationComponent,
  ],
  templateUrl: './entity-list.component.html',
})
export class EntityListComponent<T extends Record<string, any>> {
  @Input() viewMode: 'table' | 'card' = 'table';
  @Input() showToggleView = false;

  @Input() cardMetaBuilder?: (item: any) => CardMeta;

  /** Table config */
  @Input() columns: TableColumnDef[] = [];
  @Input() enableRowExpansion = false;
  @Input() expandedRows: Set<number | string> = new Set();
  @Input() childRowSelector?: (parent: T) => T[];
  @Input() childRowConfig?: ChildRowConfig<T>;

  /** Card config */
  @Input() cardSections: CardSectionDef<T>[] = [];
  @Input() cardTemplate!: TemplateRef<any> | null;
  @Input() includePredicate?: (item: T) => boolean;
  @Input() idSelector: (item: T) => number | string = (i: any) => i?.id ?? i?.key;

  /** Common */
  @Input() filters: FilterConfig[] = [];
  @Input() initialFilterValues: Record<string, any> = {};
  @Input() data: T[] = [];
  @Input() loading = false;
  @Input() totalCount = 0;
  @Input() pageIndex = 0;
  @Input() pageSize = 10;

  /** Events */
  @Output() toggleView = new EventEmitter<'table' | 'card'>();
  @Output() searchChanged = new EventEmitter<string>();
  @Output() selectionChanged = new EventEmitter<any[]>();
  @Output() filterChanged = new EventEmitter<any>();
  @Output() sortChanged = new EventEmitter<{ field: string; direction: 'asc' | 'desc' }>();
  @Output() pageChanged = new EventEmitter<{ pageNumber: number; pageSize: number }>();
  @Output() rowExpanded = new EventEmitter<T>();
  @Output() createClicked = new EventEmitter<void>();
  @Output() viewClicked = new EventEmitter<T>();
  @Output() editClicked = new EventEmitter<T>();
  @Output() deleteClicked = new EventEmitter<T>();
  @Output() printClicked = new EventEmitter<T>();
  @Output() builderClicked = new EventEmitter<T>();
  @Output() emailClicked = new EventEmitter<T>();

  sortField = '';
  sortDirection: 'asc' | 'desc' = 'asc';

  @Input() actions: EntityActionsConfig = {
    view: true,
    edit: true,
    delete: false,
    print: false,
    builder: false
  };

  onSortChange(field: string) {
    if (this.sortField === field) {
      this.sortDirection = this.sortDirection === 'asc' ? 'desc' : 'asc';
    } else {
      this.sortField = field;
      this.sortDirection = 'asc';
    }
    this.sortChanged.emit({ field: this.sortField, direction: this.sortDirection });
  }

  onToggleViewChange(mode: 'table' | 'card') {
    this.viewMode = mode;
    this.toggleView.emit(mode);
  }

  onPageChange(event: PageEvent) {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;

    this.pageChanged.emit({
      pageNumber: event.pageIndex + 1,
      pageSize: event.pageSize
    });
  }

  onFilterChange(filterValues: any) {
    this.filterChanged.emit(filterValues);
  }

  onCreateClicked() {
    this.createClicked.emit();
  }
}
