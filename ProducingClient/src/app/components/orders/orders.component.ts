import { Component, HostListener, OnDestroy, OnInit } from '@angular/core';
import { Subject, takeUntil } from 'rxjs';
import { GetOrderDto } from 'src/DTOs/orders/getOrderDto';
import { GetOrderStatusDto } from 'src/DTOs/orders/orderStatus/getOrderStatusDto';
import { OrderService } from 'src/services/components/orders/order.service';
import { OrderQueryParameters } from 'src/DTOs/orders/queryParameters/orderQueryParameters';
import { PaginatedResult } from 'src/models/global/responses/paginatedResult';
import { FilterConfig } from '../shared/types/filter.types';
import { TableColumnDef } from '../shared/types/table.types';
import { EntityListComponent } from '../shared/list/entity-list/entity-list.component';
import { OrderStatusService } from 'src/services/components/orders/order-status.service';
import { CustomerService } from 'src/services/components/customers/customer.service';
import { CarrierService } from 'src/services/components/carriers/carriers.service';
import { ActivatedRoute, Router } from '@angular/router';
import { CommonModule, DatePipe } from '@angular/common';
import { createDefaultQueryParams } from 'src/utilities/queryUtils/query-utils';
import { MatTooltip } from '@angular/material/tooltip';
import { CardSectionDef } from '../shared/types/card.types';
import { EntityActionsConfig } from '../shared/types/entity-actions-config.types';
import { MatDialog } from '@angular/material/dialog';
import { DeleteConfirmationComponent } from '../shared/modals/delete-confirmation/delete-confirmation.component';
import { UserService } from 'src/services/shared/user.service';

@Component({
  selector: 'app-orders',
  standalone: true,
  templateUrl: './orders.component.html',
  styleUrls: ['./orders.component.css'],
  imports: [
    EntityListComponent,
    CommonModule
  ],
  providers: [DatePipe]
})
export class OrdersComponent implements OnInit, OnDestroy {
  private readonly destroy$ = new Subject<void>();

  viewMode: 'table' | 'card' = 'table';

  orderActions: EntityActionsConfig = {
    view: true,
    edit: true,
    delete: false,
    builder: false,
    print: false
  };

  filters: FilterConfig[] = [
    { key: 'legacyPo', label: 'Legacy PO', type: 'number' },
    { key: 'customId', label: 'Order Name', type: 'text' },
    { key: 'customerPoNumber', label: 'Customer PO', type: 'text' },
    { key: 'shipperPoNumber', label: 'Shipper PO', type: 'text' },
    { key: 'orderStatusId', label: 'Status', type: 'dropdown', options: [] },
    { key: 'buyerCustomerId', label: 'Customer', type: 'dropdown', options: [], searchable: true },
    { key: 'carrierId', label: 'Carrier', type: 'dropdown', options: [], searchable: true },
    { key: 'isReceived', label: 'Paid (Received)', type: 'boolean' },
  ];

