import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  DestroyRef,
  Input,
  OnChanges,
  OnInit,
  inject
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { RouterModule } from '@angular/router';
import { Subject, switchMap, tap } from 'rxjs';
import { ToastrService } from 'ngx-toastr';

import { SalesPersonOrderRowDto } from 'src/DTOs/accounting/salesPeople/salesPersonOrderRowDto';
import { SalesPersonOrderQueryParameters } from 'src/DTOs/accounting/salesPeople/salesPersonOrderQueryParameters';
import { AccountingService } from 'src/app/components/accounting/services/accounting.service';

@Component({
  selector: 'app-sp-orders-table',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    FormsModule,
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    RouterModule
  ],
  templateUrl: './sp-orders-table.component.html',
  styleUrl: './sp-orders-table.component.css'
})
export class SpOrdersTableComponent implements OnInit, OnChanges {
  @Input() userId!: string;
  @Input() scope: 'created' | 'shared' = 'created';
  @Input() dateFrom: string = '';
  @Input() dateTo: string = '';

  private readonly destroyRef = inject(DestroyRef);
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly toastr = inject(ToastrService);
  private readonly accountingService = inject(AccountingService);

  private load$ = new Subject<void>();

  loading = false;
  rows: SalesPersonOrderRowDto[] = [];
  totalCount = 0;
  pageNumber = 1;
  pageSize = 15;
  selectedStatusId: number | null = null;

  cols = ['orderId', 'customer', 'shipDate', 'status', 'revenue', 'cogs', 'grossProfit'];

  statuses = [
    { id: 1, name: 'Order' },
    { id: 2, name: 'Pre-Staged' },
    { id: 3, name: 'Shipped' },
    { id: 4, name: 'Delivered' },
    { id: 5, name: 'Hold' },
    { id: 6, name: 'Posted' },
    { id: 7, name: 'Voided' },
    { id: 8, name: 'Cancelled' }
  ];

  get totalPages(): number {
    return Math.ceil(this.totalCount / this.pageSize);
  }

  ngOnInit(): void {
    this.load$.pipe(
      tap(() => { this.loading = true; this.cdr.markForCheck(); }),
      switchMap(() => {
        const p: SalesPersonOrderQueryParameters = {
          scope: this.scope,
          statusId: this.selectedStatusId,
          dateFrom: this.dateFrom || null,
          dateTo: this.dateTo || null,
          pageNumber: this.pageNumber,
          pageSize: this.pageSize
        };
        return this.accountingService.getSalesPersonOrders(this.userId, p);
      }),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe({
      next: result => {
        this.rows = result.items;
        this.totalCount = result.totalCount;
        this.loading = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.toastr.error('Failed to load orders');
        this.loading = false;
        this.cdr.markForCheck();
      }
    });

    this.load$.next();
  }

  ngOnChanges(): void {
    this.pageNumber = 1;
    if (this.userId) this.load$.next();
  }

  onStatusChange(): void {
    this.pageNumber = 1;
    this.load$.next();
  }

  prevPage(): void {
    if (this.pageNumber > 1) { this.pageNumber--; this.load$.next(); }
  }

  nextPage(): void {
    if (this.pageNumber < this.totalPages) { this.pageNumber++; this.load$.next(); }
  }

  statusBadgeClass(statusId: number): string {
    const map: Record<number, string> = {
      1: 'status-order',
      2: 'status-prestaged',
      3: 'status-shipped',
      4: 'status-delivered',
      5: 'status-hold',
      6: 'status-posted',
      7: 'status-voided',
      8: 'status-cancelled'
    };
    return map[statusId] ?? '';
  }
}
