import { Component, OnDestroy, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Subject, BehaviorSubject, takeUntil, debounceTime, distinctUntilChanged, switchMap } from 'rxjs';
import { UserService } from 'src/services/shared/user.service';
import { GetCustomerCreditApplicationDto } from 'src/DTOs/customers/customerCredit/getCustomerCreditApplicationDto';
import { CreditApplicationQueryParameters } from 'src/DTOs/customers/customerCredit/queryParameters/creditApplicationQueryParameters';
import { createDefaultQueryParams } from 'src/utilities/queryUtils/query-utils';
import { CardSectionDef } from '../../shared/types/card.types';
import { FilterConfig } from '../../shared/types/filter.types';
import { TableColumnDef } from '../../shared/types/table.types';
import { CustomerCreditApplicationsService } from 'src/services/components/customers/customerCredit/customer-credit-applications.service';
import { CustomerCreditStatusesService } from 'src/services/components/customers/customerCredit/customer-credit-statuses.service';
import { CommonModule, DatePipe } from '@angular/common';
import { EntityListComponent } from '../../shared/list/entity-list/entity-list.component';
import { EntityActionsConfig } from '../../shared/types/entity-actions-config.types';
import { MatDialog } from '@angular/material/dialog';
import { DeleteConfirmationComponent } from '../../shared/modals/delete-confirmation/delete-confirmation.component';

