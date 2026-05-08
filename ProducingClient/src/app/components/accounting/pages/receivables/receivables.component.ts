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
import { BatchReceiveCustomerDto } from 'src/DTOs/accounting/receivables/batchReceiveCustomerDto';
import { ReceivableCustomerGroupDto } from 'src/DTOs/accounting/receivables/receivableCustomerGroupDto';
import { ReceivableRowDto } from 'src/DTOs/accounting/receivables/receivableRowDto';
import { UpdateReceivableRowDto } from 'src/DTOs/accounting/receivables/updateReceivableRowDto';
import { AccountingService } from '../../services/accounting.service';

type ShowFilter = 'all' | 'outstanding' | 'partial' | 'received';

@Component({
  selector: 'app-receivables',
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
  templateUrl: './receivables.component.html',
  styleUrl: './receivables.component.css'
})
export class ReceivablesComponent implements OnInit {

  private readonly destroyRef = inject(DestroyRef);
  private readonly cdr = inject(ChangeDetectorRef);

  displayedColumns: string[] = [
    'select',
    'expand',
    'documentNumber',
    'shipDate',
    'originalAmount',
    'amountReceived',
    'outstanding',
    'status',
    'checkNumber',
    'discount',
    'receivedDate'
  ];

  groupedReceivables: ReceivableCustomerGroupDto[] = [];
  allRows: ReceivableRowDto[] = [];

  customers: { id: number | null; name: string }[] = [];
  expandedCustomerIds = new Set<number | null>();
  expandedRowIds = new Set<number>();

  selectedCustomerId: number | null = null;
  fromDate: Date | null = null;
  toDate: Date | null = null;
  showFilter: ShowFilter = 'all';

  totalReceivable = 0;
  totalReceived = 0;
  totalOutstanding = 0;
  totalRows = 0;
  totalCustomers = 0;

  discountDisplays = new Map<number, string>();

  selectedOrderIds = new Set<number>();

  showBatchModal = false;
  batchModalRows: ReceivableRowDto[] = [];
  batchModalAmounts: number[] = [];
  batchCheckNumber = '';
  batchReceivedDate = '';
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
    const prevExpandedCustomers = preserveExpanded ? new Set(this.expandedCustomerIds) : null;
    const prevExpandedRows = preserveExpanded ? new Set(this.expandedRowIds) : null;

    this.accountingService.getReceivables()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.allRows = res.flatMap(g => g.rows);

          this.discountDisplays.clear();
          for (const row of this.allRows) {
            this.discountDisplays.set(row.orderId, this.formatDiscount(row.receivedDiscount));
          }

          this.extractCustomers();
          this.applyFilters();

          for (const row of this.allRows) {
            if (row.payments?.length > 0) {
              this.expandedRowIds.add(row.orderId);
            }
          }

          if (preserveExpanded && prevExpandedCustomers) {
            this.expandedCustomerIds = prevExpandedCustomers;
            for (const id of prevExpandedRows!) this.expandedRowIds.add(id);
          }

