import { Component, OnInit } from '@angular/core';
import { TableColumnDef } from 'src/app/components/shared/types/table.types';
import { AccountingService } from '../../services/accounting.service';
import { GetOrderDto } from 'src/DTOs/orders/getOrderDto';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { EntityListComponent } from 'src/app/components/shared/list/entity-list/entity-list.component';
import { OrderQueryParameters } from 'src/DTOs/orders/queryParameters/orderQueryParameters';
import { Router } from '@angular/router';
import { createDefaultQueryParams } from 'src/utilities/queryUtils/query-utils';

//NOTE: Consider recreating by renaming to accounting-payable-orders
@Component({
  selector: 'app-accounting-ap-orders',
  imports: [
    CommonModule,
    FormsModule,
    EntityListComponent
  ],
  templateUrl: './accounting-ap-orders.component.html',
  styleUrl: './accounting-ap-orders.component.css',
  standalone: true
})
export class AccountingApOrdersComponent implements OnInit {

  orders: GetOrderDto[] = [];
  totalCount = 0;
  loading = false;

  searchTerm = '';
  pageIndex = 0;
  pageSize = 10;

  sortField: keyof GetOrderDto | string = 'createdDate';
  sortDirection: 'asc' | 'desc' = 'desc';

  columns: TableColumnDef[] = [
    {
      field: "customId",
      label: "Order #",
      sortable: true,
      isLink: true
    },
    {
      field: "legacyPO",
      label: "PO (Legacy)",
      sortable: true
    },
    {
      field: "orderStatus",
      label: "Status",
      accessor: (o: GetOrderDto) => o.orderStatus?.name ?? "-"
    },
    {
      field: "buyerCustomer",
      label: "Buyer",
      accessor: (o: GetOrderDto) => o.buyerCustomer?.name ?? "-"
    },
    {
      field: "shipDate",
      label: "Ship Date",
      accessor: (o: GetOrderDto) =>
        o.shipDate ? new Date(o.shipDate).toLocaleDateString() : "-"
    },
    {
      field: "carrier",
      label: "Carrier",
      accessor: (o: GetOrderDto) => o.carrier?.name ?? "-"
    },
    {
      field: "pickUp",
      label: "Pick Up",
      accessor: (o: GetOrderDto) =>
        o.pickUp?.plannedDateTime
          ? new Date(o.pickUp.plannedDateTime).toLocaleString()
          : "-"
    },
    {
      field: "delivery",
      label: "Delivery",
      accessor: (o: GetOrderDto) =>
        o.delivery?.plannedDateTime
          ? new Date(o.delivery.plannedDateTime).toLocaleString()
          : "-"
    },
    {
      field: "actions",
      label: "Actions",
      sortable: false
    }
  ];

  constructor(
    private accountingService: AccountingService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.fetchOrders();
  }

  fetchOrders() {

    this.loading = true;

    const params = createDefaultQueryParams<OrderQueryParameters>({
      searchTerm: this.searchTerm,
      pageNumber: this.pageIndex + 1,
      pageSize: this.pageSize,
      sortBy: String(this.sortField),
      sortDirection: this.sortDirection
    });

    this.accountingService.getPostedOrders(params).subscribe({
      next: (res) => {
        this.orders = res.items;
        this.totalCount = res.totalCount;
        this.loading = false;
      },
      error: () => this.loading = false
    });
  }

  onSearchChanged(query: string) {
    this.searchTerm = query;
    this.pageIndex = 0;
    this.fetchOrders();
  }

  onSortChanged(sort: { field: string; direction: 'asc' | 'desc' }) {
    this.sortField = sort.field;
    this.sortDirection = sort.direction;
    this.fetchOrders();
  }

  onPageChanged(event: { pageNumber: number; pageSize: number }) {
    this.pageIndex = event.pageNumber - 1;
    this.pageSize = event.pageSize;
    this.fetchOrders();
  }

  onOrderClick(orderId: number) {
    this.router.navigate(['/orders/view', orderId]);
  }

}