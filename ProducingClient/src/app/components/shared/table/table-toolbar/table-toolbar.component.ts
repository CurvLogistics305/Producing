import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnChanges, Output, SimpleChanges } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { FilterConfig } from '../../types/filter.types';
import { FilterBarComponent } from '../../filters/filter-bar/filter-bar.component';
import { BreadcrumbComponent } from '../../breadcrumb/breadcrumb.component';

@Component({
  selector: 'app-table-toolbar',
  standalone: true,
  imports: [CommonModule, FormsModule, FilterBarComponent, BreadcrumbComponent],
  templateUrl: './table-toolbar.component.html',
  styleUrls: ['./table-toolbar.component.css'],
})
export class TableToolbarComponent implements OnChanges {
  @Input() title: string = '';
  @Input() showSearch: boolean = true;
  @Input() placeholder: string = 'Search...';
  @Input() filters: FilterConfig[] = [];
  @Input() initialFilterValues: Record<string, any> = {};
  showFilters = false;
  @Input() showToggleView: boolean = false;
  @Input() currentView: 'table' | 'card' = 'table';

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['initialFilterValues']?.currentValue) {
      const vals = changes['initialFilterValues'].currentValue as Record<string, any>;
      if (Object.keys(vals).length > 0) {
        this.showFilters = true;
      }
    }
  }

  @Output() toggleView = new EventEmitter<'table' | 'card'>();
  @Output() createClicked = new EventEmitter<void>();
  @Output() searchChanged = new EventEmitter<string>();
  @Output() filterChanged = new EventEmitter<any>();

  searchQuery: string = '';

  onSearchChange() {
    this.searchChanged.emit(this.searchQuery);
  }

  onToggleView() {
    this.currentView = this.currentView === 'table' ? 'card' : 'table';
    this.toggleView.emit(this.currentView);
  }

  onCreateClick() {
    this.createClicked.emit();
  }

  emitFilterChange(values: any) {
    this.filterChanged.emit(values);
  }
  toggleSearchFilters() {
    this.showFilters = !this.showFilters;
  }
  resetFilters() {
    const reset = this.filters.reduce(
      (acc, f) => ({ ...acc, [f.key]: '' }),
      {}
    );
    this.emitFilterChange(reset);
  }
}
