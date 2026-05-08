import { DatePipe } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MatTooltipModule } from '@angular/material/tooltip';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { BehaviorSubject, Subject, catchError, debounceTime, distinctUntilChanged, of, switchMap, takeUntil } from 'rxjs';
import { UserService } from 'src/services/shared/user.service';
import { GetCarrierDto } from 'src/DTOs/carriers/getCarrierDto';
import { CarrierQueryParameters } from 'src/DTOs/carriers/queryParameters/carrierQueryParameters';
import { PaginatedResult } from 'src/models/global/responses/paginatedResult';
import { CarrierStatusService } from 'src/services/components/carriers/carrier-status.service';
import { CarrierService } from 'src/services/components/carriers/carriers.service';
import { CountryService } from 'src/services/components/contactInfo/country.service';
import { createDefaultQueryParams } from 'src/utilities/queryUtils/query-utils';
import { EntityListComponent } from '../shared/list/entity-list/entity-list.component';
import { DeleteConfirmationComponent } from '../shared/modals/delete-confirmation/delete-confirmation.component';
import { CardSectionDef } from '../shared/types/card.types';
import { EntityActionsConfig } from '../shared/types/entity-actions-config.types';
import { FilterConfig } from '../shared/types/filter.types';
import { TableColumnDef } from '../shared/types/table.types';

@Component({
  selector: 'app-carriers',
  standalone: true,
  imports: [
    MatTooltipModule,
    EntityListComponent,
    FormsModule
  ],
  templateUrl: './carriers.component.html',
  styleUrl: './carriers.component.css'
})
export class CarriersComponent implements OnInit, OnDestroy {
  private readonly destroy$ = new Subject<void>();
  private readonly query$ = new BehaviorSubject<Record<string, unknown>>({});
  private readonly countryNameById = new Map<number, string>();

  carriers: GetCarrierDto[] = [];
  totalCount = 0;
  loading = false;

  viewMode: 'table' | 'card' = 'table';
  searchTerm = '';
  pageIndex = 0;
  pageSize = 10;
  sortField = 'createdDate';
  sortDirection: 'asc' | 'desc' = 'desc';

  carrierActions: EntityActionsConfig = {
    view: true,
    edit: true,
    delete: false,
    builder: false,
    print: false
  };

  filters: FilterConfig[] = [
    { key: 'name', label: 'Name', type: 'text' },
    { key: 'carrierStatusId', label: 'Status', type: 'dropdown', options: [] },
    { key: 'federalEIN', label: 'Federal EIN', type: 'text' },
    { key: 'arb', label: 'ARB', type: 'text' },
    { key: 'mcNumber', label: 'MC Nr.', type: 'text' },
    { key: 'dotNumber', label: 'DOT Nr.', type: 'text' },
    { key: 'vatNumber', label: 'VAT Nr.', type: 'text' },
  ];

  columns: TableColumnDef[] = [
    { field: 'name', label: 'Carrier Name', sortable: true, isLink: true },
    {
      field: 'status',
      label: 'Status',
      sortable: true,
      accessor: (carrier) => this.getStatusLabel(carrier),
    },
    {
      field: 'country',
      label: 'Country',
      accessor: (carrier) => this.getPrimaryCountry(carrier),
    },
    {
      field: 'createdBy',
      label: 'Created By',
      sortable: true,
      accessor: (carrier) => carrier.createdBy ? `${carrier.createdBy.firstName} ${carrier.createdBy.lastName}` : '-',
    },
    {
      field: 'createdDate',
      label: 'Created',
      sortable: true,
      accessor: (row) => this.datePipe.transform(row.createdDate, 'M/d/yyyy, h:mm a') ?? '-',
    },
    {
      field: 'updatedBy',
      label: 'Updated By',
      sortable: true,
      accessor: (carrier) => carrier.updatedBy ? `${carrier.updatedBy.firstName} ${carrier.updatedBy.lastName}` : '-',
    },
    {
      field: 'lastUpdatedOn',
      label: 'Updated',
      sortable: true,
      accessor: (row) => this.datePipe.transform(row.lastUpdatedOn, 'M/d/yyyy, h:mm a') ?? '-',
    },
    {
      field: 'actions',
      label: 'Options',
      sortable: false,
    },
  ];

