import { DatePipe } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { MatTooltipModule } from '@angular/material/tooltip';
import { Router } from '@angular/router';
import { BehaviorSubject, Subject, debounceTime, distinctUntilChanged, switchMap, takeUntil } from 'rxjs';
import { UserService } from 'src/services/shared/user.service';
import { GetProductDto } from 'src/DTOs/products/getProductDto';
import { ProductQueryParameters } from 'src/DTOs/products/queryParameters/productQueryParameters';
import { CategoryService } from 'src/services/components/categories/category.service';
import { CountryService } from 'src/services/components/contactInfo/country.service';
import { ProductStatusService } from 'src/services/components/products/product-status.service';
import { ProductsService } from 'src/services/components/products/products.service';
import { createDefaultQueryParams } from 'src/utilities/queryUtils/query-utils';
import { EntityListComponent } from '../shared/list/entity-list/entity-list.component';
import { DeleteConfirmationComponent } from '../shared/modals/delete-confirmation/delete-confirmation.component';
import { CardSectionDef } from '../shared/types/card.types';
import { EntityActionsConfig } from '../shared/types/entity-actions-config.types';
import { FilterConfig } from '../shared/types/filter.types';
import { TableColumnDef } from '../shared/types/table.types';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [
    MatTooltipModule,
    EntityListComponent,
    FormsModule
  ],
  templateUrl: './products.component.html',
  styleUrl: './products.component.css'
})
export class ProductsComponent implements OnInit, OnDestroy {
  productIdSelector = (product: GetProductDto) => product.productId;

  private readonly destroy$ = new Subject<void>();
  private readonly query$ = new BehaviorSubject<Record<string, unknown>>({});

  products: GetProductDto[] = [];
  totalCount = 0;
  loading = false;

  viewMode: 'table' | 'card' = 'table';
  searchTerm = '';
  pageIndex = 0;
  pageSize = 10;
  sortField = 'createdDate';
  sortDirection: 'asc' | 'desc' = 'desc';

  productActions: EntityActionsConfig = {
    view: true,
    edit: true,
    delete: false,
    builder: false,
    print: false
  };

  filters: FilterConfig[] = [
    { key: 'name', label: 'Name', type: 'text' },
    { key: 'customId', label: 'Custom ID', type: 'text' },
    { key: 'productStatusId', label: 'Status', type: 'dropdown', options: [] },
    { key: 'categoryId', label: 'Category', type: 'dropdown', options: [] },
    { key: 'countryId', label: 'Country', type: 'dropdown', options: [] },
    { key: 'isOrganicCertified', label: 'Organic Certified', type: 'boolean' },
    { key: 'catchWeightType', label: 'Catch Weight Type', type: 'text' }
  ];

  columns: TableColumnDef[] = [
    { field: 'customId', label: 'Custom ID', sortable: true, isLink: true },
    { field: 'name', label: 'Name', sortable: true },
    { field: 'country', label: 'Country', sortable: true, accessor: product => product.country?.countryName || 'N/A' },
    { field: 'productStatus', label: 'Status', sortable: true, accessor: product => product.productStatus?.statusName || 'N/A' },
    { field: 'category', label: 'Category', sortable: true, accessor: product => product.category?.name || 'N/A' },
    { field: 'createdBy', label: 'Created By', sortable: true, accessor: product => product.createdBy ? `${product.createdBy.firstName} ${product.createdBy.lastName}` : '-' },
    { field: 'createdDate', label: 'Created', sortable: true, accessor: product => this.datePipe.transform(product.createdDate, 'M/d/yyyy, h:mm a') || '-' },
    { field: 'updatedBy', label: 'Updated By', sortable: true, accessor: product => product.updatedBy ? `${product.updatedBy.firstName} ${product.updatedBy.lastName}` : '-' },
    { field: 'lastUpdatedOn', label: 'Updated', sortable: true, accessor: product => this.datePipe.transform(product.lastUpdatedOn, 'M/d/yyyy, h:mm a') || '-' },
    { field: 'actions', label: 'Options', sortable: false }
  ];

  cardSections: CardSectionDef<GetProductDto>[] = [
    {
      section: 'header',
      accessor: product => product.name || product.customId || `Product #${product.productId}`
    },
    {
      section: 'badge',
      accessor: product => product.productStatus?.statusName || 'N/A',
      className: product =>
        (product.productStatus?.statusName || '').toLowerCase() === 'active'
          ? 'bg-emerald-100 text-emerald-700'
          : 'bg-gray-100 text-gray-700',
      icon: 'fa-tag'
    },
    {
      section: 'body',
      type: 'pair',
      label: 'Custom ID',
      icon: 'fa-hashtag',
      value: product => product.customId || 'N/A'
    },
    {
      section: 'body',
      type: 'pair',
      label: 'Category',
      icon: 'fa-layer-group',
      value: product => product.category?.name || 'N/A'
    },
    {
      section: 'body',
      type: 'pair',
      label: 'Country',
      icon: 'fa-flag',
      value: product => product.country?.countryName || 'N/A'
    },
    {
      section: 'body',
      type: 'pair',
      label: 'Weight',
      icon: 'fa-weight-hanging',
      value: product => product.weight ? `${product.weight.net ?? '-'} ${product.weight.unit || ''}`.trim() : 'N/A'
    },
    {
      section: 'footer',
      type: 'pair',
      label: 'Created',
      icon: 'fa-calendar-plus',
      value: product => this.datePipe.transform(product.createdDate, 'short') || '-'
    },
    {
      section: 'footer',
      type: 'pair',
      label: 'Updated',
      icon: 'fa-clock',
      value: product => this.datePipe.transform(product.lastUpdatedOn, 'short') || '-'
    }
  ];

