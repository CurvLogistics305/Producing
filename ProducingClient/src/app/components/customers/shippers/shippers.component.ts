import { DatePipe } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatTooltipModule } from '@angular/material/tooltip';
import { Router } from '@angular/router';
import { Subject, BehaviorSubject, takeUntil, debounceTime, distinctUntilChanged, switchMap } from 'rxjs';
import { UserService } from 'src/services/shared/user.service';
import { GetCustomerDto } from 'src/DTOs/customers/getCustomerDto';
import { CustomerQueryParameters } from 'src/DTOs/customers/queryParameters/customerQueryParameters';
import { CountryService } from 'src/services/components/contactInfo/country.service';
import { CustomerStatusesService } from 'src/services/components/customers/customer-status.service';
import { CustomerService } from 'src/services/components/customers/customer.service';
import { createDefaultQueryParams } from 'src/utilities/queryUtils/query-utils';
import { EntityListComponent } from '../../shared/list/entity-list/entity-list.component';
import { CardSectionDef } from '../../shared/types/card.types';
import { FilterConfig } from '../../shared/types/filter.types';
import { TableColumnDef } from '../../shared/types/table.types';
import { EntityActionsConfig } from '../../shared/types/entity-actions-config.types';
import { MatDialog } from '@angular/material/dialog';
import { DeleteConfirmationComponent } from '../../shared/modals/delete-confirmation/delete-confirmation.component';

