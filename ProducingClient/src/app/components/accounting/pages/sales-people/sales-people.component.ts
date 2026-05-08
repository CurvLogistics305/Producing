import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, ChangeDetectorRef, Component, OnDestroy, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { Router, RouterModule } from '@angular/router';
import { BehaviorSubject, debounceTime, distinctUntilChanged, forkJoin, Subject, switchMap, takeUntil } from 'rxjs';
import { CommonModule } from '@angular/common';
import { EntityListComponent } from 'src/app/components/shared/list/entity-list/entity-list.component';
import { CardSectionDef } from 'src/app/components/shared/types/card.types';
import { EntityActionsConfig } from 'src/app/components/shared/types/entity-actions-config.types';
import { FilterConfig } from 'src/app/components/shared/types/filter.types';
import { TableColumnDef } from 'src/app/components/shared/types/table.types';
import { FinancialQueryParameters } from 'src/DTOs/accounting/financialReports/financialQueryParameters';
import { SalesPerformanceRowDto } from 'src/DTOs/accounting/financialReports/salesPerformanceRowDto';
import { SalesPersonTeamStatsDto } from 'src/DTOs/accounting/salesPeople/salesPersonTeamStatsDto';
import { GetUserDto } from 'src/DTOs/user/getUserDto';
import { UserService } from 'src/services/shared/user.service';
import { AccountingService } from '../../services/accounting.service';
import { createDefaultQueryParams } from 'src/utilities/queryUtils/query-utils';
import { SalesPeopleQueryParameters } from './queryParameters/salesPeopleQueryParameters';

@Component({
  selector: 'app-sales-people',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.Default,
  imports: [
    CommonModule,
    FormsModule,
    MatTooltipModule,
    MatButtonModule,
    MatProgressSpinnerModule,
    RouterModule,
    EntityListComponent
  ],
  templateUrl: './sales-people.component.html',
  styleUrl: './sales-people.component.css'
})
export class SalesPeopleComponent implements OnInit, OnDestroy {

  private readonly cdr = inject(ChangeDetectorRef);
  private readonly accountingService = inject(AccountingService);

  private query$ = new BehaviorSubject<Record<string, any>>({});
  private destroy$ = new Subject<void>();

  userIdSelector = (u: GetUserDto) => u.userId;

  salesPeople: GetUserDto[] = [];
  totalCount = 0;
  loading = false;

  viewMode: 'table' | 'card' = 'table';
  sortField = 'createdAt';
  sortDirection: 'asc' | 'desc' = 'desc';
  searchTerm = '';
  pageIndex = 0;
  pageSize = 10;

  // Analytics state
  analyticsLoading = false;
  salesPerf: SalesPerformanceRowDto[] = [];
  teamStats: SalesPersonTeamStatsDto[] = [];
  activePeriod: 'month' | 'quarter' | 'year' | 'all' = 'year';

  salesPeopleActions: EntityActionsConfig = {
    view: true,
    edit: true,
    delete: false
  };

  filters: FilterConfig[] = [
    { key: 'firstName', label: 'First Name', type: 'text' },
    { key: 'lastName', label: 'Last Name', type: 'text' },
    { key: 'email', label: 'Email', type: 'text' },
    { key: 'isActive', label: 'Active', type: 'boolean' }
  ];

  columns: TableColumnDef[] = [
    {
      field: 'fullName',
      label: 'Name',
      accessor: (u) => `${u.firstName} ${u.lastName}`,
      sortable: true,
      isLink: true
    },
    { field: 'email', label: 'Email', accessor: (u) => u.email ?? '—', sortable: true },
    { field: 'title', label: 'Title', accessor: (u) => u.title ?? '—' },
    {
      field: 'commissionRate',
      label: 'Commission',
      accessor: (u) => u.commissionRate != null ? `${(u.commissionRate * 100).toFixed(2)}%` : '—',
      sortable: true
    },
    { field: 'isActive', label: 'Status', accessor: (u) => (u.isActive ? 'Active' : 'Inactive') },
    {
      field: 'createdAt',
      label: 'Created',
      accessor: (u) => this.datePipe.transform(u.createdAt, 'short') ?? '—',
      sortable: true
    },
    { field: 'actions', label: 'Options' }
  ];

  cardSections: CardSectionDef<GetUserDto>[] = [
    { section: 'header', type: 'text', accessor: u => `${u.firstName} ${u.lastName}`, className: 'text-lg font-semibold' },
    { section: 'header', type: 'image', accessor: u => u.avatarUrl || 'assets/avatar/user.png', className: 'w-20 h-20 rounded-full' },
    {
      section: 'badge', type: 'badge',
      accessor: u => u.isActive ? 'Active' : 'Inactive',
      className: u => u.isActive ? 'bg-emerald-100 text-emerald-700' : 'bg-gray-100 text-gray-700'
    },
    { section: 'body', type: 'pair', label: 'Email', accessor: u => u.email ?? '—' },
    { section: 'body', type: 'pair', label: 'Title', accessor: u => u.title ?? '—' },
    {
      section: 'body', type: 'pair', label: 'Commission',
      accessor: u => u.commissionRate != null ? `${(u.commissionRate * 100).toFixed(2)}%` : '—'
    }
  ];