  columns: TableColumnDef[] = [
    // { field: 'customId', label: 'Order #', sortable: true, isLink: true },
    { field: 'legacyPO', label: 'Legacy PO', sortable: true, isLink: true },
    { field: 'customerPoNumber', label: 'Customer PO', accessor: o => o.customerPONumber ?? '-' },
    { field: 'shipperPoNumber', label: 'Shipper PO', accessor: o => o.shipperPONumber ?? '-' },
    { field: 'shipDate', label: 'Ship Date', sortable: true, accessor: o => this.datePipe.transform(o.shipDate, 'M/d/yyyy, h:mm a') ?? '-' },
    { field: 'actualDeliveryDate', label: 'Actual Delivery', sortable: true, accessor: o => this.datePipe.transform(o.actualDeliveryDate, 'M/d/yyyy, h:mm a') ?? '-' },
    { field: 'orderStatus', label: 'Status', sortable: true, accessor: o => o.orderStatus?.name ?? '-' },
    { field: 'buyerCustomer', label: 'Buyer', sortable: true, accessor: o => o.buyerCustomer?.name ?? '-' },
    { field: 'growerCustomer', label: 'Grower', sortable: true, accessor: o => o.growerCustomer?.name ?? '-' },
    { field: 'carrier', label: 'Carrier', sortable: true, accessor: o => o.carrier?.name ?? '-' },
    {
      field: 'sharedWith', label: 'Shared With',
      accessor: o => this.getSharedWithInitials(o)
    },
    { field: 'createdBy', label: 'Created By', sortable: true, accessor: o => o.createdBy ? `${o.createdBy.firstName} ${o.createdBy.lastName}` : '-' },
    { field: 'createdDate', label: 'Created', sortable: true, accessor: o => this.datePipe.transform(o.createdDate, 'M/d/yyyy, h:mm a') ?? '-' },
    { field: 'updatedBy', label: 'Updated By', sortable: true, accessor: o => o.updatedBy ? `${o.updatedBy.firstName} ${o.updatedBy.lastName}` : '-' },
    { field: 'lastUpdatedOn', label: 'Updated', sortable: true, accessor: o => this.datePipe.transform(o.lastUpdatedOn, 'M/d/yyyy, h:mm a') ?? '-' },
    { field: 'actions', label: 'Actions', sortable: false },
  ];

  cardSections: CardSectionDef<GetOrderDto>[] = [
 // ================= HEADER =================
  {
    section: 'header',
    type: 'text',
    accessor: o => o.customId,
    className: 'text-sm font-semibold text-gray-700'
  },
  {
    section: 'header',
    type: 'text',
    // accessor: o => o.poNumber ?? '',
    accessor: o => o.legacyPO ?? '',
    className: 'text-xl font-bold text-gray-900'
  },

  // ================= BADGE (STATUS) =================
  {
    section: 'badge',
    type: 'badge',
    value: o => o.orderStatus?.name,
    className: o => {
      switch (o.orderStatus?.name) {
        case 'Order':
          return 'bg-purple-100 text-purple-700';
        case 'Pre-Stage':
          return 'bg-teal-100 text-teal-700';
        case 'Cancelled':
          return 'bg-red-100 text-red-700';
        default:
          return 'bg-gray-200 text-gray-600';
      }
    }
  },

  // ================= BODY =================
  // ORIGIN
  {
    section: 'body',
    type: 'pair',
    label: 'From',
    icon: 'fa-map-pin',
    value: o =>
      `${o.pickUp?.plannedDateTime ?? ''} • ${
        o.origin?.location?.city ?? ''
      }, ${o.origin?.location?.state ?? ''}`
  },

  // ARROW
  {
    section: 'body',
    type: 'icons',
    value: () => ['fa-arrow-right']
  },

  // DESTINATION
  {
    section: 'body',
    type: 'pair',
    label: 'To',
    icon: 'fa-location-dot',
    value: o =>
      `${o.delivery?.plannedDateTime ?? ''} • ${
        o.destination?.location?.city ?? ''
      }, ${o.destination?.location?.state ?? ''}`
  },

  // CARRIER
  {
    section: 'body',
    type: 'pair',
    label: 'Carrier',
    icon: 'fa-truck-fast',
    value: o => o.carrier?.name ?? 'N/A'
  },

  // BUYER / SHIPPER / GROWER
  {
    section: 'body',
    type: 'pair',
    label: 'Customer',
    icon: 'fa-user',
    value: o => o.buyerCustomer?.name
  },
  // {
  //   section: 'body',
  //   type: 'pair',
  //   label: 'Customer',
  //   icon: 'fa-user',
  //   value: o => o.shipperVendorCustomer?.name
  // },
  {
    section: 'body',
    type: 'pair',
    label: 'Customer',
    icon: 'fa-user',
    value: o => o.growerCustomer?.name
  },

  // ================= FOOTER =================
  {
    section: 'footer',
    type: 'pair',
    label: 'Created',
    icon: 'fa-calendar-plus',
    value: o => new Date(o.createdDate).toLocaleString()
  },
  {
    section: 'footer',
    type: 'pair',
    label: 'Updated',
    icon: 'fa-clock',
    value: o => new Date(o.lastUpdatedOn!).toLocaleString()
  }
];

