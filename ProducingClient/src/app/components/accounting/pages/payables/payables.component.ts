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
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatNativeDateModule } from '@angular/material/core';
import { MatSelectModule } from '@angular/material/select';
import { MatTableModule } from '@angular/material/table';
import { MatTooltipModule } from '@angular/material/tooltip';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { BatchPayVendorDto } from 'src/DTOs/accounting/payables/batchPayVendorDto';
import { VendorPayableGroupDto } from 'src/DTOs/accounting/payables/vendorPayableGroupDto';
import { VendorPayableRowDto } from 'src/DTOs/accounting/payables/vendorPayableRowDto';
import { UpdatePayableRowDto } from 'src/DTOs/accounting/payables/updatePayableRowDto';
import { AccountingService } from '../../services/accounting.service';

type ShowFilter = 'all' | 'unpaid' | 'paid' | 'partial';

@Component({
  selector: 'app-payables',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    FormsModule,
    MatTableModule,
    MatSelectModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatExpansionModule,
    MatCheckboxModule,
    MatTooltipModule
  ],
  templateUrl: './payables.component.html',
  styleUrl: './payables.component.css'
})
export class PayablesComponent implements OnInit {

  private readonly destroyRef = inject(DestroyRef);
  private readonly cdr = inject(ChangeDetectorRef);

  displayedColumns: string[] = [
    'select',
    'expand',
    'documentNumber',
    'shipDate',
    'referenceNumber',
    'originalAmount',
    'amountPaid',
    'remaining',
    'status',
    'checkNumber',
    'discount',
    'paidDate'
  ];

  groupedPayables: VendorPayableGroupDto[] = [];
  allRows: VendorPayableRowDto[] = [];

  vendors: { id: number | null; name: string }[] = [];
  expandedVendorIds = new Set<number | null>();
  expandedRowIds = new Set<number>();

  selectedVendorId: number | null = null;
  fromDate: Date | null = null;
  toDate: Date | null = null;
  showFilter: ShowFilter = 'all';

  totalPayable = 0;
  totalPaid = 0;
  totalRemaining = 0;
  totalRows = 0;
  totalVendors = 0;

  discountDisplays = new Map<number, string>();

  selectedRowIds = new Set<number>();

  showBatchModal = false;
  batchModalRows: VendorPayableRowDto[] = [];
  batchModalAmounts: number[] = [];
  batchCheckNumber = '';
  batchPaidDate = '';
  batchNotes = '';
  isBatchSaving = false;

  constructor(
    private accountingService: AccountingService,
    private router: Router,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.load();
  }