  cardSections: CardSectionDef<GetCarrierDto>[] = [
    { section: 'header', accessor: carrier => carrier.name || String(carrier.carrierId) },
    {
      section: 'badge',
      accessor: carrier => this.getStatusLabel(carrier, '-'),
      className: () => 'bg-indigo-100 text-indigo-700'
    },
    { section: 'body', accessor: carrier => `Email: ${this.getPrimaryEmail(carrier)}`, icon: 'fa-envelope' },
    { section: 'body', accessor: carrier => `Country: ${this.getPrimaryCountry(carrier)}`, icon: 'fa-flag' },
    { section: 'footer', accessor: carrier => `Created: ${this.datePipe.transform(carrier.createdDate, 'MMM d, y, h:mm a') ?? '-'}`, icon: 'fa-calendar-plus' },
    { section: 'footer', accessor: carrier => `Updated: ${this.datePipe.transform(carrier.lastUpdatedOn, 'MMM d, y, h:mm a') ?? '-'}`, icon: 'fa-history' },
  ];

  buildMeta = (carrier: GetCarrierDto) => {
    const created = carrier.createdDate;
    const updated = carrier.lastUpdatedOn;
    const author = carrier.createdBy
      ? {
        name: `${carrier.createdBy.firstName ?? ''} ${carrier.createdBy.lastName ?? ''}`.trim() || carrier.createdBy.email || 'Unknown',
        avatarUrl: carrier.createdBy.avatarUrl || undefined,
        href: `/users/${carrier.createdBy.userId}`
      }
      : null;

    return { created, updated, author };
  };

  constructor(
    private readonly carrierService: CarrierService,
    private readonly statusService: CarrierStatusService,
    private readonly countryService: CountryService,
    private readonly datePipe: DatePipe,
    private readonly router: Router,
    private readonly dialog: MatDialog,
    private readonly userService: UserService
  ) { }

  ngOnInit(): void {
    this.userService.currentUser$.pipe(takeUntil(this.destroy$)).subscribe(() => {
      this.carrierActions = { ...this.carrierActions, delete: this.userService.hasRole('Accountant') };
    });

    this.loadFilterOptions();

    this.query$
      .pipe(
        debounceTime(300),
        distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b)),
        switchMap(query => {
          this.loading = true;

          const params = createDefaultQueryParams<CarrierQueryParameters>({
            pageNumber: this.pageIndex + 1,
            pageSize: this.pageSize,
            sortBy: this.sortField,
            sortDirection: this.sortDirection,
            searchTerm: this.searchTerm,
            ...query,
          });

          return this.carrierService.getPagedCarriers(params).pipe(
            catchError(() => of({ items: [], totalCount: 0 } as PaginatedResult<GetCarrierDto>))
          );
        }),
        takeUntil(this.destroy$)
      )
      .subscribe(result => {
        this.carriers = result.items;
        this.totalCount = result.totalCount;
        this.loading = false;
      });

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
    void this.router.navigate(['/carriers/create']);
  }

  onCarrierClick(carrierId: number): void {
    void this.router.navigate(['/carriers/view', carrierId]);
  }

  onEditCarrier(carrierId: number): void {
    void this.router.navigate(['/carriers/edit', carrierId]);
  }

  onDeleteCarrier(carrier: GetCarrierDto): void {
    const ref = this.dialog.open(DeleteConfirmationComponent, {
      data: {
        entityType: 'Carrier',
        entityName: carrier.name ?? `#${carrier.carrierId}`
      },
      panelClass: 'rounded-dialog'
    });

    ref.afterClosed().subscribe((confirmed: boolean) => {
      if (!confirmed) {
        return;
      }

      this.carrierService.deleteCarrier(carrier.carrierId).subscribe(() => {
        this.carrierService.invalidateCache();
        this.query$.next({ ...this.query$.value, __pageTick: Date.now() });
      });
    });
  }

  onSelectionChanged(selected: GetCarrierDto[]): void {
    console.log('Selected rows:', selected);
  }

  private loadFilterOptions(): void {
    this.statusService.getAllCarrierStatuses().subscribe(statuses => {
      const statusFilter = this.filters.find(filter => filter.key === 'carrierStatusId');
      if (statusFilter) {
        statusFilter.options = statuses.map(status => ({
          label: status.statusName,
          value: status.carrierStatusId
        }));
      }
    });

    this.countryService.getAllCountries().subscribe(countries => {
      this.countryNameById.clear();
      countries.forEach(country => this.countryNameById.set(country.countryId, country.countryName));
    });
  }

  private getStatusLabel(carrier: GetCarrierDto, fallback = 'N/A'): string {
    return carrier.carrierStatus?.statusName?.trim() || fallback;
  }

  private getPrimaryEmail(carrier: GetCarrierDto): string {
    const email = carrier.emails?.find(item => item.isPrimary) ?? carrier.emails?.[0];
    return email?.emailAddress?.trim() || 'N/A';
  }

  private getPrimaryCountry(carrier: GetCarrierDto): string {
    const address = carrier.addresses?.find(item => item.isPrimary) ?? carrier.addresses?.[0];
    if (!address?.countryId) {
      return 'N/A';
    }

    return this.countryNameById.get(address.countryId) ?? 'N/A';
  }
}
