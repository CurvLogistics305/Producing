import { CommonModule, NgFor } from '@angular/common';
import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';
import { GetOrderStatusDto } from 'src/DTOs/orders/orderStatus/getOrderStatusDto';
import { UpdateOrderStatusRequestDto } from 'src/DTOs/orders/orderStatusHistory/updateOrderStatusRequestDto';
import { OrderStatusService } from 'src/services/components/orders/order-status.service';
import { OrderService } from 'src/services/components/orders/order.service';
import { UserService } from 'src/services/shared/user.service';
import { PostStatusConfirmComponent } from './post-status-confirm/post-status-confirm.component';

@Component({
  selector: 'app-order-status-change',
  imports: [
    CommonModule,
    FormsModule,
    NgFor
  ],
  templateUrl: './order-status-change.component.html',
  styleUrl: './order-status-change.component.css',
  standalone: true,
})
export class OrderStatusChangeComponent implements OnInit {

  private static readonly RESTRICTED_STATUSES = ['posted', 'voided', 'cancelled'];

  @Output() statusUpdated = new EventEmitter<void>();

  @Input() orderId!: number;

  statuses: GetOrderStatusDto[] = [];

  selectedStatusId?: number | null = null;

  comment?: string;

  private canUseRestrictedStatuses = false;

  constructor(
    private userService: UserService,
    private ordersService: OrderService,
    private orderStatusService: OrderStatusService,
    private toastr: ToastrService,
    private dialog: MatDialog
  ) { }

  ngOnInit() {
    this.canUseRestrictedStatuses =
      this.userService.hasRole('Admin') ||
      this.userService.hasRole('Accountant');

    this.loadStatuses();
  }

  loadStatuses() {
    this.orderStatusService.getAllOrderStatuses().subscribe({
      next: (res) => {
        this.statuses = this.canUseRestrictedStatuses
          ? res
          : res.filter(s =>
              !OrderStatusChangeComponent.RESTRICTED_STATUSES.includes(s.name.toLowerCase())
            );
      }
    });
  }

  private isPostedStatus(statusId: number): boolean {
    const status = this.statuses.find(s => s.orderStatusId === statusId);
    return status?.name?.toLowerCase() === 'posted';
  }

  submit() {
    if (!this.selectedStatusId || !this.comment?.trim()) {
      this.toastr.warning('Status and comment are required.');
      return;
    }

    if (this.isPostedStatus(this.selectedStatusId)) {
      const dialogRef = this.dialog.open(PostStatusConfirmComponent, {
        width: '460px',
        panelClass: 'post-status-dialog-container'
      });

      dialogRef.afterClosed().subscribe((confirmed: boolean) => {
        if (confirmed) {
          this.doSubmit();
        }
      });

      return;
    }

    this.doSubmit();
  }

  private doSubmit(): void {
    const payload: UpdateOrderStatusRequestDto = {
      newStatusId: this.selectedStatusId!,
      updatedByUserId: this.userService.currentUserValue?.userId!,
      comment: this.comment
    };

    this.ordersService.updateOrderStatus(this.orderId, payload).subscribe({
      next: () => {
        this.selectedStatusId = null;
        this.comment = '';
        this.statusUpdated.emit();
        this.toastr.success('Order status updated.');
      }
    });
  }
}