  /** Declarative card sections for orders */
  // cardSections: CardSectionDef<GetOrderDto>[] = [
  //   // Header (order code)
  //   { section: 'header', accessor: o => o.poNumber ?? String(o.poNumber) },
  //   { section: 'header', accessor: o => o.customId ?? String(o.orderId) },

  //   // Status badge
  //   {
  //     section: 'badge',
  //     accessor: o => o.orderStatus?.name ?? '—',
  //     className: o => this.statusClassFor(o),
  //     icon: 'fa-tag'
  //   },

  //   // Route — origin / visual arrow / destination
  //   { section: 'body', accessor: o => `From: ${o.originId} • Oxnard, CA`, icon: 'fa-map-pin text-blue-500' },
  //   { section: 'body', accessor: _ => '→', icon: 'fa-long-arrow-right text-gray-300' }, // visual separator
  //   { section: 'body', accessor: o => `To: ${o.destinationId} • Bronx, NY`, icon: 'fa-map-pin text-rose-500' },

  //   // Optional: pickup/delivery rows if you want them visible
  //   // { section: 'body', accessor: o => `Pickup: ${this.fmt(o.pickUp?.plannedDateTime)}`, icon: 'fa-calendar' },
  //   // { section: 'body', accessor: o => `Delivery: ${this.fmt(o.delivery?.plannedDateTime)}`, icon: 'fa-calendar-check' },

  //   // Footer meta
  //   { section: 'footer', accessor: o => `Carrier: ${o.carrier?.name ?? '—'}`, icon: 'fa-truck' },
  //   { section: 'footer', accessor: o => `Customer: ${o.buyerCustomer?.name ?? '—'}`, icon: 'fa-user' },
  //   { section: 'footer', accessor: o => `Customer: ${o.shipperVendorCustomer?.name ?? '—'}`, icon: 'fa-user' },
  //   { section: 'footer', accessor: o => `Customer: ${o.growerCustomer?.name ?? '—'}`, icon: 'fa-user' },

  //   // Optional: override action label (otherwise "View detail")
  //   // { section: 'actions', accessor: _ => 'Open' },
  // ];

  orders: GetOrderDto[] = [];
  expandedRows = new Set<number>();

  totalCount = 0;
  loading = false;

  searchTerm = '';
  pageIndex = 0;
  pageSize = 10;
  sortField: keyof GetOrderDto | string = 'createdDate';
  sortDirection: 'asc' | 'desc' = 'desc';

  // 3-dots menu (if you need it later in custom templates)
  selectedMenuOrderId: string | number | null = null;

  // palette for status pills
  private readonly statusPalette = [
    'bg-blue-100 text-blue-700',
    'bg-emerald-100 text-emerald-700',
    'bg-amber-100 text-amber-700',
    'bg-purple-100 text-purple-700',
    'bg-rose-100 text-rose-700',
    'bg-cyan-100 text-cyan-700',
    'bg-lime-100 text-lime-700',
  ];

  statusClassById = new Map<number, string>();

  initialFilters: Record<string, any> = {};

  constructor(
    private orderService: OrderService,
    private orderStatusesService: OrderStatusService,
    private customerService: CustomerService,
    private carrierService: CarrierService,
    private router: Router,
    private route: ActivatedRoute,
    private dialog: MatDialog,
    private datePipe: DatePipe,
    private userService: UserService
  ) { }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  ngOnInit(): void {
    this.userService.currentUser$.pipe(takeUntil(this.destroy$)).subscribe(() => {
      this.orderActions = { ...this.orderActions, delete: this.userService.hasRole('Accountant') };
    });

    this.loadFilterOptions();

    const qp = this.route.snapshot.queryParams;
    const paramParsers: Record<string, (v: string) => any> = {
      isReceived: v => v === 'true',
      orderStatusId: v => Number(v),
      legacyPo: v => Number(v),
    };
    for (const [key, parse] of Object.entries(paramParsers)) {
      if (qp[key] != null) {
        this.initialFilters[key] = parse(qp[key]);
      }
    }

    this.fetchOrders(this.initialFilters);
  }

