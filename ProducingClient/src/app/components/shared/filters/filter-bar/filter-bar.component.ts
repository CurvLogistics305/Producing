import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { FilterConfig } from '../../types/filter.types';
import { FilterChipComponent } from '../filter-chip/filter-chip.component';
import { MatCheckboxModule } from '@angular/material/checkbox';

@Component({
  selector: 'app-filter-bar',
  standalone: true,
  imports: [CommonModule, FormsModule, FilterChipComponent, MatCheckboxModule],
  templateUrl: './filter-bar.component.html',
  styleUrls: ['./filter-bar.component.css'],
})
export class FilterBarComponent implements OnInit {
  @Input() filters: FilterConfig[] = [];
  @Input() initialValues: Record<string, any> = {};
  @Output() filtersChanged = new EventEmitter<Record<string, any>>();

  filterValues: Record<string, any> = {};

  // Searchable-dropdown state
  searchTerms: Record<string, string> = {};
  openDropdowns: Record<string, boolean> = {};

  ngOnInit(): void {
    if (this.initialValues && Object.keys(this.initialValues).length > 0) {
      this.filterValues = { ...this.initialValues };
    }
  }

  //Pre-boolean filter addition
  // onFilterChange() {
  //   this.filtersChanged.emit(this.filterValues);
  // }

  //Post-boolean filter addition
  onFilterChange() {
    const filtered = Object.entries(this.filterValues)
      .filter(([_, v]) => v !== '' && v !== null && v !== undefined)
      .reduce((acc, [k, v]) => ({ ...acc, [k]: v }), {});
    this.filtersChanged.emit(filtered);
  }

  emitChange() {
    for (const filter of this.filters) {
      const raw = this.filterValues[filter.key];

      if (filter.type === 'number') {
        this.filterValues[filter.key] =
          raw === '' || raw === null ? null : Number(raw);
      }
    }

    this.filtersChanged.emit({ ...this.filterValues });
  }

  onNumberChange(key: string, value: string | number) {
    const parsed = Number(value);
    this.filterValues[key] = value === '' || isNaN(parsed) ? null : parsed;
    this.emitChange();
  }

  onDateRangeChange(key: string, type: 'from' | 'to', value: string) {
    if (!this.filterValues[key]) {
      this.filterValues[key] = {};
    }
    this.filterValues[key][type] = value;
    this.onFilterChange();
  }

  onDateInputChange(event: Event, key: string, bound: 'from' | 'to'): void {
    const input = event.target as HTMLInputElement;
    this.onDateRangeChange(key, bound, input.value);
  }

  //Without boolean filter
  // get activeFilterEntries() {
  //   return Object.entries(this.filterValues || {})
  //     .filter(([_, value]) => value !== '' && value !== null)
  //     .map(([key, value]) => {
  //       const label = this.filters.find(f => f.key === key)?.label ?? key;
  //       const displayValue = typeof value === 'object' && value?.from
  //         ? `${value.from} → ${value.to}`
  //         : value;
  //       return { key, label, value: displayValue };
  //     });
  // }

  //With boolean filter
  get activeFilterEntries() {
    return Object.entries(this.filterValues || {})
      .filter(([_, value]) => value !== '' && value !== null && value !== undefined)
      .map(([key, value]) => {
        const filter = this.filters.find(f => f.key === key);
        const label = filter?.label ?? key;
        let displayValue: any;

        if (typeof value === 'object' && value?.from) {
          displayValue = `${value.from} → ${value.to}`;
        } else if (typeof value === 'boolean') {
          displayValue = value ? '✔️' : '✖️';
        } else if (filter?.type === 'dropdown') {
          displayValue = filter.options?.find(o => String(o.value) === String(value))?.label ?? value;
        } else {
          displayValue = value;
        }

        return { key, label, value: displayValue };
      });
  }

  // onFilterRemove(key: string) {
  //   delete this.filterValues[key];
  //   this.onFilterChange();
  // }

  onFilterRemove(key: string) {
    this.filterValues[key] = undefined;
    this.searchTerms[key] = '';
    this.onFilterChange();
  }

  // ── Searchable-dropdown helpers ──────────────────────────────────────────

  getFilteredOptions(filter: FilterConfig): { label: string; value: any }[] {
    const term = (this.searchTerms[filter.key] ?? '').toLowerCase();
    if (!term) return filter.options ?? [];
    return (filter.options ?? []).filter(o => o.label.toLowerCase().includes(term));
  }

  onSearchableInputFocus(key: string): void {
    this.searchTerms[key] = '';
    this.openDropdowns[key] = true;
  }

  onSearchableInputBlur(key: string): void {
    // Delay so mousedown on an option fires before we close
    setTimeout(() => {
      this.openDropdowns[key] = false;
      const filter = this.filters.find(f => f.key === key);
      const val = this.filterValues[key];
      if (val != null && filter) {
        const label = filter.options?.find(o => String(o.value) === String(val))?.label ?? '';
        this.searchTerms[key] = label;
      } else {
        this.searchTerms[key] = '';
      }
    }, 150);
  }

  selectSearchableOption(key: string, option: { label: string; value: any }): void {
    this.filterValues[key] = option.value;
    this.searchTerms[key] = option.label;
    this.openDropdowns[key] = false;
    this.onFilterChange();
  }

  clearSearchableOption(key: string, event: Event): void {
    event.stopPropagation();
    this.filterValues[key] = undefined;
    this.searchTerms[key] = '';
    this.openDropdowns[key] = false;
    this.onFilterChange();
  }
}
