import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatTooltipModule } from '@angular/material/tooltip';
import { ToastrService } from 'ngx-toastr';
import { AgingCustomerGroupDto } from 'src/DTOs/accounting/aging/agingCustomerGroupDto';
import { AgingRowDto } from 'src/DTOs/accounting/aging/agingRowDto';
import { AgingQueryParameters } from 'src/DTOs/accounting/queryParameters/agingQueryParameters';
import { AccountingService } from '../../services/accounting.service';
import { PaginatedResult } from 'src/models/global/responses/paginatedResult';
import { ApAgingShipperEmailModalComponent } from './ap-aging-shipper-email-modal/ap-aging-shipper-email-modal.component';

@Component({
  selector: 'app-ap-aging',
  imports: [
    CommonModule,
    FormsModule,
    MatIconModule,
    MatButtonModule,
    MatTooltipModule
  ],
  templateUrl: './ap-aging.component.html',
  styleUrl: './ap-aging.component.css',
  standalone: true
})
export class ApAgingComponent implements OnInit {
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

  expandedVendors = new Set<number>();

  grandTotal = 0;

  constructor(
    private accountingService: AccountingService,
    private router: Router,
    private dialog: MatDialog,
    private toastr: ToastrService
  ) {}

  ngOnInit() {
    this.fetchData();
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

    this.accountingService.getApAging(params).subscribe({
      next: (res: PaginatedResult<AgingCustomerGroupDto>) => {
        this.data = res.items;
        this.totalCount = res.totalCount;

        this.grandTotal = this.data.reduce(
          (sum, v) => sum + (v.totalOutstanding || 0),
          0
        );

        this.loading = false;

        if (this.pageIndex === 0) {
          this.expandedVendors.clear();
          this.data.forEach(v => this.expandedVendors.add(v.customerId));
        }
      },
      error: () => (this.loading = false)
    });
  }

  onSearchChange() {
    clearTimeout(this.searchTimeout);
    this.searchTimeout = setTimeout(() => {
      this.pageIndex = 0;
      this.fetchData();
    }, 400);
  }

  onPageChange(newPage: number) {
    const maxPage = Math.ceil(this.totalCount / this.pageSize);
    if (newPage < 0 || newPage >= maxPage) return;
    this.pageIndex = newPage;
    this.fetchData();
  }

  toggleVendor(id: number) {
    if (this.expandedVendors.has(id)) {
      this.expandedVendors.delete(id);
    } else {
      this.expandedVendors.add(id);
    }
  }

  get totalPages(): number {
    return Math.ceil(this.totalCount / this.pageSize);
  }

  onViewOrder(orderId: number) {
    this.router.navigate(['/orders/view', orderId]);
  }

  openShipperEmailModal(row: AgingRowDto, vendor: AgingCustomerGroupDto): void {
    const ref = this.dialog.open(ApAgingShipperEmailModalComponent, {
      data: {
        orderId: row.orderId,
        vendorCustomerId: vendor.customerId,
        vendorName: vendor.customerName,
        poNumber: row.legacyPO ?? null,
        pickupNumber: row.pickupNumber ?? null
      },
      minWidth: '520px',
      maxWidth: '90vw',
      disableClose: false
    });

    ref.afterClosed().subscribe(sent => {
      if (sent) this.toastr.success('Shipper confirmation email sent.');
    });
  }
}