  /** stable id selector for card/table expansion */
  orderIdSelector = (o: GetOrderDto) => o.orderId;

  statusClassFor = (o: GetOrderDto): string =>
    this.statusClassById.get(o.orderStatusId) ?? 'bg-gray-100 text-gray-700';

  loadFilterOptions() {
    this.orderStatusesService.getAllOrderStatuses().subscribe((statuses) => {
      const statusFilter = this.filters.find((f) => f.key === 'orderStatusId');
      if (statusFilter) {
        statusFilter.options = statuses.map((s: GetOrderStatusDto) => ({
          label: s.name,
          value: s.orderStatusId,
        }));
      }
      const sorted = [...statuses].sort((a, b) =>
        a.name.localeCompare(b.name, undefined, { sensitivity: 'base' })
      );
      sorted.forEach((s, i) => {
        this.statusClassById.set(s.orderStatusId, this.statusPalette[i % this.statusPalette.length]);
      });
    });

    this.customerService.getAllCustomers().subscribe(customers => {
      const f = this.filters.find(f => f.key === 'buyerCustomerId');
      if (f) {
        f.options = customers
          .sort((a, b) => a.name.localeCompare(b.name))
          .map(c => ({ label: c.name, value: c.customerId }));
      }
    });

    this.carrierService.getAllCarriers().subscribe(carriers => {
      const f = this.filters.find(f => f.key === 'carrierId');
      if (f) {
        f.options = carriers
          .sort((a, b) => a.name.localeCompare(b.name))
          .map(c => ({ label: c.name, value: c.carrierId }));
      }
    });
  }

  fetchOrders(filters: Record<string, any> = {}) {
    this.loading = true;

    const isSalesPerson = this.userService.hasRole('SalesPerson');
    const scopedUserId = isSalesPerson
      ? (this.userService.currentUserValue?.userId ?? undefined)
      : undefined;

    const params = createDefaultQueryParams<OrderQueryParameters>({
      searchTerm: this.searchTerm,
      pageNumber: this.pageIndex + 1,
      pageSize: this.pageSize,
      sortBy: String(this.sortField),
      sortDirection: this.sortDirection,
      scopedUserId,
      ...filters,
    });

    this.orderService.getPagedOrders(params).subscribe({
      next: (res) => {
        // grouping already clears & conditionally auto-expands (table only)
        this.orders = res.items//this.groupOrdersWithChildren(res.items);
        this.totalCount = res.totalCount;

        // if (this.viewMode === 'table') {
        //   this.autoExpandParentsInTableView();
        // } else {
        //   this.expandedRows = new Set();
        // }
        // belt-and-suspenders: if we're in card view, make sure it's collapsed
        // if (this.viewMode === 'card') {
        //   this.expandedRows.clear();
        // }

        // this.totalCount = res.totalCount;
        this.loading = false;
      },
      error: () => (this.loading = false),
    });
  }

  // onToggleView(mode: 'table' | 'card') { this.viewMode = mode; }

  onToggleView(mode: 'table' | 'card') {
    this.viewMode = mode;

    if (mode === 'card') {
      // collapse all in card view
      // this.expandedRows.clear();
      this.expandedRows = new Set();
    } else {
      // optional: re-run grouping to auto-expand in table
      // this.orders = this.groupOrdersWithChildren(this.orders);
      // this.autoExpandParentsInTableView();
    }
  }

  onSearchChanged(query: string) { this.searchTerm = query; this.pageIndex = 0; this.fetchOrders(); }