@Component({
  standalone: true,
  selector: 'app-customer-credit-applications',
  imports: [
    CommonModule,
    EntityListComponent
  ],
  providers: [DatePipe],
  templateUrl: './customer-credit-applications.component.html',
  styleUrl: './customer-credit-applications.component.css'
})
export class CustomerCreditApplicationsComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();
  private query$ = new BehaviorSubject<Record<string, any>>({});

  applications: GetCustomerCreditApplicationDto[] = [];
  totalCount = 0;
  loading = false;

  viewMode: 'table' | 'card' = 'table';

  searchTerm = '';
  pageIndex = 0;
  pageSize = 10;
  sortField = 'applicationDate';
  sortDirection: 'asc' | 'desc' = 'desc';

  creditApplicationActions: EntityActionsConfig = {
    view: true,
    edit: true,
    delete: false,
    builder: false,
    print: false
  };

  filters: FilterConfig[] = [
    { key: 'searchTerm', label: 'Search', type: 'text' },
    {
      key: 'creditStatusId',
      label: 'Status',
      type: 'dropdown',
      options: [],
    },
    {
      key: 'applicationDate',
      label: 'Application Date',
      type: 'date-range',
    },
  ];

  columns: TableColumnDef[] = [
    {
      field: 'customerCreditApplicationId',
      label: 'Application #',
      sortable: true,
      isLink: true
    },
    {
      field: 'customerName',
      label: 'Customer',
      sortable: true,
      isLink: false,
      accessor: (a) => a.customer?.name ?? '—',
    },
    {
      field: 'customerCreditStatus',
      label: 'Status',
      accessor: (a) => a.customerCreditStatus?.name ?? '—',
    },
    {
      field: 'applicationDate',
      label: 'Applied On',
      sortable: true,
      accessor: (a) => this.datePipe.transform(a.applicationDate, 'M/d/yyyy, h:mm a') ?? '—',
    },
    {
      field: 'creditAmountRequested',
      label: 'Credit Requested',
      sortable: true,
      accessor: (a) => (a.creditAmountRequested ?? 0).toLocaleString(),
    },
    {
      field: 'documentAttached',
      label: 'Document',
      accessor: (a) => (a.documentId ? 'Yes' : 'No'),
    },
    {
      field: 'createdBy',
      label: 'Created By',
      accessor: (a) => a.createdBy ? `${a.createdBy.firstName} ${a.createdBy.lastName}` : '-',
    },
    {
      field: 'createdDate',
      label: 'Created',
      sortable: true,
      accessor: (a) => this.datePipe.transform(a.createdDate, 'M/d/yyyy, h:mm a') ?? '—',
    },
    {
      field: 'updatedBy',
      label: 'Updated By',
      accessor: (a) => a.updatedBy ? `${a.updatedBy.firstName} ${a.updatedBy.lastName}` : '-',
    },
    {
      field: 'lastUpdatedOn',
      label: 'Updated',
      sortable: true,
      accessor: (a) => this.datePipe.transform(a.lastUpdatedOn, 'M/d/yyyy, h:mm a') ?? '—',
    },
    {
      field: 'actions',
      label: 'Options',
      sortable: false,
    }
  ];

  cardSections: CardSectionDef<GetCustomerCreditApplicationDto>[] = [

    // Header
    {
      section: 'header',
      accessor: (a) => `Application #${a.customerCreditApplicationId}`,//a.customer ||
      type: 'text',
    },
    // Badge = Status
    {
      section: 'badge',
      accessor: (a) => a.customerCreditStatus?.name ?? 'No status',
      type: 'badge',
      className: (_) => 'bg-blue-100 text-blue-700',
      icon: 'fa-tag',
    },
    // Body
    {
      section: 'body',
      type: 'pair',
      label: 'Company',
      accessor: (a) => a.companyName ?? '—',
    },
    {
      section: 'body',
      type: 'pair',
      label: 'Applied On',
      accessor: (a) =>
        a.applicationDate ? new Date(a.applicationDate).toLocaleDateString() : '—',
    },
    {
      section: 'body',
      type: 'pair',
      label: 'Credit Requested',
      accessor: (a) => (a.creditAmountRequested ?? 0).toLocaleString(),
    },
    {
      section: 'body',
      type: 'pair',
      label: 'Monthly Purchases',
      accessor: (a) => (a.estimatedMonthlyPurchases ?? 0).toLocaleString(),
    },
    {
      section: 'body',
      type: 'pair',
      label: 'Document',
      accessor: (a) => (a.documentId ? 'Attached' : 'None'),
    },
    // Footer meta
    {
      section: 'footer',
      accessor: (a) =>
        a.createdDate
          ? `Created: ${new Date(a.createdDate).toLocaleString()}`
          : 'Created: —',
      icon: 'fa-calendar-plus',
    },
  ];

  applicationIdSelector = (a: GetCustomerCreditApplicationDto) =>
    a.customerCreditApplicationId;

  constructor(
    private creditApplicationService: CustomerCreditApplicationsService,
    private creditStatusesService: CustomerCreditStatusesService,
    private datePipe: DatePipe,
    private router: Router,
    private dialog: MatDialog,
    private userService: UserService
  ) { }

  ngOnInit(): void {
    this.userService.currentUser$.pipe(takeUntil(this.destroy$)).subscribe(() => {
      this.creditApplicationActions = { ...this.creditApplicationActions, delete: this.userService.hasRole('Accountant') };
    });

    this.loadFilterOptions();

    this.creditApplicationService.applications$
      .pipe(takeUntil(this.destroy$))
      .subscribe((apps) => (this.applications = apps));

    this.creditApplicationService.totalCount$
      .pipe(takeUntil(this.destroy$))
      .subscribe((t) => (this.totalCount = t));

    this.creditApplicationService.loading$
      .pipe(takeUntil(this.destroy$))
      .subscribe((l) => (this.loading = l));

    this.query$
      .pipe(
        debounceTime(300),
        distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b)),
        switchMap((q) => {
          const params = createDefaultQueryParams<CreditApplicationQueryParameters>({
            pageNumber: this.pageIndex + 1,
            pageSize: this.pageSize,
            sortBy: this.sortField,
            sortDirection: this.sortDirection,
            searchTerm: this.searchTerm,
            ...q,
          });
          return this.creditApplicationService.getPaged(params);
        }),
        takeUntil(this.destroy$)
      )
      .subscribe();

    this.query$.next({});
  }

  loadFilterOptions(): void {
    this.creditStatusesService.getAll().subscribe((statuses) => {
      const statusFilter = this.filters.find((f) => f.key === 'creditStatusId');
      if (statusFilter) {
        statusFilter.options = statuses.map((s) => ({
          label: s.name,
          value: s.customerCreditStatusId,
        }));
      }
    });
  }

  onToggleView(mode: 'table' | 'card') {
    this.viewMode = mode;
  }

  onSearchChanged(term: string) {
    this.searchTerm = term;
    this.pageIndex = 0;
    this.query$.next({ ...this.query$.value });
  }

  onFilterChanged(f: Record<string, any>) {
    this.pageIndex = 0;
    this.query$.next(this.expandDateRanges(f));
  }

  private expandDateRanges(filters: Record<string, any>): Record<string, any> {
    const result: Record<string, any> = {};
    for (const [key, value] of Object.entries(filters)) {
      if (value && typeof value === 'object' && ('from' in value || 'to' in value)) {
        if (value.from) result[`${key}From`] = value.from;
        if (value.to) result[`${key}To`] = value.to;
      } else {
        result[key] = value;
      }
    }
    return result;
  }

  onSortChanged(sort: { field: string; direction: 'asc' | 'desc' }) {
    this.sortField = sort.field;
    this.sortDirection = sort.direction;
    this.query$.next({ ...this.query$.value, __sortTick: Date.now() });
  }

  // onPageChanged(p: { pageNumber: number; pageSize: number }) {
  //   this.pageIndex = p.pageNumber - 1;
  //   this.pageSize = p.pageSize;
  //   this.query$.next({ ...this.query$.value });
  // }
  onPageChanged(p: { pageNumber: number; pageSize: number }) {
    this.pageIndex = p.pageNumber - 1;
    this.pageSize = p.pageSize;

    this.query$.next({
      ...this.query$.value,
      __pageTick: Date.now()
    });
  }

  onCreateClicked(): void {
    this.router.navigate(['/customers/credit-applications/create']);
  }

  onEditApplication(app: GetCustomerCreditApplicationDto) {
    this.router.navigate(
      ['/customers/credit-applications', app.customerCreditApplicationId],
      { queryParams: { mode: 'edit' } }
    );
  }

  onApplicationClick(app: GetCustomerCreditApplicationDto) {
    this.router.navigate(['customers/credit-applications', app.customerCreditApplicationId]);
  }

  onDeleteCreditApplication(app: GetCustomerCreditApplicationDto): void {
    const ref = this.dialog.open(DeleteConfirmationComponent, {
      data: {
        entityType: 'Credit Application',
        entityName: `#${app.customerCreditApplicationId}${app.companyName ? ' — ' + app.companyName : ''}`
      },
      panelClass: 'rounded-dialog'
    });

    ref.afterClosed().subscribe((confirmed: boolean) => {
      if (!confirmed) return;
      this.creditApplicationService.deleteCreditApplication(app.customerCreditApplicationId).subscribe(() => {
        this.creditApplicationService.invalidateCache();
        this.query$.next({ ...this.query$.value, __pageTick: Date.now() });
      });
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}