import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { OrderStatusService } from 'src/services/components/orders/order-status.service';
import { GetOrderStatusDto } from 'src/DTOs/orders/orderStatus/getOrderStatusDto';
import { CreateOrderStatusDto } from 'src/DTOs/orders/orderStatus/createOrderStatusDto';
import { ToastrService } from 'ngx-toastr';
import { JwtService } from 'src/services/auth/jwt.service';

@Component({
  selector: 'app-order-status-selector',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './order-status-selector.component.html',
  styleUrls: ['./order-status-selector.component.css']
})
export class OrderStatusSelectorComponent implements OnInit {
  @Input() defaultValue!: number; // REQUIRED by business rule
  @Output() orderStatusSelected = new EventEmitter<number>();

  orderStatuses: GetOrderStatusDto[] = [];
  selectedStatusId: number | undefined;

  private static readonly RESTRICTED_STATUSES = ['posted', 'voided', 'cancelled'];

  // Admin / SuperAdmin
  canManageStatuses = false;
  private canUseRestrictedStatuses = false;

  // UI state
  creatingNewStatus = false;

  // model
  newStatusName = '';

  editingStatus = false;
  editStatusName = '';

  constructor(
    private orderStatusService: OrderStatusService,
    private toastr: ToastrService,
    private jwtService: JwtService
  ) { }

  ngOnInit(): void {
    this.canManageStatuses =
      this.jwtService.hasRole('Admin') ||
      this.jwtService.hasRole('SuperAdmin');

    this.canUseRestrictedStatuses =
      this.jwtService.hasRole('Admin') ||
      this.jwtService.hasRole('Accountant');

    this.loadStatuses();
  }

  loadStatuses() {
    this.orderStatusService.getAllOrderStatuses().subscribe({
      next: (statuses) => {
        this.orderStatuses = this.canUseRestrictedStatuses
          ? statuses
          : statuses.filter(s =>
              !OrderStatusSelectorComponent.RESTRICTED_STATUSES.includes(s.name.toLowerCase())
            );

        // ✅ enforce initial status (business rule)
        if (this.defaultValue && !this.selectedStatusId) {
          this.selectedStatusId = this.defaultValue;
          this.emitSelection();
        }
      },
      error: () => this.toastr.error('Failed to load order statuses.')
    });
  }

  emitSelection() {
    if (this.selectedStatusId) {
      this.orderStatusSelected.emit(this.selectedStatusId);
    }
  }

  // --- CREATE ---
  toggleCreateStatus(event?: Event) {
    event?.preventDefault();
    this.creatingNewStatus = true;
  }

  cancelCreateStatus(event?: Event) {
    event?.preventDefault();
    this.creatingNewStatus = false;
    this.newStatusName = '';
  }

  createOrderStatus() {
    if (!this.canManageStatuses) return;

    if (!this.newStatusName.trim()) {
      this.toastr.error('Order status name cannot be empty.');
      return;
    }

    const dto: CreateOrderStatusDto = {
      name: this.newStatusName.trim()
    };

    this.orderStatusService.createOrderStatus(dto).subscribe({
      next: (created) => {
        // ✅ local update (NO reload)
        this.orderStatuses = [...this.orderStatuses, created];

        // ✅ auto-select newly created status
        this.selectedStatusId = created.orderStatusId;
        this.emitSelection();

        this.toastr.success('Order status created!');
        this.cancelCreateStatus();
      },
      error: () => this.toastr.error('Failed to create order status.')
    });
  }

  startEditStatus() {
    if (!this.selectedStatusId) return;

    const selected = this.orderStatuses.find(
      s => s.orderStatusId === this.selectedStatusId
    );

    if (!selected) return;

    this.editStatusName = selected.name;
    this.editingStatus = true;
    this.creatingNewStatus = false;
  }

  cancelEditStatus() {
    this.editingStatus = false;
    this.editStatusName = '';
  }

  updateOrderStatus() {
    if (!this.canManageStatuses || !this.selectedStatusId) return;

    this.orderStatusService.updateOrderStatus(
      this.selectedStatusId,
      { name: this.editStatusName }
    ).subscribe({
      next: () => {
        const index = this.orderStatuses.findIndex(
          s => s.orderStatusId === this.selectedStatusId
        );

        if (index !== -1) {
          this.orderStatuses = [
            ...this.orderStatuses.slice(0, index),
            {
              ...this.orderStatuses[index],
              name: this.editStatusName
            },
            ...this.orderStatuses.slice(index + 1),
          ];
        }

        this.toastr.success('Order status updated!');
        this.cancelEditStatus();
      },
      error: () => this.toastr.error('Failed to update order status')
    });
  }
}
