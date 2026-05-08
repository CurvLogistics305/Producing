import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  DestroyRef,
  OnInit,
  inject
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { MatTabsModule } from '@angular/material/tabs';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ToastrService } from 'ngx-toastr';
import { CommissionEditorComponent } from 'src/app/components/shared/commission-editor/commission-editor.component';
import { GetUserDto } from 'src/DTOs/user/getUserDto';
import { UserService } from 'src/services/shared/user.service';
import { AccountingService } from '../../../services/accounting.service';
import { SalesPersonSummaryDto } from 'src/DTOs/accounting/salesPeople/salesPersonSummaryDto';
import { SpSummaryComponent } from './sp-summary/sp-summary.component';
import { SpOrdersTableComponent } from './sp-orders-table/sp-orders-table.component';
import { SpCustomersTableComponent } from './sp-customers-table/sp-customers-table.component';

@Component({
  selector: 'app-sales-people-detail',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    FormsModule,
    MatTabsModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    CommissionEditorComponent,
    SpSummaryComponent,
    SpOrdersTableComponent,
    SpCustomersTableComponent
  ],
  templateUrl: './sales-people-detail.component.html',
  styleUrl: './sales-people-detail.component.css'
})
export class SalesPeopleDetailComponent implements OnInit {
  private readonly destroyRef = inject(DestroyRef);
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly toastr = inject(ToastrService);
  private readonly route = inject(ActivatedRoute);
  private readonly userService = inject(UserService);
  private readonly accountingService = inject(AccountingService);

  userId!: string;
  user: GetUserDto | null = null;
  userLoading = false;

  summary: SalesPersonSummaryDto | null = null;
  summaryLoading = false;

  dateFrom: string = this.firstDayOfYear();
  dateTo: string = this.today();

  ngOnInit(): void {
    this.userId = this.route.snapshot.paramMap.get('id')!;
    this.loadUser();
    this.loadSummary();
  }

  private loadUser(): void {
    this.userLoading = true;
    this.userService.getUserById(this.userId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: u => {
          this.user = u;
          this.userLoading = false;
          this.cdr.markForCheck();
        },
        error: () => {
          this.userLoading = false;
          this.cdr.markForCheck();
        }
      });
  }

  loadSummary(): void {
    this.summaryLoading = true;
    this.accountingService.getSalesPersonSummary(this.userId, this.dateFrom, this.dateTo)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: s => {
          this.summary = s;
          this.summaryLoading = false;
          this.cdr.markForCheck();
        },
        error: () => {
          this.toastr.error('Failed to load summary');
          this.summaryLoading = false;
          this.cdr.markForCheck();
        }
      });
  }

  applyDates(): void { this.loadSummary(); }

  setThisMonth(): void {
    const now = new Date();
    this.dateFrom = this.fmt(new Date(now.getFullYear(), now.getMonth(), 1));
    this.dateTo = this.today();
    this.loadSummary();
  }

  setLastMonth(): void {
    const now = new Date();
    const first = new Date(now.getFullYear(), now.getMonth() - 1, 1);
    const last  = new Date(now.getFullYear(), now.getMonth(), 0);
    this.dateFrom = this.fmt(first);
    this.dateTo   = this.fmt(last);
    this.loadSummary();
  }

  setThisQuarter(): void {
    const now = new Date();
    const q = Math.floor(now.getMonth() / 3);
    this.dateFrom = this.fmt(new Date(now.getFullYear(), q * 3, 1));
    this.dateTo   = this.today();
    this.loadSummary();
  }

  setLastQuarter(): void {
    const now = new Date();
    const q = Math.floor(now.getMonth() / 3);
    const pq = q === 0 ? 3 : q - 1;
    const yr = q === 0 ? now.getFullYear() - 1 : now.getFullYear();
    this.dateFrom = this.fmt(new Date(yr, pq * 3, 1));
    this.dateTo   = this.fmt(new Date(yr, pq * 3 + 3, 0));
    this.loadSummary();
  }

  setThisYear(): void {
    this.dateFrom = this.firstDayOfYear();
    this.dateTo   = this.today();
    this.loadSummary();
  }

  private fmt(d: Date): string {
    return d.toISOString().slice(0, 10);
  }

  private today(): string { return this.fmt(new Date()); }

  private firstDayOfYear(): string {
    return `${new Date().getFullYear()}-01-01`;
  }
}
