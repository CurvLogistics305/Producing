import { CommonModule, NgIf } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { OrderNavigationResponseDto } from 'src/DTOs/orders/orderSummary/orderNavigationResponseDto';
import { OrderSummaryDto } from 'src/DTOs/orders/orderSummary/orderSummaryDto';
import { OrderService } from 'src/services/components/orders/order.service';
import { UserService } from 'src/services/shared/user.service';

@Component({
  selector: 'app-order-navigator-legacy',
  imports: [
    CommonModule,
    FormsModule,
    NgIf
  ],
  templateUrl: './order-navigator-legacy.component.html',
  styleUrl: './order-navigator-legacy.component.css',
  standalone: true
})
export class OrderNavigatorLegacyComponent implements OnInit {

  isExpanded = true;

  summary: OrderSummaryDto | null = null;

  currentLegacyPO: number | null = null;
  previousLegacyPO: number | null = null;
  nextLegacyPO: number | null = null;
  minLegacyPO: number | null = null;
  maxLegacyPO: number | null = null;

  searchLegacyPO: number | null = null;

  loading = false;
  noOrders = false;

  private scopedUserId: string | undefined;

  sections = { route: true, transportation: true, products: true, financials: true };

  toggleSection(key: keyof typeof this.sections) {
    this.sections[key] = !this.sections[key];
  }

  constructor(
    private orderService: OrderService,
    private userService: UserService,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    const isSalesPerson = this.userService.hasRole('SalesPerson');
    this.scopedUserId = isSalesPerson
      ? (this.userService.currentUserValue?.userId ?? undefined)
      : undefined;

    this.loadLatestLegacyOrder();
  }

  private loadLatestLegacyOrder() {

    this.loading = true;

    this.orderService.getMaxLegacyPO(this.scopedUserId).subscribe({
      next: (maxPo) => {

        if (maxPo === 0) {
          this.noOrders = true;
          this.loading = false;
          return;
        }

        this.loadLegacyPO(maxPo);
      },
      error: () => {
        this.loading = false;
        this.noOrders = true;
        this.toastr.error('Failed to load orders.');
      }
    });

  }

  /**
   * Loads any Legacy PO via backend navigation logic.
   */
  loadLegacyPO(po: number) {
    this.loading = true;

    this.orderService.getOrderSummaryByLegacyPO(po, this.scopedUserId).subscribe({
      next: (res) => {
        this.loading = false;

        if (!res || !res.current) {
          this.toastr.info(`Legacy PO #${po} does not exist`);
          return;
        }

        this.applyNavigation(res);
      },
      error: (err) => {
        this.loading = false;

        if (err.status === 404) {
          this.toastr.info(`Legacy PO #${po} not found.`);
          return;
        }

        this.toastr.error('Failed to load order.');
      }
    });
  }

  /**
   * Navigate to previous existing Legacy PO.
   */
  goPrevious() {
    if (!this.currentLegacyPO) return;
    if (!this.previousLegacyPO) return;

    this.loading = true;

    this.orderService.goToPreviousLegacyPO(this.currentLegacyPO, this.scopedUserId).subscribe({
      next: (res) => {
        this.loading = false;
        this.applyNavigation(res);
      },
      error: () => {
        this.loading = false;
        this.toastr.error('Failed to load previous order');
      }
    });
  }

  /**
   * Navigate to next existing Legacy PO.
   */
  goNext() {
    if (!this.currentLegacyPO) return;
    if (!this.nextLegacyPO) return;

    this.loading = true;

    this.orderService.goToNextLegacyPO(this.currentLegacyPO, this.scopedUserId).subscribe({
      next: (res) => {
        this.loading = false;
        this.applyNavigation(res);
      },
      error: () => {
        this.loading = false;
        this.toastr.error('Failed to load next order');
      }
    });
  }

  /**
   * Search by Legacy PO using input box.
   */
  goSearch() {
    if (!this.searchLegacyPO) {
      this.toastr.warning('Please enter a Legacy PO number.');
      return;
    }

    this.loadLegacyPO(this.searchLegacyPO);
  }

  /**
   * Applies navigation response from backend.
   */
  private applyNavigation(res: OrderNavigationResponseDto) {

    this.noOrders = false;

    if (!res.current) {
      this.toastr.warning('Order not found.');
      return;
    }

    this.summary = res.current;

    this.currentLegacyPO = res.current.legacyPO ?? null;
    this.previousLegacyPO = res.previousPO ?? null;
    this.nextLegacyPO = res.nextPO ?? null;

    this.minLegacyPO = res.minPO;
    this.maxLegacyPO = res.maxPO;

    this.searchLegacyPO = this.currentLegacyPO;
  }

  onLegacyPoKeydown(event: KeyboardEvent) {
    if (event.key === 'Enter') {
      event.preventDefault();
      this.goSearch();
    }
  }
}