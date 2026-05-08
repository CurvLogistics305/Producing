import { CommonModule, NgIf } from '@angular/common';
import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { OrderNavigationResponseDto } from 'src/DTOs/orders/orderSummary/orderNavigationResponseDto';
import { OrderSummaryDto } from 'src/DTOs/orders/orderSummary/orderSummaryDto';
import { OrderService } from 'src/services/components/orders/order.service';

@Component({
  selector: 'app-order-navigator',
  imports: [
    CommonModule,
    FormsModule,
    NgIf
  ],
  templateUrl: './order-navigator.component.html',
  styleUrl: './order-navigator.component.css',
  standalone: true
})
export class OrderNavigatorComponent implements OnInit {

  isExpanded = true;

  summary: OrderSummaryDto | null = null;

  currentPO: number | null = null;
  previousPO: number | null = null;
  nextPO: number | null = null;
  minPO: number | null = null;
  maxPO: number | null = null;

  searchPO: number | null = null;

  loading = false;
  noOrders = false;

  constructor(
    private orderService: OrderService,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.loadLatestOrder();
  }

  /**
   * Loads the latest existing order based on MAX PO.
   */
  private loadLatestOrder() {
    this.loading = true;

    this.orderService.getCurrentPO().subscribe({
      next: (counterPO) => {
        if (!counterPO || counterPO === 0) {
          this.noOrders = true;
          this.loading = false;
          return;
        }

        this.loadPO(counterPO);
      },
      error: () => {
        this.noOrders = true;
        this.loading = false;
      }
    });
  }

  /**
   * Loads any PO via backend navigation logic.
   */
  loadPO(po: number) {
    this.loading = true;

    this.orderService.getOrderSummaryByPO(po).subscribe({
      next: (res) => {
        this.loading = false;

        if (!res || !res.current) {
          this.toastr.info(`PO #${po} does not exist`);
          return;
        }

        this.applyNavigation(res);
      },
      error: (err) => {
        this.loading = false;

        if (err.status === 404) {
          this.toastr.info(`PO #${po} not found.`);
          return;
        }

        this.toastr.error('Failed to load order.');
      }
    });
  }

  /**
   * Navigate to previous existing PO.
   */
  goPrevious() {
    if (!this.currentPO) return;
    if (!this.previousPO) return;

    this.loading = true;

    this.orderService.goToPreviousPO(this.currentPO).subscribe({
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
   * Navigate to next existing PO.
   */
  goNext() {
    if (!this.currentPO) return;
    if (!this.nextPO) return;

    this.loading = true;

    this.orderService.goToNextPO(this.currentPO).subscribe({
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
   * Search by PO using input box.
   */
  goSearch() {
    if (!this.searchPO) {
      this.toastr.warning('Please enter a PO number.');
      return;
    }

    this.loadPO(this.searchPO);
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
    this.currentPO = res.current.poNumber ?? null;
    this.previousPO = res.previousPO ?? null;
    this.nextPO = res.nextPO ?? null;
    this.minPO = res.minPO;
    this.maxPO = res.maxPO;

    this.searchPO = this.currentPO;
  }

  onPoKeydown(event: KeyboardEvent) {
    if (event.key === 'Enter') {
      event.preventDefault();
      this.goSearch();
    }
  }
}