  onFilterChanged(filters: Record<string, any>) { this.pageIndex = 0; this.fetchOrders(filters); }

  onSortChanged(sort: { field: string; direction: 'asc' | 'desc' }) {
    this.sortField = sort.field; this.sortDirection = sort.direction; this.fetchOrders();
  }

  onPageChanged(event: { pageNumber: number; pageSize: number }) {
    this.pageIndex = event.pageNumber - 1; this.pageSize = event.pageSize; this.fetchOrders();
  }

  onCreateClicked() { this.router.navigate(['/orders/create']); }

  onOrderClick(orderId: number, _customId: string) { this.router.navigate(['/orders/view', orderId]); }

  onEditOrder(orderId: number) {
    this.router.navigate(['/orders/edit', orderId]);
  }

  onDeleteOrder(order: GetOrderDto) {
    const entityName = order.customId ?? `#${order.orderId}`;
    const ref = this.dialog.open(DeleteConfirmationComponent, {
      data: {
        entityType: 'Order',
        entityName,
        message: `Are you sure you want to void <strong>${entityName}</strong>?<br/>The order will be marked as <strong>Voided</strong> and any customer balance impact will be reversed.`,
        actionLabel: 'Yes, void it'
      },
      panelClass: 'rounded-dialog'
    });

    ref.afterClosed().subscribe((confirmed: boolean) => {
      if (!confirmed) return;
      const userId = this.userService.currentUserValue?.userId ?? '';
      this.orderService.updateOrderStatus(order.orderId, {
        newStatusId: 7,
        updatedByUserId: userId,
        comment: 'Voided via delete action'
      }).subscribe(() => {
        this.fetchOrders();
      });
    });
  }

  onSelectionChanged(_selected: GetOrderDto[]) { /* bulk actions later */ }

  getSharedWithInitials(order: GetOrderDto): string {
    if (!order.orderShares?.length) return '-';
    return order.orderShares
      .map(share => share.user ? (share.user.firstName[0] + share.user.lastName[0]).toUpperCase() : '?')
      .join(' ');
  }

  // (Optional 3-dots support if you revive custom template)
  toggleDotsMenu(orderId: string | number, event: MouseEvent) {
    event.stopPropagation();
    this.selectedMenuOrderId = this.selectedMenuOrderId === orderId ? null : orderId;
  }

  @HostListener('document:click') closeMenu() { this.selectedMenuOrderId = null; }
}

  /** parent-only predicate for card view */
  // parentOnly = (o: GetOrderDto) => !o.parentOrderId;

    /** child selector used by both views */
  // getChildOrders = (parent: GetOrderDto): GetOrderDto[] =>
  //   this.orders.filter((o) => o.parentOrderId === parent.orderId);

  // private fmt(d?: string | Date) {
  //   if (!d) return '-';
  //   const dt = typeof d === 'string' ? new Date(d) : d;
  //   return new Intl.DateTimeFormat(undefined, {
  //     month: 'short', day: 'numeric', year: 'numeric', hour: 'numeric', minute: '2-digit'
  //   }).format(dt);
  // }

// private groupOrdersWithChildren(flatOrders: GetOrderDto[]): GetOrderDto[] {
  //   const parentMap = new Map<number, GetOrderDto>();
  //   const childMap = new Map<number, GetOrderDto[]>();

  //   for (const order of flatOrders) {
  //     if (order.parentOrderId == null) parentMap.set(order.orderId, order);
  //     else (childMap.get(order.parentOrderId) ?? childMap.set(order.parentOrderId, []).get(order.parentOrderId)!)?.push(order);
  //   }

  //   const result: GetOrderDto[] = [];
  //   this.expandedRows.clear();

  //   const autoExpand = this.viewMode === 'table';

  //   if (parentMap.size > 0) {
  //     for (const parent of parentMap.values()) {
  //       result.push(parent);
  //       const children = childMap.get(parent.orderId) ?? [];
  //       result.push(...children);
  //       if (children.length > 0 && autoExpand) {
  //         this.expandedRows.add(parent.orderId);
  //       }
  //     }
  //   } else {
  //     for (const childList of childMap.values()) result.push(...childList);
  //   }

  //   return result;
  // }

  /** Expand all parents that actually have children (table view only). */
  // private autoExpandParentsInTableView(): void {
  //   const next = new Set<number>(); // or Set<string | number> if you generalized it
  //   for (const o of this.orders) {
  //     // parent = no parentOrderId
  //     if (!o.parentOrderId) {
  //       if (this.getChildOrders(o).length > 0) {
  //         next.add(o.orderId);
  //       }
  //     }
  //   }
  //   this.expandedRows = next; // replace the Set instance to ensure change detection
  // }
  
