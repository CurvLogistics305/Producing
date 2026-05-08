import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { FilterField } from '../../types/filter.types';

@Component({
  selector: 'app-filter-builder',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './filter-builder.component.html',
  styleUrls: ['./filter-builder.component.css']
})
export class FilterBuilderComponent {
  @Input() filterModel: FilterField[] = [];
  @Output() queryChanged = new EventEmitter<any>();

  filters: { field: string; operator: string; value: any }[] = [];

  addFilter() {
    this.filters.push({ field: '', operator: 'equals', value: '' });
    this.emitQuery();
  }

  removeFilter(index: number) {
    this.filters.splice(index, 1);
    this.emitQuery();
  }

  updateFilter() {
    this.emitQuery();
  }

  emitQuery() {
    const query: Record<string, any> = {};
    this.filters.forEach(f => {
      if (!f.field || f.value === '' || f.value === null) return;
      const key = this.mapFieldToQueryKey(f.field, f.operator);
      query[key] = f.value;
    });
    this.queryChanged.emit(query);
  }

  private mapFieldToQueryKey(field: string, operator: string): string {
    switch (operator) {
      case 'gt': return `${field}From`;
      case 'lt': return `${field}To`;
      default: return field;
    }
  }
}