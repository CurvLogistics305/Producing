import { DatePipe } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { MatTooltipModule } from '@angular/material/tooltip';
import { Router } from '@angular/router';
import { BehaviorSubject, Subject, debounceTime, distinctUntilChanged, switchMap, takeUntil } from 'rxjs';
import { UserService } from 'src/services/shared/user.service';
import { GetCustomerDto } from 'src/DTOs/customers/getCustomerDto';
import { CustomerQueryParameters } from 'src/DTOs/customers/queryParameters/customerQueryParameters';
import { CountryService } from 'src/services/components/contactInfo/country.service';
import { CustomerStatusesService } from 'src/services/components/customers/customer-status.service';
import { CustomerService } from 'src/services/components/customers/customer.service';
import { createDefaultQueryParams } from 'src/utilities/queryUtils/query-utils';
import { EntityListComponent } from '../shared/list/entity-list/entity-list.component';
import { DeleteConfirmationComponent } from '../shared/modals/delete-confirmation/delete-confirmation.component';
import { CardSectionDef } from '../shared/types/card.types';
import { EntityActionsConfig } from '../shared/types/entity-actions-config.types';
import { FilterConfig } from '../shared/types/filter.types';
import { TableColumnDef } from '../shared/types/table.types';

@Component({
  standalone: true,
  imports: [
    MatTooltipModule,
    EntityListComponent,
    FormsModule
  ],
  selector: 'app-customers',
  templateUrl: './customers.component.html',
  styleUrls: ['./customers.component.css'],
})
export class CustomersComponent implements OnInit, OnDestroy {
  private readonly destroy$ = new Subject<void>();
  private readonly query$ = new BehaviorSubject<Record<string, unknown>>({});

  customers: GetCustomerDto[] = [];
  totalCount = 0;
  loading = false;

  viewMode: 'table' | 'card' = 'table';

  searchTerm = '';
  pageIndex = 0;
  pageSize = 10;
  sortField = 'createdDate';
  sortDirection: 'asc' | 'desc' = 'desc';

  customerActions: EntityActionsConfig = {
    view: true,
    edit: true,
    delete: false,
    builder: false,
    print: false
  };

  filters: FilterConfig[] = [
    { key: 'name', label: 'Name', type: 'text' },
    { key: 'customerStatusId', label: 'Status', type: 'dropdown', options: [] },
  ];

  columns: TableColumnDef[] = [
    { field: 'name', label: 'Customer Name', sortable: true, isLink: true },
    {
      field: 'email',
      label: 'Email',
      accessor: customer => this.getPrimaryEmail(customer),
    },
    {
      field: 'phone',
      label: 'Phone',
      accessor: customer => this.getPrimaryPhone(customer),
    },
    {
      field: 'country',
      label: 'Country',
      accessor: customer => this.getPrimaryCountry(customer),
    },
    {
      field: 'status',
      label: 'Status',
      sortable: true,
      accessor: customer => customer.customerStatus?.statusName ?? 'N/A',
    },
    {
      field: 'createdBy',
      label: 'Created By',
      sortable: true,
      accessor: customer => customer.createdBy ? `${customer.createdBy.firstName} ${customer.createdBy.lastName}` : '-',
    },
    {
      field: 'createdDate',
      label: 'Created',
      sortable: true,
      accessor: customer => this.datePipe.transform(customer.createdDate, 'M/d/yyyy, h:mm a') ?? '-',
    },
    {
      field: 'updatedBy',
      label: 'Updated By',
      sortable: true,
      accessor: customer => customer.updatedBy ? `${customer.updatedBy.firstName} ${customer.updatedBy.lastName}` : '-',
    },
    {
      field: 'lastUpdatedOn',
      label: 'Updated',
      sortable: true,
      accessor: customer => this.datePipe.transform(customer.lastUpdatedOn, 'M/d/yyyy, h:mm a') ?? '-',
    },
    {
      field: 'actions',
      label: 'Options',
      sortable: false,
    }
  ];

  private readonly statusClassById = new Map<number, string>();
  private readonly countryNameById = new Map<number, string>();

  private readonly statusPalette = [
    'bg-emerald-100 text-emerald-700',
    'bg-amber-100 text-amber-700',
    'bg-blue-100 text-blue-700',
    'bg-purple-100 text-purple-700',
    'bg-rose-100 text-rose-700',
    'bg-cyan-100 text-cyan-700',
    'bg-lime-100 text-lime-700',
    'bg-gray-100 text-gray-700',
  ];

  customerIdSelector = (customer: GetCustomerDto) => customer.customerId;