          this.cdr.markForCheck();
        },
        error: err => {
          console.error(err);
          this.toastr.error('Failed to load receivables.', 'Error');
          this.cdr.markForCheck();
        }
      });
  }

  private extractCustomers(): void {
    const map = new Map<number | null, string>();
    for (const row of this.allRows) {
      if (!map.has(row.buyerCustomerId)) map.set(row.buyerCustomerId, row.buyerCustomerName);
    }
    this.customers = Array.from(map.entries())
      .map(([id, name]) => ({ id, name }))
      .sort((a, b) => a.name.localeCompare(b.name));
  }

  applyFilters(): void {
    let filtered = this.allRows;

    if (this.selectedCustomerId !== null) {
      filtered = filtered.filter(x => x.buyerCustomerId === this.selectedCustomerId);
    }

    if (this.fromDate) {
      const from = this.normalizeDate(this.fromDate);
      filtered = filtered.filter(x => this.normalizeDate(new Date(x.shipDate)) >= from);
    }

    if (this.toDate) {
      const to = this.normalizeDate(this.toDate);
      filtered = filtered.filter(x => this.normalizeDate(new Date(x.shipDate)) <= to);
    }

    if (this.showFilter === 'outstanding') {
      filtered = filtered.filter(x => !x.isReceived && (x.amountReceived ?? 0) === 0);
    } else if (this.showFilter === 'received') {
      filtered = filtered.filter(x => x.isReceived);
    } else if (this.showFilter === 'partial') {
      filtered = filtered.filter(x => !x.isReceived && (x.amountReceived ?? 0) > 0);
    }

    this.groupedReceivables = this.regroup(filtered);
    this.calculateSummary(filtered);

    if (this.selectedCustomerId !== null || this.fromDate || this.toDate) {
      this.expandedCustomerIds = new Set(this.groupedReceivables.map(g => g.customerId));
    }

    this.cdr.markForCheck();
  }

  toggleCustomer(customerId: number | null, isOpen: boolean) {
    const next = new Set(this.expandedCustomerIds);
    if (isOpen) next.add(customerId); else next.delete(customerId);
    this.expandedCustomerIds = next;
  }

  expandAll() {
    this.expandedCustomerIds = new Set(this.groupedReceivables.map(g => g.customerId));
    this.cdr.markForCheck();
  }

  collapseAll() {
    this.expandedCustomerIds = new Set();
    this.cdr.markForCheck();
  }

  clearFilters(): void {
    this.selectedCustomerId = null;
    this.fromDate = null;
    this.toDate = null;
    this.showFilter = 'all';
    queueMicrotask(() => { this.applyFilters(); this.cdr.markForCheck(); });
  }

  private regroup(rows: ReceivableRowDto[]): ReceivableCustomerGroupDto[] {
    const map = new Map<number | null, ReceivableCustomerGroupDto>();
    for (const row of rows) {
      if (!map.has(row.buyerCustomerId)) {
        map.set(row.buyerCustomerId, {
          customerId: row.buyerCustomerId,
          customerName: row.buyerCustomerName,
          rows: [],
          totalAmount: 0,
          totalOriginal: 0,
          totalReceived: 0,
          totalOutstanding: 0
        });
      }
      const group = map.get(row.buyerCustomerId)!;
      group.rows.push(row);
      group.totalAmount += row.totalAmount;
      group.totalOriginal += row.totalAmount;
      group.totalReceived += row.amountReceived ?? 0;
      group.totalOutstanding += this.getOutstanding(row);
    }
    return Array.from(map.values()).sort((a, b) => a.customerName.localeCompare(b.customerName));
  }

  private calculateSummary(rows: ReceivableRowDto[]): void {
    this.totalReceivable  = rows.reduce((s, r) => s + r.totalAmount, 0);
    this.totalReceived    = rows.reduce((s, r) => s + (r.amountReceived ?? 0), 0);
    this.totalOutstanding = rows.reduce((s, r) => s + this.getOutstanding(r), 0);
    this.totalRows        = rows.length;
    this.totalCustomers   = new Set(rows.map(r => r.buyerCustomerId)).size;
  }

  private normalizeDate(date: Date): number {
    return new Date(date.getFullYear(), date.getMonth(), date.getDate()).getTime();
  }

  trackCustomer(_: number, item: ReceivableCustomerGroupDto) { return item.customerId; }
  trackRow(_: number, item: ReceivableRowDto) { return item.orderId; }

  // ─── Row helpers ───────────────────────────────────────────────────────────

  getOutstanding(row: ReceivableRowDto): number {
    return row.totalAmount - (row.amountReceived ?? 0) - (row.receivedDiscount ?? 0);
  }

  getOverpayment(row: ReceivableRowDto): number {
    return Math.max(0, -this.getOutstanding(row));
  }

  getReceiptStatus(row: ReceivableRowDto): 'Received' | 'Partial' | 'Outstanding' | 'Credit' {
    const outstanding = this.getOutstanding(row);
    if (outstanding < 0) return 'Credit';
    if (row.isReceived) return 'Received';
    if ((row.amountReceived ?? 0) > 0) return 'Partial';
    return 'Outstanding';
  }

  getBatchRowOverpayment(index: number): number {
    const row = this.batchModalRows[index];
    if (!row) return 0;
    const outstanding = Math.max(0, this.getOutstanding(row));
    return Math.max(0, (this.batchModalAmounts[index] ?? 0) - outstanding);
  }

  get batchModalTotalOverpayment(): number {
    return this.batchModalRows.reduce((s, _, i) => s + this.getBatchRowOverpayment(i), 0);
  }

  // ─── Row selection ─────────────────────────────────────────────────────────

  isRowSelected(row: ReceivableRowDto): boolean {
    return this.selectedOrderIds.has(row.orderId);
  }

  onRowSelectChange(row: ReceivableRowDto, checked: boolean): void {
    if (checked) this.selectedOrderIds.add(row.orderId);
    else this.selectedOrderIds.delete(row.orderId);
  }

  private isSelectableRow(row: ReceivableRowDto): boolean {
    return !row.isReceived && this.getOutstanding(row) > 0;
  }

  getSelectedRowsForCustomer(group: ReceivableCustomerGroupDto): ReceivableRowDto[] {
    return group.rows.filter(r => this.isSelectableRow(r) && this.selectedOrderIds.has(r.orderId));
  }

  isAllCustomerSelected(group: ReceivableCustomerGroupDto): boolean {
    const selectable = group.rows.filter(r => this.isSelectableRow(r));
    return selectable.length > 0 && selectable.every(r => this.selectedOrderIds.has(r.orderId));
  }

  isSomeCustomerSelected(group: ReceivableCustomerGroupDto): boolean {
    return group.rows.some(r => this.isSelectableRow(r) && this.selectedOrderIds.has(r.orderId)) && !this.isAllCustomerSelected(group);
  }

  toggleAllCustomer(group: ReceivableCustomerGroupDto, checked: boolean): void {
    group.rows.filter(r => this.isSelectableRow(r)).forEach(r => {
      if (checked) this.selectedOrderIds.add(r.orderId);
      else this.selectedOrderIds.delete(r.orderId);
    });
  }

  // ─── Batch receipt modal ───────────────────────────────────────────────────

  openBatchModal(group: ReceivableCustomerGroupDto): void {
    const selected = this.getSelectedRowsForCustomer(group);
    if (selected.length === 0) return;
    this.batchModalRows = selected;
    this.batchModalAmounts = selected.map(r => Math.max(0, this.getOutstanding(r))); // pre-fill with outstanding, accountant may enter more
    this.batchCheckNumber = '';
    this.batchReceivedDate = new Date().toISOString().substring(0, 10);
    this.batchNotes = '';
    this.isBatchSaving = false;
    this.showBatchModal = true;
    this.cdr.markForCheck();
  }

  get isBatchModalValid(): boolean {
    return this.batchCheckNumber.trim().length > 0
      && this.batchReceivedDate.length > 0
      && this.batchNotes.trim().length > 0
      && this.batchModalAmounts.every(a => a > 0);
  }

  get batchModalTotalOriginal(): number {
    return this.batchModalRows.reduce((s, r) => s + r.totalAmount, 0);
  }

  get batchModalTotalApplied(): number {
    return this.batchModalAmounts.reduce((s, a) => s + (a || 0), 0);
  }

  confirmBatchReceipt(): void {
    if (!this.isBatchModalValid || this.isBatchSaving) return;

    this.isBatchSaving = true;
    this.cdr.markForCheck();

    const dto: BatchReceiveCustomerDto = {
      checkNumber: this.batchCheckNumber.trim(),
      receivedDate: this.batchReceivedDate,
      notes: this.batchNotes.trim(),
      allocations: this.batchModalRows.map((r, i) => ({
        orderId: r.orderId,
        amount: this.batchModalAmounts[i] ?? 0
      }))
    };

    const count = this.batchModalRows.length;

    this.accountingService.batchReceiveCustomer(dto)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.closeBatchModal();
          this.selectedOrderIds.clear();
          this.toastr.success(
            `${count} order${count !== 1 ? 's' : ''} marked as received.`,
            'Receipt recorded'
          );
          this.load(true);
          this.accountingService.refreshDashboard()
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe();
        },
        error: err => {
          console.error('Batch receive failed', err);
          this.isBatchSaving = false;
          this.toastr.error('Receipt could not be saved. Please try again.', 'Error');
          this.cdr.markForCheck();
        }
      });
  }

  cancelBatchReceipt(): void {
    this.closeBatchModal();
  }

  private closeBatchModal(): void {
    this.showBatchModal = false;
    this.batchModalRows = [];
    this.batchModalAmounts = [];
    this.batchCheckNumber = '';
    this.batchReceivedDate = '';
    this.batchNotes = '';
    this.isBatchSaving = false;
    this.cdr.markForCheck();
  }

  // ─── Inline edits ──────────────────────────────────────────────────────────

  onCheckNumberBlur(row: ReceivableRowDto): void {
    this.patchRow(row);
  }

  onDiscountInput(row: ReceivableRowDto, event: Event): void {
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

    this.discountDisplays.set(row.orderId, display);
    el.value = display;
    el.setSelectionRange(newCursor, newCursor);

    const numStr = (isNeg ? '-' : '') + intStr + (hasDecimal ? '.' + decStr : '');
    row.receivedDiscount = numStr !== '' && numStr !== '-' && numStr !== '.' ? parseFloat(numStr) : null;
  }

  onDiscountBlur(row: ReceivableRowDto, event: Event): void {
    const display = this.formatDiscount(row.receivedDiscount);
    this.discountDisplays.set(row.orderId, display);
    (event.target as HTMLInputElement).value = display;
    this.patchRow(row);
  }

  onReceivedDateChange(row: ReceivableRowDto): void {
    this.patchRow(row);
  }

  formatDiscount(value: number | null | undefined): string {
    if (value == null) return '';
    return new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(value);
  }

  private patchRow(row: ReceivableRowDto): void {
    const dto: UpdateReceivableRowDto = {
      isReceived: row.isReceived,
      receivedCheckNumber: row.receivedCheckNumber,
      receivedDate: row.receivedDate,
      receivedDiscount: row.receivedDiscount
    };

    this.accountingService.updateReceivableRow(row.orderId, dto)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.accountingService.refreshDashboard()
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe();
          const allFiltered = this.groupedReceivables.flatMap(g => g.rows);
          this.calculateSummary(allFiltered);
          this.cdr.markForCheck();
        },
        error: err => {
          console.error('Failed to update receivable row', err);
          this.toastr.warning('Could not save change. Please retry.', 'Save failed');
        }
      });
  }

  // ─── Payment history sub-rows ──────────────────────────────────────────────

  toggleRowExpand(row: ReceivableRowDto): void {
    if (this.expandedRowIds.has(row.orderId)) {
      this.expandedRowIds.delete(row.orderId);
    } else {
      this.expandedRowIds.add(row.orderId);
    }
    this.cdr.markForCheck();
  }

  isRowExpanded(row: ReceivableRowDto): boolean {
    return this.expandedRowIds.has(row.orderId);
  }

  hasPaymentHistory(row: ReceivableRowDto): boolean {
    return row.payments?.length > 0;
  }

  navigateToOrder(orderId: number): void {
    this.router.navigate(['/orders/view', orderId]);
  }
}