  constructor(
    private userService: UserService,
    private router: Router,
    private datePipe: DatePipe
  ) { }

  ngOnInit(): void {
    this.userService.salesPeople$.pipe(takeUntil(this.destroy$)).subscribe(x => this.salesPeople = x);
    this.userService.salesPeopleCount$.pipe(takeUntil(this.destroy$)).subscribe(x => this.totalCount = x);
    this.userService.salesPeopleLoading$.pipe(takeUntil(this.destroy$)).subscribe(x => this.loading = x);

    this.query$.pipe(
      debounceTime(300),
      distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b)),
      switchMap(q => {
        const params = createDefaultQueryParams<SalesPeopleQueryParameters>({
          pageNumber: this.pageIndex + 1,
          pageSize: this.pageSize,
          sortBy: this.sortField,
          sortDirection: this.sortDirection,
          searchTerm: this.searchTerm,
          ...q
        });
        return this.userService.getPagedSalesPeople(params);
      }),
      takeUntil(this.destroy$)
    ).subscribe();

    this.query$.next({});
    this.loadAnalytics();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadAnalytics(): void {
    this.analyticsLoading = true;

    const params: FinancialQueryParameters = this.buildPeriodParams();

    forkJoin({
      report: this.accountingService.getFinancialReport(params),
      teamStats: this.accountingService.getSalesPersonTeamStats()
    }).pipe(takeUntil(this.destroy$)).subscribe({
      next: ({ report, teamStats }) => {
        this.salesPerf = report.salesPerformance;
        this.teamStats = teamStats;
        this.analyticsLoading = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.analyticsLoading = false;
        this.cdr.markForCheck();
      }
    });
  }

  setPeriod(period: 'month' | 'quarter' | 'year' | 'all'): void {
    this.activePeriod = period;
    this.loadAnalytics();
  }

  private buildPeriodParams(): FinancialQueryParameters {
    const now = new Date();
    const fmt = (d: Date) => d.toISOString().slice(0, 10);
    const today = fmt(now);

    switch (this.activePeriod) {
      case 'month':
        return { dateFrom: fmt(new Date(now.getFullYear(), now.getMonth(), 1)), dateTo: today };
      case 'quarter': {
        const q = Math.floor(now.getMonth() / 3);
        return { dateFrom: fmt(new Date(now.getFullYear(), q * 3, 1)), dateTo: today };
      }
      case 'year':
        return { dateFrom: `${now.getFullYear()}-01-01`, dateTo: today };
      case 'all':
      default:
        return { dateFrom: null, dateTo: null };
    }
  }

  marginClass(pct: number): string {
    if (pct >= 20) return 'badge-green';
    if (pct >= 10) return 'badge-amber';
    return 'badge-red';
  }

  lossRowClass(pct: number): string {
    if (pct >= 30) return 'row-red';
    if (pct >= 15) return 'row-amber';
    return '';
  }

  totalOrdersFor(salesPersonId: string): number | null {
    return this.teamStats.find(s => s.salesPersonId === salesPersonId)?.totalOrderCount ?? null;
  }

  aloneOrdersFor(salesPersonId: string): number | null {
    return this.teamStats.find(s => s.salesPersonId === salesPersonId)?.aloneOrderCount ?? null;
  }

  participatingFor(salesPersonId: string): number | null {
    return this.teamStats.find(s => s.salesPersonId === salesPersonId)?.participatingOrderCount ?? null;
  }

  voidedFor(salesPersonId: string): number | null {
    return this.teamStats.find(s => s.salesPersonId === salesPersonId)?.voidedCount ?? null;
  }

  cancelledFor(salesPersonId: string): number | null {
    return this.teamStats.find(s => s.salesPersonId === salesPersonId)?.cancelledCount ?? null;
  }

  get flaggedTeamStats(): SalesPersonTeamStatsDto[] {
    return this.teamStats.filter(s => s.voidedCount > 0 || s.cancelledCount > 0);
  }

  onSearchChanged(term: string) { this.searchTerm = term; this.pageIndex = 0; this.query$.next({ ...this.query$.value }); }
  onFilterChanged(f: Record<string, any>) { this.pageIndex = 0; this.query$.next(f); }
  onSortChanged(sort: { field: string; direction: 'asc' | 'desc' }) { this.sortField = sort.field; this.sortDirection = sort.direction; this.query$.next({ ...this.query$.value }); }
  onPageChanged(p: { pageNumber: number; pageSize: number }) { this.pageIndex = p.pageNumber - 1; this.pageSize = p.pageSize; this.query$.next({ ...this.query$.value, __pageTick: Date.now() }); }
  onToggleView(mode: 'table' | 'card') { this.viewMode = mode; }
  onSalesPersonClick(userId: string) { this.router.navigate(['/accounting/sales-people', userId]); }
  onEditSalesPerson(userId: string) { this.router.navigate(['/accounting/sales-people', userId]); }
  onCreateClicked() { }
  onSelectionChanged(_selected: GetUserDto[]) { }
}
