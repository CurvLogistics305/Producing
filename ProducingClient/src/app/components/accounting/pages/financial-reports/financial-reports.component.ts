import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  DestroyRef,
  inject,
  OnInit
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatTabsModule } from '@angular/material/tabs';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ToastrService } from 'ngx-toastr';
import { AccountingService } from '../../services/accounting.service';
import { FinancialQueryParameters } from 'src/DTOs/accounting/financialReports/financialQueryParameters';
import { FinancialSummaryDto } from 'src/DTOs/accounting/financialReports/financialSummaryDto';
import { SalesPerformanceRowDto } from 'src/DTOs/accounting/financialReports/salesPerformanceRowDto';
import { CustomerPerformanceRowDto } from 'src/DTOs/accounting/financialReports/customerPerformanceRowDto';
import { VendorSpendRowDto } from 'src/DTOs/accounting/financialReports/vendorSpendRowDto';

@Component({
  selector: 'app-financial-reports',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    FormsModule,
    MatTabsModule,
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule
  ],
  templateUrl: './financial-reports.component.html',
  styleUrl: './financial-reports.component.css'
})
export class FinancialReportsComponent implements OnInit {
  private readonly destroyRef = inject(DestroyRef);
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly toastr = inject(ToastrService);
  private readonly accountingService = inject(AccountingService);

  loading = false;
  activeTab = 0;

  dateFrom: string = this.firstDayOfYear();
  dateTo: string = this.today();

  summary: FinancialSummaryDto | null = null;
  salesRows: SalesPerformanceRowDto[] = [];
  customerRows: CustomerPerformanceRowDto[] = [];
  vendorRows: VendorSpendRowDto[] = [];

  readonly colsSales = ['rank', 'name', 'orders', 'revenue', 'cogs', 'grossProfit', 'margin', 'commission'];
  readonly colsCustomer = ['rank', 'name', 'orders', 'revenue', 'grossProfit', 'margin', 'creditBalance', 'outstanding', 'avgDays'];
  readonly colsVendor = ['rank', 'name', 'lines', 'totalCost', 'paid', 'outstanding', 'avgDays'];

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.cdr.markForCheck();

    const params: FinancialQueryParameters = {
      dateFrom: this.dateFrom || null,
      dateTo: this.dateTo || null
    };

    this.accountingService.getFinancialReport(params)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: res => {
          this.summary = res.summary;
          this.salesRows = res.salesPerformance;
          this.customerRows = res.customerPerformance;
          this.vendorRows = res.vendorSpend;
          this.loading = false;
          this.cdr.markForCheck();
        },
        error: () => {
          this.toastr.error('Failed to load financial report.');
          this.loading = false;
          this.cdr.markForCheck();
        }
      });
  }

  // ── Preset date helpers ────────────────────────────────────────────────────

  setThisMonth(): void {
    const now = new Date();
    this.dateFrom = this.fmt(new Date(now.getFullYear(), now.getMonth(), 1));
    this.dateTo   = this.today();
    this.load();
  }

  setLastMonth(): void {
    const now = new Date();
    const first = new Date(now.getFullYear(), now.getMonth() - 1, 1);
    const last  = new Date(now.getFullYear(), now.getMonth(), 0);
    this.dateFrom = this.fmt(first);
    this.dateTo   = this.fmt(last);
    this.load();
  }

  setThisQuarter(): void {
    const now = new Date();
    const qStart = Math.floor(now.getMonth() / 3) * 3;
    this.dateFrom = this.fmt(new Date(now.getFullYear(), qStart, 1));
    this.dateTo   = this.today();
    this.load();
  }

  setLastQuarter(): void {
    const now = new Date();
    const qStart = Math.floor(now.getMonth() / 3) * 3 - 3;
    const year   = qStart < 0 ? now.getFullYear() - 1 : now.getFullYear();
    const qMod   = ((qStart % 12) + 12) % 12;
    this.dateFrom = this.fmt(new Date(year, qMod, 1));
    this.dateTo   = this.fmt(new Date(year, qMod + 3, 0));
    this.load();
  }

  setThisYear(): void {
    this.dateFrom = this.firstDayOfYear();
    this.dateTo   = this.today();
    this.load();
  }

  // ── Styling helpers ────────────────────────────────────────────────────────

  marginClass(pct: number): string {
    if (pct >= 20) return 'badge-green';
    if (pct >= 10) return 'badge-amber';
    return 'badge-red';
  }

  periodTotals(): { revenue: number; cogs: number; grossProfit: number; orderCount: number } {
    if (!this.summary) return { revenue: 0, cogs: 0, grossProfit: 0, orderCount: 0 };
    return {
      revenue:     this.summary.periodBreakdown.reduce((s, r) => s + r.revenue, 0),
      cogs:        this.summary.periodBreakdown.reduce((s, r) => s + r.cogs, 0),
      grossProfit: this.summary.periodBreakdown.reduce((s, r) => s + r.grossProfit, 0),
      orderCount:  this.summary.periodBreakdown.reduce((s, r) => s + r.orderCount, 0)
    };
  }

  // ── Private ────────────────────────────────────────────────────────────────

  private fmt(d: Date): string {
    return d.toISOString().slice(0, 10);
  }

  private today(): string {
    return this.fmt(new Date());
  }

  private firstDayOfYear(): string {
    return `${new Date().getFullYear()}-01-01`;
  }
}