@Component({
  standalone: true,
  selector: 'app-shippers',
  templateUrl: './shippers.component.html',
  styleUrls: ['./shippers.component.css'],
  imports: [
    EntityListComponent,
    MatTooltipModule,
    FormsModule
  ],
  providers: [DatePipe],
})
export class ShippersComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();
  private query$ = new BehaviorSubject<Record<string, any>>({});

  shippers: GetCustomerDto[] = [];
  totalCount = 0;
  loading = false;

  viewMode: 'table' | 'card' = 'table';

  searchTerm = '';
  pageIndex = 0;
  pageSize = 10;
  sortField = 'createdDate';
  sortDirection: 'asc' | 'desc' = 'desc';

  shipperActions: EntityActionsConfig = {
    view: true,
    edit: true,
    delete: false,
    builder: false,
    print: false
  };

  /** Filters for Shippers only */
  filters: FilterConfig[] = [
    { key: 'name', label: 'Name', type: 'text' },
    { key: 'customerStatusId', label: 'Status', type: 'dropdown', options: [] },
    { key: 'countryId', label: 'Country', type: 'dropdown', options: [] },
  ];

  /** Table columns */
  columns: TableColumnDef[] = [
    { field: 'name', label: 'Shipper Name', sortable: true, isLink: true },
    {
      field: 'email',
      label: 'Email',
      accessor: c => this.getPrimaryEmail(c),
    },
    {
      field: 'phone',
      label: 'Phone',
      accessor: c => this.getPrimaryPhone(c),
    },
    {
      field: 'country',
      label: 'Country',
      accessor: c => this.getPrimaryCountry(c),
    },
    {
      field: 'status',
      label: 'Status',
      sortable: true,
      accessor: c => c.customerStatus?.statusName ?? 'N/A',
    },
    {
      field: 'createdBy',
      label: 'Created By',
      sortable: true,
      accessor: c => c.createdBy ? `${c.createdBy.firstName} ${c.createdBy.lastName}` : '-',
    },
    {
      field: 'createdDate',
      label: 'Created',
      sortable: true,
      accessor: row => this.datePipe.transform(row.createdDate, 'M/d/yyyy, h:mm a') ?? '-',
    },
    {
      field: 'updatedBy',
      label: 'Updated By',
      sortable: true,
      accessor: c => c.updatedBy ? `${c.updatedBy.firstName} ${c.updatedBy.lastName}` : '-',
    },
    {
      field: 'lastUpdatedOn',
      label: 'Updated',
      sortable: true,
      accessor: row => this.datePipe.transform(row.lastUpdatedOn, 'M/d/yyyy, h:mm a') ?? '-',
    },
    {
      field: 'actions',
      label: 'Options',
      sortable: false,
    }
  ];

  /** Card UI */
  cardSections: CardSectionDef<GetCustomerDto>[] = [
    { section: 'header', accessor: c => c.name },
    {
      section: 'badge',
      accessor: c => c.customerStatus?.statusName ?? '—',
      icon: 'fa-tag',
      className: () => 'bg-blue-100 text-blue-700',
    },
    {
      section: 'footer',
      accessor: c => `Created: ${this.formatHelper(c.createdDate)}`,
      icon: 'fa-calendar-plus',
    },
    {
      section: 'footer',
      accessor: c => `Updated: ${this.formatHelper(c.lastUpdatedOn)}`,
      icon: 'fa-clock',
    },
  ];

  shipperIdSelector = (c: GetCustomerDto) => c.customerId;

  constructor(
    private customerService: CustomerService,
    private customerStatusesService: CustomerStatusesService,
    private countryService: CountryService,
    private datePipe: DatePipe,
    private router: Router,
    private dialog: MatDialog,
    private userService: UserService
  ) { }

  ngOnInit(): void {
    this.userService.currentUser$.pipe(takeUntil(this.destroy$)).subscribe(() => {
      this.shipperActions = { ...this.shipperActions, delete: this.userService.hasRole('Accountant') };
    });

    this.loadFilterOptions();

    // sync reactive store
    this.customerService.customers$
      .pipe(takeUntil(this.destroy$))
      .subscribe(c => (this.shippers = c));

    this.customerService.totalCount$
      .pipe(takeUntil(this.destroy$))
      .subscribe(t => (this.totalCount = t));

    this.customerService.loading$
      .pipe(takeUntil(this.destroy$))
      .subscribe(l => (this.loading = l));

    // query stream
    this.query$
      .pipe(
        debounceTime(250),
        distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b)),
        switchMap(q => {
          const params = createDefaultQueryParams<CustomerQueryParameters>({
            pageNumber: this.pageIndex + 1,
            pageSize: this.pageSize,
            sortBy: this.sortField,
            sortDirection: this.sortDirection,
            searchTerm: this.searchTerm,
            ...q,
          });

          return this.customerService.getPagedShippers(params);

          // return this.customerService.getPagedCustomers(params);
        }),
        takeUntil(this.destroy$)
      )
      .subscribe();

    // initial load
    this.query$.next({});
  }

  loadFilterOptions(): void {
    this.customerStatusesService.getAllCustomerStatuses().subscribe(statuses => {
      const f = this.filters.find(x => x.key === 'customerStatusId');
      if (f) f.options = statuses.map(s => ({ label: s.statusName, value: s.customerStatusId }));
    });

    this.countryService.getAllCountries().subscribe(countries => {
      const f = this.filters.find(x => x.key === 'countryId');
      if (f) f.options = countries.map(c => ({ label: c.countryName, value: c.countryId }));
    });
  }

  onFilterChanged(f: Record<string, any>) {
    this.pageIndex = 0;
    this.query$.next(f);
  }

  // onSearchChanged(term: string) {
  //   this.searchTerm = term;
  //   this.pageIndex = 0;
  //   this.query$.next({ ...this.query$.value });
  // }

  // onSortChanged(sort: { field: string; direction: 'asc' | 'desc' }) {
  //   this.sortField = sort.field;
  //   this.sortDirection = sort.direction;
  //   this.query$.next({ ...this.query$.value });
  // }

  onSearchChanged(term: string) {
    this.searchTerm = term;
    this.pageIndex = 0;
    this.query$.next({ ...this.query$.value, __pageTick: Date.now() });
  }

  onSortChanged(sort: { field: string; direction: 'asc' | 'desc' }) {
    this.sortField = sort.field;
    this.sortDirection = sort.direction;
    this.query$.next({ ...this.query$.value, __pageTick: Date.now() });
  }

  onPageChanged(p: { pageNumber: number; pageSize: number }) {
    this.pageIndex = p.pageNumber - 1;
    this.pageSize = p.pageSize;
    // this.query$.next({ ...this.query$.value });
    this.query$.next({
      ...this.query$.value,
      __pageTick: Date.now()
    });
  }

  onShipperClick(customerId: number): void {
    this.router.navigate(['/customers/view', customerId]);
  }

  onToggleView(v: 'table' | 'card') {
    this.viewMode = v;
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  onCreateClicked(): void {
    this.router.navigate(['/customers/create']);
  }

  onEditShipper(customer: GetCustomerDto) {
    this.router.navigate(['/customers/edit', customer.customerId]);
  }

  onDeleteShipper(shipper: GetCustomerDto): void {
    const ref = this.dialog.open(DeleteConfirmationComponent, {
      data: {
        entityType: 'Shipper',
        entityName: shipper.name ?? `#${shipper.customerId}`
      },
      panelClass: 'rounded-dialog'
    });

    ref.afterClosed().subscribe((confirmed: boolean) => {
      if (!confirmed) return;
      this.customerService.deleteCustomer(shipper.customerId).subscribe(() => {
        this.customerService.invalidateCache();
        this.query$.next({ ...this.query$.value, __pageTick: Date.now() });
      });
    });
  }

  onSelectionChanged(selected: GetCustomerDto[]) {
    console.log("Selected rows:", selected);
    // Here you can enable bulk delete, export, assign, etc.
  }

  getPrimaryEmail(customer: GetCustomerDto): string {
    const email = customer.emails?.find(item => item.isPrimary) ?? customer.emails?.[0];
    return email?.emailAddress ?? 'N/A';
  }

  getPrimaryPhone(customer: GetCustomerDto): string {
    const phone = customer.phones?.find(item => item.isPrimary) ?? customer.phones?.[0];
    return phone?.number ?? 'N/A';
  }

  getPrimaryCountry(customer: GetCustomerDto): string {
    const address = customer.addresses?.find(item => item.isPrimary) ?? customer.addresses?.[0];
    return address?.countryName ?? 'N/A';
  }

  private formatHelper(d?: string | Date): string {
    if (!d) return '—';
    return new Intl.DateTimeFormat(undefined, {
      month: 'short',
      day: 'numeric',
      year: 'numeric',
      hour: 'numeric',
      minute: '2-digit',
    }).format(new Date(d));
  }
}