  cardSections: CardSectionDef<GetCustomerDto>[] = [
    {
      section: 'header',
      accessor: customer => customer.name || `Customer #${customer.customerId}`
    },
    {
      section: 'badge',
      accessor: customer => customer.customerStatus?.statusName ?? 'N/A',
      className: customer => this.statusClassById.get(customer.customerStatusId) ?? 'bg-gray-100 text-gray-700',
      icon: 'fa-tag'
    },
    {
      section: 'body',
      type: 'pair',
      label: 'Email',
      icon: 'fa-envelope',
      value: customer => this.getPrimaryEmail(customer)
    },
    {
      section: 'body',
      type: 'pair',
      label: 'Phone',
      icon: 'fa-phone',
      value: customer => this.getPrimaryPhone(customer)
    },
    {
      section: 'body',
      type: 'pair',
      label: 'Country',
      icon: 'fa-flag',
      value: customer => this.getPrimaryCountry(customer)
    },
    {
      section: 'footer',
      type: 'pair',
      label: 'Created',
      icon: 'fa-calendar-plus',
      value: customer => this.formatDate(customer.createdDate)
    },
    {
      section: 'footer',
      type: 'pair',
      label: 'Updated',
      icon: 'fa-clock',
      value: customer => this.formatDate(customer.lastUpdatedOn)
    },
  ];

  constructor(
    private readonly customerService: CustomerService,
    private readonly customerStatusesService: CustomerStatusesService,
    private readonly countryService: CountryService,
    private readonly datePipe: DatePipe,
    private readonly router: Router,
    private readonly dialog: MatDialog,
    private readonly userService: UserService
  ) { }

  ngOnInit(): void {
    this.userService.currentUser$.pipe(takeUntil(this.destroy$)).subscribe(() => {
      this.customerActions = { ...this.customerActions, delete: this.userService.hasRole('Accountant') };
    });

    this.loadFilterOptions();
    this.bindStore();
    this.bindQuery();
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
    this.query$.next({
      ...this.query$.value,
      __pageTick: Date.now()
    });
  }

  onCreateClicked(): void {
    this.router.navigate(['/customers/create']);
  }

  onEditCustomer(customer: GetCustomerDto): void {
    this.router.navigate(['/customers/edit', customer.customerId]);
  }

  onDeleteCustomer(customer: GetCustomerDto): void {
    const ref = this.dialog.open(DeleteConfirmationComponent, {
      data: {
        entityType: 'Customer',
        entityName: customer.name ?? `#${customer.customerId}`
      },
      panelClass: 'rounded-dialog'
    });

    ref.afterClosed().subscribe((confirmed: boolean) => {
      if (!confirmed) {
        return;
      }

      this.customerService.deleteCustomer(customer.customerId).subscribe(() => {
        this.customerService.invalidateCache();
        this.query$.next({ ...this.query$.value, __pageTick: Date.now() });
      });
    });
  }

  onCustomerClick(customerId: number): void {
    this.router.navigate(['/customers/view', customerId]);
  }

  onSelectionChanged(selected: GetCustomerDto[]): void {
    console.log('Selected rows:', selected);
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
    const countryId = address?.countryId;

    if (!countryId) {
      return 'N/A';
    }

    return this.countryNameById.get(countryId) ?? 'N/A';
  }

  formatDate(value?: string | Date | null): string {
    if (!value) {
      return '-';
    }

    const date = typeof value === 'string' ? new Date(value) : value;
    if (Number.isNaN(date.getTime())) {
      return '-';
    }

    return new Intl.DateTimeFormat(undefined, {
      month: 'short',
      day: 'numeric',
      year: 'numeric',
      hour: 'numeric',
      minute: '2-digit'
    }).format(date);
  }

  private bindStore(): void {
    this.customerService.customers$
      .pipe(takeUntil(this.destroy$))
      .subscribe(customers => (this.customers = customers));

    this.customerService.totalCount$
      .pipe(takeUntil(this.destroy$))
      .subscribe(total => (this.totalCount = total));

    this.customerService.loading$
      .pipe(takeUntil(this.destroy$))
      .subscribe(loading => (this.loading = loading));
  }

  private bindQuery(): void {
    this.query$
      .pipe(
        debounceTime(300),
        distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b)),
        switchMap(query => {
          const params = createDefaultQueryParams<CustomerQueryParameters>({
            searchTerm: this.searchTerm,
            pageNumber: this.pageIndex + 1,
            pageSize: this.pageSize,
            sortBy: this.sortField,
            sortDirection: this.sortDirection,
            name: `${query['name'] ?? ''}`,
            taxId: `${query['taxId'] ?? ''}`,
            customerStatusId: query['customerStatusId'] as number | undefined,
          });

          return this.customerService.getPagedCustomers(params);
        }),
        takeUntil(this.destroy$)
      )
      .subscribe();
  }

  private loadFilterOptions(): void {
    this.customerStatusesService.getAllCustomerStatuses().subscribe(statuses => {
      const statusFilter = this.filters.find(filter => filter.key === 'customerStatusId');
      if (statusFilter) {
        statusFilter.options = statuses.map(status => ({
          label: status.statusName,
          value: status.customerStatusId,
        }));
      }

      [...statuses]
        .sort((a, b) => a.statusName.localeCompare(b.statusName, undefined, { sensitivity: 'base' }))
        .forEach((status, index) => {
          this.statusClassById.set(
            status.customerStatusId,
            this.statusPalette[index % this.statusPalette.length]
          );
        });
    });

    this.countryService.getAllCountries().subscribe(countries => {
      this.countryNameById.clear();
      countries.forEach(country => this.countryNameById.set(country.countryId, country.countryName));
    });
  }
}
