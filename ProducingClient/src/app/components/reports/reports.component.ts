import { Component, OnDestroy, OnInit } from '@angular/core';
import { EntityListComponent } from '../shared/list/entity-list/entity-list.component';
import { CommonModule, DatePipe } from '@angular/common';
import { Router } from '@angular/router';
import { Subject, BehaviorSubject, debounceTime, distinctUntilChanged, switchMap, catchError, of, takeUntil } from 'rxjs';
import { GetReportDto } from 'src/DTOs/reports/getReportDto';
import { PaginatedResult } from 'src/models/global/responses/paginatedResult';
import { ReportService } from 'src/services/components/reports/report.service';
import { createDefaultQueryParams } from 'src/utilities/queryUtils/query-utils';
import { CardSectionDef, CardMeta } from '../shared/types/card.types';
import { FilterConfig } from '../shared/types/filter.types';
import { TableColumnDef } from '../shared/types/table.types';
import { ReportQueryParameters } from 'src/DTOs/reports/queryParameters/reportQueryParameters';
import { FormsModule } from '@angular/forms';
import { EntityActionsConfig } from '../shared/types/entity-actions-config.types';

@Component({
  selector: 'app-reports',
  standalone: true,
  imports: [EntityListComponent],
  templateUrl: './reports.component.html',
  styleUrl: './reports.component.css',
  providers: [DatePipe]
})
export class ReportsComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();
  private query$ = new BehaviorSubject<Record<string, any>>({});

  reports: GetReportDto[] = [];
  totalCount = 0;
  loading = false;

  viewMode: 'table' | 'card' = 'table';

  searchTerm = '';
  pageIndex = 0;
  pageSize = 10;
  sortField = 'createdDate';
  sortDirection: 'asc' | 'desc' = 'desc';

  reportActions: EntityActionsConfig = {
    view: true,
    edit: true,
    delete: true,
    builder: true,
    print: true
  };

  /** ========== FILTER CONFIG ========== */
  filters: FilterConfig[] = [
    { key: 'title', label: 'Title', type: 'text' },
    { key: 'category', label: 'Category', type: 'dropdown', options: [] },
    { key: 'createdBy', label: 'Author', type: 'text' },
    { key: 'createdDateFrom', label: 'From Date:', type: 'date-range' },
    { key: 'createdDateTo', label: 'To Date:', type: 'date-range' }
  ];

  /** ========== TABLE COLUMNS ========== */
  columns: TableColumnDef[] = [
    { field: 'title', label: 'Title', sortable: true, isLink: true },
    { field: 'category', label: 'Category', sortable: true },
    {
      field: 'format',
      label: 'Format',
      accessor: (r) => r.format?.toUpperCase() ?? '—',
    },
    {
      field: 'createdBy',
      label: 'Created By',
      accessor: (r) => r.createdBy?.fullName ?? '—',
    },
    {
      field: 'createdDate',
      label: 'Created Date',
      sortable: true,
      accessor: (r) => this.datePipe.transform(r.createdDate, 'short') ?? '—',
    },
    {
      field: 'actions',
      label: 'Options',
      sortable: false,
    },
  ];

  /** ========== CARD CONFIG ========== */
  cardSections: CardSectionDef<GetReportDto>[] = [
    { section: 'header', accessor: r => r.name || `Report #${r.reportId}` },
    {
      section: 'badge',
      accessor: r => r.category ?? '—',
      className: () => 'bg-blue-100 text-blue-700',
    },
    { section: 'body', accessor: r => `Format: ${r.outputType}`, icon: 'fa-file' },
    { section: 'body', accessor: r => `Created By: ${r.createdBy?.firstName ?? '—'} ${r.createdBy?.lastName ?? '—'}`, icon: 'fa-user' },
    { section: 'body', accessor: r => `Created: ${this.datePipe.transform(r.createdDate, 'MMM d, y, h:mm a')}`, icon: 'fa-calendar' },
    // {
    //   section: 'footer',
    //   accessor: r => `
    //   <button class="btn btn-sm btn-blue" (click)="viewReport(r.reportId)">View</button>
    //   <button class="btn btn-sm btn-gray ml-2" (click)="openBuilder(r.reportId)">Builder</button>
    // `
    // }
    { section: 'footer', accessor: r => '', className: 'flex gap-2' },
  ];

  buildMeta = (r: GetReportDto): CardMeta => {
    const author = r.createdBy
      ? {
        name: `${r.createdBy.firstName} ${r.createdBy.lastName}`,// r.createdBy.fullName,
        avatarUrl: r.createdBy.avatarUrl || undefined,
        href: `/users/${r.createdBy.userId}`,
      }
      : null;

    return { created: r.createdDate, updated: r.lastUpdatedOn, author };
  };

  constructor(
    private reportService: ReportService,
    private datePipe: DatePipe,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.query$
      .pipe(
        debounceTime(300),
        distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b)),
        switchMap((q) => {
          this.loading = true;
          const params = createDefaultQueryParams<ReportQueryParameters>({
            pageNumber: this.pageIndex + 1,
            pageSize: this.pageSize,
            sortBy: this.sortField,
            sortDirection: this.sortDirection,
            searchTerm: this.searchTerm,
            ...q,
          });
          return this.reportService.getPagedReports(params).pipe(
            catchError(() => of({ items: [], totalCount: 0 } as PaginatedResult<GetReportDto>))
          );
        }),
        takeUntil(this.destroy$)
      )
      .subscribe((res) => {
        this.reports = res.items;
        this.totalCount = res.totalCount;
        this.loading = false;
      });

    this.query$.next({});
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  onToggleView(mode: 'table' | 'card') {
    this.viewMode = mode;
  }

  onSearchChanged(term: string) {
    this.searchTerm = term;
    this.pageIndex = 0;
    this.query$.next({ ...this.query$.value });
  }

  onFilterChanged(filters: Record<string, any>) {
    this.pageIndex = 0;
    this.query$.next(filters);
  }

  onSortChanged(sort: { field: string; direction: 'asc' | 'desc' }) {
    this.sortField = sort.field;
    this.sortDirection = sort.direction;
    this.query$.next({ ...this.query$.value });
  }

  onPageChanged(p: { pageNumber: number; pageSize: number }) {
    this.pageIndex = p.pageNumber - 1;
    this.pageSize = p.pageSize;
    this.query$.next({ ...this.query$.value });
  }

  onCreateClicked(): void {
    this.router.navigate(['/reports/create']);
  }

  onReportClick(reportId: number): void {
    this.router.navigate(['/reports/view', reportId]);
  }

  openBuilder(reportId: number) {
    this.router.navigate(['/reports/builder', reportId]);
  }

  onPrintReport(reportId: number) {
    console.log('Print report:', reportId);

    // future:
    // this.reportService.generatePdf(reportId).subscribe(...)
  }

  onSelectionChanged(selected: GetReportDto[]) {
    console.log('Selected reports:', selected);
  }
}