  constructor(
    private readonly productsService: ProductsService,
    private readonly productStatusService: ProductStatusService,
    private readonly categoryService: CategoryService,
    private readonly countryService: CountryService,
    private readonly datePipe: DatePipe,
    private readonly router: Router,
    private readonly dialog: MatDialog,
    private readonly userService: UserService
  ) { }

  ngOnInit(): void {
    this.userService.currentUser$.pipe(takeUntil(this.destroy$)).subscribe(() => {
      this.productActions = { ...this.productActions, delete: this.userService.hasRole('Accountant') };
    });

    this.loadFilterOptions();

    this.productsService.products$
      .pipe(takeUntil(this.destroy$))
      .subscribe(products => (this.products = products));

    this.productsService.totalCount$
      .pipe(takeUntil(this.destroy$))
      .subscribe(totalCount => (this.totalCount = totalCount));

    this.productsService.loading$
      .pipe(takeUntil(this.destroy$))
      .subscribe(loading => (this.loading = loading));

    this.query$
      .pipe(
        debounceTime(300),
        distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b)),
        switchMap(query => {
          const params = createDefaultQueryParams<ProductQueryParameters>({
            pageNumber: this.pageIndex + 1,
            pageSize: this.pageSize,
            sortBy: this.sortField,
            sortDirection: this.sortDirection,
            searchTerm: this.searchTerm,
            ...query
          });

          return this.productsService.getPagedProducts(params);
        }),
        takeUntil(this.destroy$)
      )
      .subscribe();

    this.query$.next({});
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  onToggleView(mode: 'table' | 'card'): void {
    this.viewMode = mode;
  }

  onSearchChanged(term: string): void {
    this.searchTerm = term;
    this.pageIndex = 0;
    this.query$.next({ ...this.query$.value });
  }

  onFilterChanged(filters: Record<string, unknown>): void {
    this.pageIndex = 0;
    this.query$.next(filters);
  }

  onSortChanged(sort: { field: string; direction: 'asc' | 'desc' }): void {
    this.sortField = sort.field;
    this.sortDirection = sort.direction;
    this.query$.next({ ...this.query$.value, __sortTick: Date.now() });
  }

  onPageChanged(page: { pageNumber: number; pageSize: number }): void {
    this.pageIndex = page.pageNumber - 1;
    this.pageSize = page.pageSize;
    this.query$.next({ ...this.query$.value, __pageTick: Date.now() });
  }

  onCreateClicked(): void {
    void this.router.navigate(['/products/create']);
  }

  onProductClick(productId: number): void {
    void this.router.navigate(['/products/view', productId]);
  }

  onEditProduct(productId: number): void {
    void this.router.navigate(['/products/edit', productId]);
  }

  onDeleteProduct(product: GetProductDto): void {
    const ref = this.dialog.open(DeleteConfirmationComponent, {
      data: {
        entityType: 'Product',
        entityName: product.name || product.customId || `#${product.productId}`
      },
      panelClass: 'rounded-dialog'
    });

    ref.afterClosed().subscribe((confirmed: boolean) => {
      if (!confirmed) {
        return;
      }

      this.productsService.deleteProduct(product.productId).subscribe(() => {
        this.productsService.invalidateCache();
        this.query$.next({ ...this.query$.value, __pageTick: Date.now() });
      });
    });
  }

  onSelectionChanged(selected: GetProductDto[]): void {
    console.log('Selected rows:', selected);
  }

  private loadFilterOptions(): void {
    this.productStatusService.getAllProductStatuses().subscribe(statuses => {
      const statusFilter = this.filters.find(filter => filter.key === 'productStatusId');
      if (statusFilter) {
        statusFilter.options = statuses.map(status => ({
          label: status.statusName,
          value: status.productStatusId,
        }));
      }
    });

    this.categoryService.getAllCategories().subscribe(categories => {
      const categoryFilter = this.filters.find(filter => filter.key === 'categoryId');
      if (categoryFilter) {
        categoryFilter.options = categories.map(category => ({
          label: category.name,
          value: category.categoryId
        }));
      }
    });

    this.countryService.getAllCountries().subscribe(countries => {
      const countryFilter = this.filters.find(filter => filter.key === 'countryId');
      if (countryFilter) {
        countryFilter.options = countries.map(country => ({
          label: country.countryName,
          value: country.countryId,
        }));
      }
    });
  }
}
