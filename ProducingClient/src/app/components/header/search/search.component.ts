import { Component, HostListener, OnDestroy, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { EMPTY, Subject, catchError, debounceTime, switchMap, takeUntil } from 'rxjs';
import { GlobalSearchResultDto } from 'src/models/globalSearch/globalSearchResultDto';
import { SearchItemDto } from 'src/models/globalSearch/searchItemDto';
import { SearchService } from 'src/services/globalSearch/search.service';

interface SearchCategory {
  key: string;
  label: string;
  items: SearchItemDto[];
}

const PREVIEW_COUNT = 5;

@Component({
  standalone: true,
  selector: 'app-search',
  imports: [CommonModule, FormsModule],
  templateUrl: './search.component.html',
  styleUrls: ['./search.component.css']
})
export class SearchComponent implements OnInit, OnDestroy {
  query = '';
  results: GlobalSearchResultDto | null = null;
  loading = false;
  showDropdown = false;

  // Plain object — spread on toggle creates a new reference so Angular detects the change
  expandedCategories: Record<string, boolean> = {};

  private searchSubject = new Subject<string>();
  private destroy$ = new Subject<void>();

  constructor(
    private searchService: SearchService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.searchSubject.pipe(
      debounceTime(300),
      switchMap((q: string) => {
        if (q.trim().length < 2) {
          this.results = null;
          this.showDropdown = false;
          this.loading = false;
          return EMPTY;
        }

        this.loading = true;
        this.expandedCategories = {};

        // catchError INSIDE switchMap: errors end only the inner observable.
        // The outer subscription stays alive so future keystrokes keep working.
        return this.searchService.search(q).pipe(
          catchError(() => {
            this.loading = false;
            return EMPTY;
          })
        );
      }),
      takeUntil(this.destroy$)
    ).subscribe({
      next: (res) => {
        this.results = res;
        this.loading = false;
        this.showDropdown = true;
      }
    });
  }

  // Only fires for clicks that reach the document — i.e. clicks OUTSIDE the
  // search container. Inside clicks are stopped by stopPropagation on the container.
  @HostListener('document:click')
  onDocumentClick(): void {
    this.reset();
  }

  onInputChange(value: string) {
    this.query = value;
    this.showDropdown = value.trim().length >= 2;
    this.searchSubject.next(value);
  }

  onSelect(item: SearchItemDto) {
    this.router.navigateByUrl(item.route);
    this.reset();
  }

  toggleCategory(key: string) {
    this.expandedCategories = {
      ...this.expandedCategories,
      [key]: !this.expandedCategories[key]
    };
  }

  isExpanded(key: string): boolean {
    return !!this.expandedCategories[key];
  }

  getVisible(items: SearchItemDto[], key: string): SearchItemDto[] {
    return this.isExpanded(key) ? items : items.slice(0, PREVIEW_COUNT);
  }

  hiddenCount(items: SearchItemDto[], key: string): number {
    return this.isExpanded(key) ? 0 : Math.max(0, items.length - PREVIEW_COUNT);
  }

  get categories(): SearchCategory[] {
    if (!this.results) return [];
    return [
      { key: 'customers', label: 'Customers', items: this.results.customers },
      { key: 'orders',    label: 'Orders',    items: this.results.orders },
      { key: 'carriers',  label: 'Carriers',  items: this.results.carriers },
      { key: 'products',  label: 'Products',  items: this.results.products },
      { key: 'contacts',  label: 'Contacts',  items: this.results.contacts },
      { key: 'documents', label: 'Documents', items: this.results.documents },
    ].filter(c => c.items.length > 0);
  }

  get showHint(): boolean {
    return this.query.trim().length === 1;
  }

  reset() {
    this.query = '';
    this.results = null;
    this.showDropdown = false;
    this.loading = false;
    this.expandedCategories = {};
    // Emit '' so distinctUntilChanged forgets the last query —
    // without this, searching the same term again after reset is silently blocked.
    this.searchSubject.next('');
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