  private load(preserveExpanded = false): void {
    const prevExpandedVendors = preserveExpanded ? new Set(this.expandedVendorIds) : null;
    const prevExpandedRows   = preserveExpanded ? new Set(this.expandedRowIds)   : null;

    this.accountingService.getVendorPayables()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.allRows = res.flatMap(g => g.rows);

          this.discountDisplays.clear();
          for (const row of this.allRows) {
            this.discountDisplays.set(row.orderProductId, this.formatDiscount(row.discount));
          }

          this.extractVendors();
          this.applyFilters();

          // Auto-expand rows that have payment history
          for (const row of this.allRows) {
            if (row.payments?.length > 0) {
              this.expandedRowIds.add(row.orderProductId);
            }
          }

          if (preserveExpanded && prevExpandedVendors) {
            this.expandedVendorIds = prevExpandedVendors;
            // Merge back any newly expanded rows
            for (const id of prevExpandedRows!) this.expandedRowIds.add(id);
          }

          this.cdr.markForCheck();
        },
        error: err => {
          console.error(err);
          this.toastr.error('Failed to load payables.', 'Error');
          this.cdr.markForCheck();
        }
      });
  }

  private extractVendors(): void {
    const map = new Map<number | null, string>();
    for (const row of this.allRows) {
      if (!map.has(row.vendorId)) map.set(row.vendorId, row.vendorName);
    }
    this.vendors = Array.from(map.entries())
      .map(([id, name]) => ({ id, name }))
      .sort((a, b) => a.name.localeCompare(b.name));
  }

  applyFilters(): void {
    let filtered = this.allRows;

    if (this.selectedVendorId !== null) {
      filtered = filtered.filter(x => x.vendorId === this.selectedVendorId);
    }

    if (this.fromDate) {
      const from = this.normalizeDate(this.fromDate);
      filtered = filtered.filter(x => this.normalizeDate(new Date(x.shipDate)) >= from);
    }

    if (this.toDate) {
      const to = this.normalizeDate(this.toDate);
      filtered = filtered.filter(x => this.normalizeDate(new Date(x.shipDate)) <= to);
    }

    if (this.showFilter === 'unpaid') {
      filtered = filtered.filter(x => !x.isPaid && (x.amountPaid ?? 0) === 0);
    } else if (this.showFilter === 'paid') {
      filtered = filtered.filter(x => x.isPaid);
    } else if (this.showFilter === 'partial') {
      filtered = filtered.filter(x => !x.isPaid && (x.amountPaid ?? 0) > 0);
    }

    this.groupedPayables = this.regroup(filtered);
    this.calculateSummary(filtered);

    if (this.selectedVendorId !== null || this.fromDate || this.toDate) {
      this.expandedVendorIds = new Set(this.groupedPayables.map(g => g.vendorId));
    }

    this.cdr.markForCheck();
  }

  toggleVendor(vendorId: number | null, isOpen: boolean) {
    const next = new Set(this.expandedVendorIds);
    if (isOpen) next.add(vendorId); else next.delete(vendorId);
    this.expandedVendorIds = next;
  }

  expandAll() {
    this.expandedVendorIds = new Set(this.groupedPayables.map(g => g.vendorId));
    this.cdr.markForCheck();
  }

  collapseAll() {
    this.expandedVendorIds = new Set();
    this.cdr.markForCheck();
  }

  clearFilters(): void {
    this.selectedVendorId = null;
    this.fromDate = null;
    this.toDate = null;
    this.showFilter = 'all';
    queueMicrotask(() => { this.applyFilters(); this.cdr.markForCheck(); });
  }

  private regroup(rows: VendorPayableRowDto[]): VendorPayableGroupDto[] {
    const map = new Map<number | null, VendorPayableGroupDto>();
    for (const row of rows) {
      if (!map.has(row.vendorId)) {
        map.set(row.vendorId, {
          vendorId: row.vendorId,
          vendorName: row.vendorName,
          rows: [],
          totalAmount: 0,
          totalOriginal: 0,
          totalPaid: 0,
          totalRemaining: 0
        });
      }
      const group = map.get(row.vendorId)!;
      group.rows.push(row);
      group.totalAmount += row.amount;
      group.totalOriginal += row.originalAmount;
      group.totalPaid += row.amountPaid ?? 0;
      group.totalRemaining += this.getRemaining(row);
    }
    return Array.from(map.values()).sort((a, b) => a.vendorName.localeCompare(b.vendorName));
  }

  private calculateSummary(rows: VendorPayableRowDto[]): void {
    this.totalPayable   = rows.reduce((s, r) => s + r.originalAmount, 0);
    this.totalPaid      = rows.reduce((s, r) => s + (r.amountPaid ?? 0), 0);
    this.totalRemaining = rows.reduce((s, r) => s + this.getRemaining(r), 0);
    this.totalRows      = rows.length;
    this.totalVendors   = new Set(rows.map(r => r.vendorId)).size;
  }

  private normalizeDate(date: Date): number {
    return new Date(date.getFullYear(), date.getMonth(), date.getDate()).getTime();
  }

  trackVendor(_: number, item: VendorPayableGroupDto) { return item.vendorId; }
  trackRow(_: number, item: VendorPayableRowDto) { return item.orderProductId; }

  // ─── Row helpers ───────────────────────────────────────────────────────────

  getRemaining(row: VendorPayableRowDto): number {
    return row.originalAmount - (row.amountPaid ?? 0) - (row.discount ?? 0);
  }

  getPaymentStatus(row: VendorPayableRowDto): 'Paid' | 'Partial' | 'Unpaid' | 'Credit' {
    if (row.originalAmount < 0) return 'Credit';
    if (row.isPaid) return 'Paid';
    if ((row.amountPaid ?? 0) > 0) return 'Partial';
    return 'Unpaid';
  }

  // ─── Row selection ─────────────────────────────────────────────────────────

  isRowSelected(row: VendorPayableRowDto): boolean {
    return this.selectedRowIds.has(row.orderProductId);
  }

  onRowSelectChange(row: VendorPayableRowDto, checked: boolean): void {
    if (checked) this.selectedRowIds.add(row.orderProductId);
    else this.selectedRowIds.delete(row.orderProductId);
  }

  private isSelectableRow(row: VendorPayableRowDto): boolean {
    return row.originalAmount >= 0 && this.getRemaining(row) > 0;
  }

  getSelectedRowsForVendor(group: VendorPayableGroupDto): VendorPayableRowDto[] {
    return group.rows.filter(r => this.isSelectableRow(r) && this.selectedRowIds.has(r.orderProductId));
  }

  isAllVendorSelected(group: VendorPayableGroupDto): boolean {
    const selectable = group.rows.filter(r => this.isSelectableRow(r));
    return selectable.length > 0 && selectable.every(r => this.selectedRowIds.has(r.orderProductId));
  }

  isSomeVendorSelected(group: VendorPayableGroupDto): boolean {
    return group.rows.some(r => this.isSelectableRow(r) && this.selectedRowIds.has(r.orderProductId)) && !this.isAllVendorSelected(group);
  }

  toggleAllVendor(group: VendorPayableGroupDto, checked: boolean): void {
    group.rows.filter(r => this.isSelectableRow(r)).forEach(r => {
      if (checked) this.selectedRowIds.add(r.orderProductId);
      else this.selectedRowIds.delete(r.orderProductId);
    });
  }

  // ─── Batch payment modal ───────────────────────────────────────────────────

  openBatchModal(group: VendorPayableGroupDto): void {
    const selected = this.getSelectedRowsForVendor(group);
    if (selected.length === 0) return;
    this.batchModalRows = selected;
    this.batchModalAmounts = selected.map(r => Math.max(0, this.getRemaining(r)));
    this.batchCheckNumber = '';
    this.batchPaidDate = new Date().toISOString().substring(0, 10);
    this.batchNotes = '';
    this.isBatchSaving = false;
    this.showBatchModal = true;
    this.cdr.markForCheck();
  }

  get isBatchModalValid(): boolean {
    return this.batchCheckNumber.trim().length > 0
      && this.batchPaidDate.length > 0
      && this.batchNotes.trim().length > 0
      && this.batchModalAmounts.every(a => a > 0);
  }

  get batchModalTotalOriginal(): number {
    return this.batchModalRows.reduce((s, r) => s + r.originalAmount, 0);
  }

  get batchModalTotalApplied(): number {
    return this.batchModalAmounts.reduce((s, a) => s + (a || 0), 0);
  }

  confirmBatchPayment(): void {
    if (!this.isBatchModalValid || this.isBatchSaving) return;

    this.isBatchSaving = true;
    this.cdr.markForCheck();

    const dto: BatchPayVendorDto = {
      checkNumber: this.batchCheckNumber.trim(),
      paidDate: this.batchPaidDate,
      notes: this.batchNotes.trim(),
      allocations: this.batchModalRows.map((r, i) => ({
        orderProductId: r.orderProductId,
        amount: this.batchModalAmounts[i] ?? 0,
        ...(r.constituentOrderProductIds?.length > 1
          ? { constituentOrderProductIds: r.constituentOrderProductIds }
          : {})
      }))
    };

    const count = this.batchModalRows.length;

    this.accountingService.batchPayVendor(dto)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.closeBatchModal();
          this.selectedRowIds.clear();
          this.toastr.success(
            `${count} line${count !== 1 ? 's' : ''} marked as paid.`,
            'Payment recorded'
          );
          this.load(true);
          this.accountingService.refreshDashboard()
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe();
        },
        error: err => {
          console.error('Batch pay failed', err);
          this.isBatchSaving = false;
          this.toastr.error('Payment could not be saved. Please try again.', 'Error');
          this.cdr.markForCheck();
        }
      });
  }

  cancelBatchPayment(): void {
    this.closeBatchModal();
  }

  private closeBatchModal(): void {
    this.showBatchModal = false;
    this.batchModalRows = [];
    this.batchModalAmounts = [];
    this.batchCheckNumber = '';
    this.batchPaidDate = '';
    this.batchNotes = '';
    this.isBatchSaving = false;
    this.cdr.markForCheck();
  }

  // ─── Inline edits ──────────────────────────────────────────────────────────

  onCheckNumberBlur(row: VendorPayableRowDto): void {
    this.patchRow(row);
  }

  onDiscountInput(row: VendorPayableRowDto, event: Event): void {
    const el = event.target as HTMLInputElement;
    const selStart = el.selectionStart ?? 0;

    const rawBefore = el.value.substring(0, selStart).replace(/[$,]/g, '');
    const charsBeforeCursor = rawBefore.length;

    let cleaned = el.value.replace(/[$,]/g, '').replace(/[^0-9.\-]/g, '');
    const dotIdx = cleaned.indexOf('.');
    if (dotIdx !== -1) {
      cleaned = cleaned.substring(0, dotIdx + 1)
        + cleaned.substring(dotIdx + 1).replace(/\./g, '').substring(0, 2);
    }

    const isNeg = cleaned.startsWith('-');
    const abs = isNeg ? cleaned.substring(1) : cleaned;
    const dotPos = abs.indexOf('.');
    const intStr = dotPos === -1 ? abs : abs.substring(0, dotPos);
    const hasDecimal = dotPos !== -1;
    const decStr = hasDecimal ? abs.substring(dotPos + 1) : '';

    const formattedInt = intStr.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
    const display = cleaned !== ''
      ? (isNeg ? '-' : '') + '$' + formattedInt + (hasDecimal ? '.' + decStr : '')
      : '';

    let count = 0;
    let newCursor = display.length;
    for (let i = 0; i < display.length; i++) {
      if (count >= charsBeforeCursor) { newCursor = i; break; }
      if (display[i] !== '$' && display[i] !== ',') count++;
    }

    this.discountDisplays.set(row.orderProductId, display);
    el.value = display;
    el.setSelectionRange(newCursor, newCursor);

    const numStr = (isNeg ? '-' : '') + intStr + (hasDecimal ? '.' + decStr : '');
    row.discount = numStr !== '' && numStr !== '-' && numStr !== '.' ? parseFloat(numStr) : null;
  }

  onDiscountBlur(row: VendorPayableRowDto, event: Event): void {
    const display = this.formatDiscount(row.discount);
    this.discountDisplays.set(row.orderProductId, display);
    (event.target as HTMLInputElement).value = display;
    this.patchRow(row);
  }

  onPaidDateChange(row: VendorPayableRowDto): void {
    this.patchRow(row);
  }

  formatDiscount(value: number | null | undefined): string {
    if (value == null) return '';
    return new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(value);
  }

  private patchRow(row: VendorPayableRowDto): void {
    const dto: UpdatePayableRowDto = {
      isPaid: row.isPaid,
      checkNumber: row.checkNumber,
      paidDate: row.paidDate,
      discount: row.discount,
      amountPaid: row.amountPaid
    };

    this.accountingService.updatePayableRow(row.orderProductId, dto)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.accountingService.refreshDashboard()
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe();
          const allFiltered = this.groupedPayables.flatMap(g => g.rows);
          this.calculateSummary(allFiltered);
          this.cdr.markForCheck();
        },
        error: err => {
          console.error('Failed to update payable row', err);
          this.toastr.warning('Could not save change. Please retry.', 'Save failed');
        }
      });
  }

  // ─── Payment history sub-rows ──────────────────────────────────────────────

  toggleRowExpand(row: VendorPayableRowDto): void {
    if (this.expandedRowIds.has(row.orderProductId)) {
      this.expandedRowIds.delete(row.orderProductId);
    } else {
      this.expandedRowIds.add(row.orderProductId);
    }
    this.cdr.markForCheck();
  }

  isRowExpanded(row: VendorPayableRowDto): boolean {
    return this.expandedRowIds.has(row.orderProductId);
  }

  hasPaymentHistory(row: VendorPayableRowDto): boolean {
    return row.payments?.length > 0;
  }

  navigateToOrder(orderId: number): void {
    this.router.navigate(['/orders/view', orderId]);
  }
}