// export class OrdersComponent implements OnInit {
//   viewMode: 'table' | 'card' = 'table';

//   filters: FilterConfig[] = [
//     { key: 'customId', label: 'Order Name', type: 'text' },
//     { key: 'orderStatusId', label: 'Status', type: 'dropdown', options: [] },
//     { key: 'customerId', label: 'Customer', type: 'dropdown', options: [] },
//     { key: 'carrierId', label: 'Carrier', type: 'dropdown', options: [] },
//     // { key: 'startDate', label: 'Start Date Range', type: 'date-range' },
//     // { key: 'endDate', label: 'End Date Range', type: 'date-range' },
//   ];

//   columns: TableColumnDef[] = [
//     { field: 'customId', label: 'Order Name', sortable: true, isLink: true },
//     // { field: 'orderStatusId', label: 'Status', sortable: true },
//     {
//       label: 'Status',
//       field: 'orderStatus.name',
//       accessor: (row) => row.orderStatus?.name ?? 'N/A',
//     },
//     // {
//     //   field: 'startDate',
//     //   label: 'Start Date',
//     //   sortable: true,
//     //   accessor: (row) => this.datePipe.transform(row.startDate, 'short') ?? '-',
//     // },
//     // {
//     //   field: 'endDate',
//     //   label: 'End Date',
//     //   sortable: true,
//     //   accessor: (row) => this.datePipe.transform(row.endDate, 'short') ?? '-',
//     // },
//     // { field: 'customerId', label: 'Customer', sortable: false },
//     {
//       label: 'Customer',
//       field: 'customer',
//       accessor: (row) => row.customer?.name ?? 'N/A',
//     },
//     // { field: 'carrierId', label: 'Carrier', sortable: false },
//     {
//       label: 'Carrier',
//       field: 'carrier',
//       accessor: (row) => row.carrier?.name ?? 'N/A',
//     },
//     {
//       label: 'Options',
//       field: 'actions', // This is used to match against in the table
//       sortable: false,
//     },
//   ];

//   cardSections: CardSectionDef<GetOrderDto>[] = [
//     // Header (clickable)
//     { section: 'header', key: 'customId', accessor: o => o.customId ?? o.orderId },

//     // Status pill
//     {
//       section: 'badge',
//       key: 'orderStatus.name',
//       accessor: o => o.orderStatus?.name ?? '—',
//       className: (o) => this.statusClassFor(o),
//     },

//     // Body (whatever is useful at a glance)
//     { section: 'body', key: 'originId', accessor: o => `From: ${o.originId} • Oxnard, CA` },
//     { section: 'body', key: 'destinationId', accessor: o => `To: ${o.destinationId} • Bronx, NY` },
//     // {
//     //   section: 'body', key: 'pickUp.plannedDateTime',
//     //   accessor: o => `Pickup: ${o.pickUp?.plannedDateTime ? (o.pickUp?.plannedDateTime | any) : '-'}`
//     // },
//     // {
//     //   section: 'body', key: 'delivery.plannedDateTime',
//     //   accessor: o => `Delivery: ${o.delivery?.plannedDateTime ? (o.delivery?.plannedDateTime | any) : '-'}`
//     // },

