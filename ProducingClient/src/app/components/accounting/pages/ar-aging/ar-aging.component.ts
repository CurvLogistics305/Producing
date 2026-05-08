import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { AccountingService } from '../../services/accounting.service';
import { AgingCustomerGroupDto } from 'src/DTOs/accounting/aging/agingCustomerGroupDto';
import { AgingQueryParameters } from 'src/DTOs/accounting/queryParameters/agingQueryParameters';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatTooltipModule } from '@angular/material/tooltip';

@Component({
  selector: 'app-ar-aging',
  imports: [
    CommonModule,
    FormsModule,
    MatIconModule,
    MatButtonModule,
    MatTooltipModule
  ],
  templateUrl: './ar-aging.component.html',
  styleUrl: './ar-aging.component.css',
  standalone: true
})
export class ArAgingComponent implements OnInit {
  today = new Date();

  data: AgingCustomerGroupDto[] = [];
  loading = false;

  searchTerm = '';
  private searchTimeout: any;

  pageIndex = 0;
  pageSize = 10;
  totalCount = 0;

  sortField = 'shipDate';
  sortDirection: 'asc' | 'desc' = 'desc';

  expandedCustomers = new Set<number>();

  totalOutstandingAll = 0;
  grandTotal = 0;

  constructor(private accountingService: AccountingService,
    private router: Router
  ) { }

  ngOnInit() {
    this.fetchData();
  }

  onViewOrder(orderId: number) {
    this.router.navigate(['/orders/view', orderId]);
  }

  fetchData() {
    this.loading = true;

    const params: AgingQueryParameters = {
      searchTerm: this.searchTerm,
      pageNumber: this.pageIndex + 1,
      pageSize: this.pageSize,
      sortBy: this.sortField,
      sortDirection: this.sortDirection
    };

    this.accountingService.getArAging(params).subscribe({
      next: res => {
        this.data = res.items;
        this.totalCount = res.totalCount;

        this.totalOutstandingAll = this.data.reduce(
          (sum, c) => sum + (c.totalOutstanding || 0),
          0
        );

        this.loading = false;

        if (this.pageIndex === 0) {
          this.expandedCustomers.clear();
          this.data.forEach(c => this.expandedCustomers.add(c.customerId));
        }

        this.grandTotal = this.data.reduce(
          (sum, c) => sum + (c.totalOutstanding || 0),
          0
        );
      },
      error: () => this.loading = false
    });
  }

  // ✅ Debounced search (IMPORTANT)
  onSearchChange() {
    clearTimeout(this.searchTimeout);

    this.searchTimeout = setTimeout(() => {
      this.pageIndex = 0;
      this.fetchData();
    }, 400);
  }

  // ✅ Safe pagination
  onPageChange(newPage: number) {
    const maxPage = Math.ceil(this.totalCount / this.pageSize);

    if (newPage < 0 || newPage >= maxPage) return;

    this.pageIndex = newPage;
    this.fetchData();
  }

  // ⚠️ Keep minimal sorting (backend controlled)
  onSort(field: string) {
    if (this.sortField === field) {
      this.sortDirection = this.sortDirection === 'asc' ? 'desc' : 'asc';
    } else {
      this.sortField = field;
      this.sortDirection = 'asc';
    }

    this.fetchData();
  }

  // ✅ Expand / collapse
  toggleCustomer(id: number) {
    if (this.expandedCustomers.has(id)) {
      this.expandedCustomers.delete(id);
    } else {
      this.expandedCustomers.add(id);
    }
  }

  // Helpers
  get totalPages(): number {
    return Math.ceil(this.totalCount / this.pageSize);
  }

  formatAmount(value?: number | null): string {
    return value ? value.toLocaleString(undefined, { minimumFractionDigits: 2 }) : '';
  }

}