//     // Footer (small meta)
//     { section: 'body', key: 'originId', accessor: o => `From: ${o.originId} • Oxnard, CA` },
//     { section: 'body', key: 'destinationId', accessor: o => `To: ${o.destinationId} • Bronx, NY` },
//     // { section: 'body', key: 'pickUp.plannedDateTime', accessor: o => `Pickup: ${o.pickUp?.plannedDateTime ?? '-'}` },
//     // { section: 'body', key: 'delivery.plannedDateTime', accessor: o => `Delivery: ${o.delivery?.plannedDateTime ?? '-'}` },
//     { section: 'footer', key: 'carrier.name', accessor: o => `Carrier: ${o.carrier?.name ?? '—'}` },
//     { section: 'footer', key: 'customer.name', accessor: o => `Customer: ${o.customer?.name ?? '—'}` },
//   ];

//   orders: GetOrderDto[] = [];

//   statusClassById = new Map<number, string>();

//   // A small, reusable palette of Tailwind pill classes
//   private readonly statusPalette = [
//     'bg-blue-100 text-blue-700',
//     'bg-emerald-100 text-emerald-700',
//     'bg-amber-100 text-amber-700',
//     'bg-purple-100 text-purple-700',
//     'bg-rose-100 text-rose-700',
//     'bg-cyan-100 text-cyan-700',
//     'bg-lime-100 text-lime-700',
//   ];

//   // Use this to get the class for a specific order
//   statusClassFor = (o: GetOrderDto): string =>
//     this.statusClassById.get(o.orderStatusId) ?? 'bg-gray-100 text-gray-700';

//   expandedRows = new Set<number>();

//   totalCount = 0;
//   loading = false;

//   searchTerm = '';

//   pageIndex = 0;
//   pageSize = 10;

//   sortField = 'createdDate';
//   sortDirection: 'asc' | 'desc' = 'desc';
//   // 3 dots menu
//   selectedMenuOrderId: string | number | null = null;
//   constructor(
//     private orderService: OrderService,
//     private orderStatusesService: OrderStatusService,
//     // private datePipe: DatePipe,
//     private router: Router
//   ) { }

//   ngOnInit(): void {
//     this.loadFilterOptions(); // Populate dropdowns
//     this.fetchOrders();
//   }

//   fetchOrders(filters: Record<string, any> = {}) {
//     this.loading = true;

//     const params = createDefaultQueryParams<OrderQueryParameters>({
//       searchTerm: this.searchTerm,
//       pageNumber: this.pageIndex + 1,
//       pageSize: this.pageSize,
//       sortBy: this.sortField,
//       sortDirection: this.sortDirection,
//       ...filters,
//     });

//     this.orderService.getPagedOrders(params).subscribe({
//       next: (res) => {
//         this.orders = this.groupOrdersWithChildren(res.items);
//         this.totalCount = res.totalCount;
//         this.loading = false;
//       },
//       error: () => {
//         this.loading = false;
//       },
//     });
//   }

//   private groupOrdersWithChildren(flatOrders: GetOrderDto[]): GetOrderDto[] {
//     const parentMap = new Map<number, GetOrderDto>();
//     const childMap = new Map<number, GetOrderDto[]>();

//     for (const order of flatOrders) {
//       if (order.parentOrderId == null) {
//         parentMap.set(order.orderId, order);
//       } else {
//         if (!childMap.has(order.parentOrderId)) {
//           childMap.set(order.parentOrderId, []);
//         }
//         childMap.get(order.parentOrderId)!.push(order);
//       }
//     }

//     const result: GetOrderDto[] = [];

//     this.expandedRows.clear(); // clear previous state

//     if (parentMap.size > 0) {
//       for (const parent of parentMap.values()) {
//         result.push(parent);

//         const children = childMap.get(parent.orderId) ?? [];
//         result.push(...children);

//         if (children.length > 0) {
//           this.expandedRows.add(parent.orderId); // ✅ expand by default
//         }
//       }
//     } else {
//       for (const childList of childMap.values()) {
//         result.push(...childList);
//       }
//     }

//     return result;
//   }

//   getChildOrders = (parent: GetOrderDto): GetOrderDto[] =>
//     this.orders.filter((o) => o.parentOrderId === parent.orderId);

//   onToggleView(mode: 'table' | 'card') {
//     this.viewMode = mode;
//   }

//   onSearchChanged(query: string) {
//     this.searchTerm = query;
//     this.pageIndex = 0;
//     this.fetchOrders();
//   }

//   onFilterChanged(filters: Record<string, any>) {
//     this.pageIndex = 0;
//     this.fetchOrders(filters);
//   }

//   loadFilterOptions() {
//     this.orderStatusesService.getAllOrderStatuses().subscribe((statuses) => {
//       const statusFilter = this.filters.find((f) => f.key === 'orderStatusId');
//       if (statusFilter) {
//         statusFilter.options = statuses.map((s: GetOrderStatusDto) => ({
//           label: s.name,
//           value: s.orderStatusId,
//         }));
//       }

//       // NEW: deterministically assign pill classes
//       // sort to keep assignments stable
//       const sorted = [...statuses].sort((a, b) =>
//         a.name.localeCompare(b.name, undefined, { sensitivity: 'base' })
//       );
//       sorted.forEach((s, i) => {
//         const cls = this.statusPalette[i % this.statusPalette.length];
//         this.statusClassById.set(s.orderStatusId, cls);
//       });
//     });

//     //NOTE:IGNORE THIS COMMENT FOR NOW -> Similarly load customer & carrier dropdowns
//   }

//   onSortChanged(sort: { field: string; direction: 'asc' | 'desc' }) {
//     this.sortField = sort.field;
//     this.sortDirection = sort.direction;
//     this.fetchOrders();
//   }

//   onPageChanged(event: { pageNumber: number; pageSize: number }) {
//     this.pageIndex = event.pageNumber - 1;
//     this.pageSize = event.pageSize;
//     this.fetchOrders();
//   }

//   onCreateClicked() {
//     console.log('ALLO');
//     this.router.navigate(['/orders/create']);
//   }

//   onOrderClick(orderId: number, customId: string): void {
//     // const slug = customId.toUpperCase().replace(/\s+/g, '-');
//     this.router.navigate(['/orders/view', orderId]);
//     // Optional: SLUG in the URL
//     // this.router.navigate(['/orders/view', slug, orderId]);
//   }

//   /** Toggle parent order expanded/collapsed */
//   toggleChildOrders(orderId: number) {
//     if (this.expandedRows.has(orderId)) {
//       this.expandedRows.delete(orderId); // hide
//     } else {
//       this.expandedRows.add(orderId); // show
//     }
//   }
//   // 3 dots menu
//   toggleDotsMenu(orderId: string | number, event: MouseEvent) {
//     event.stopPropagation();
//     this.selectedMenuOrderId =
//       this.selectedMenuOrderId === orderId ? null : orderId;
//   }
//   @HostListener('document:click')
//   closeMenu() {
//     this.selectedMenuOrderId = null;
//   }

//   onSelectionChanged(selected: GetOrderDto[]) {
//     console.log("Selected rows:", selected);
//     // Here you can enable bulk delete, export, assign, etc.
//   }

//   getStatusPillClass(name?: string): string {
//     switch ((name ?? '').toLowerCase()) {
//       case 'planned':
//       case 'open': return 'bg-yellow-100 text-yellow-700';
//       case 'done':
//       case 'completed': return 'bg-blue-100 text-blue-700';
//       case 'canceled':
//       case 'cancelled': return 'bg-red-100 text-red-700';
//       case 'test': return 'bg-emerald-100 text-emerald-700';
//       default: return 'bg-gray-100 text-gray-700';
//     }
//   }
// }
