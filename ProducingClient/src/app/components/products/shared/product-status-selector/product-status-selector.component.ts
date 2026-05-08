import { NgFor, NgIf } from '@angular/common';
import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { CreateProductStatusDto } from 'src/DTOs/products/productStatus/createProductStatusDto';
import { GetProductStatusDto } from 'src/DTOs/products/productStatus/getProductStatusDto';
import { UpdateProductStatusDto } from 'src/DTOs/products/productStatus/updateProductStatusDto';
import { JwtService } from 'src/services/auth/jwt.service';
import { ProductStatusService } from 'src/services/components/products/product-status.service';

@Component({
  selector: 'app-product-status-selector',
  standalone: true,
  imports: [
    FormsModule,
    NgIf,
    NgFor
  ],
  templateUrl: './product-status-selector.component.html',
  styleUrl: './product-status-selector.component.css'
})
export class ProductStatusSelectorComponent implements OnInit {
  @Output() productStatusSelected = new EventEmitter<number>();

  productStatuses: GetProductStatusDto[] = [];
  selectedStatusId: number | undefined;

  // Admin/SuperAdmin
  canManageStatuses = false;

  // UI state
  editingStatus = false;
  creatingNewStatus = false;

  // models
  editStatus: UpdateProductStatusDto = { statusName: '', notes: '' };
  newStatus: CreateProductStatusDto = { statusName: '', notes: '' };

  constructor(
    private productStatusService: ProductStatusService,
    private toastr: ToastrService,
    private jwtService: JwtService,
  ) { }

  ngOnInit(): void {
    this.canManageStatuses =
      this.jwtService.hasRole('Admin') ||
      this.jwtService.hasRole('SuperAdmin');

    this.loadStatuses();
  }

  loadStatuses() {
    this.productStatusService.getAllProductStatuses().subscribe({
      next: (statuses) => (this.productStatuses = statuses),
      error: () => this.toastr.error('Failed to load product statuses.')
    });
  }

  emitSelection() {
    if (this.selectedStatusId) {
      this.productStatusSelected.emit(this.selectedStatusId);
    }
  }

  // --- CREATE ---
  toggleCreateStatus(event?: Event) {
    event?.preventDefault();
    this.creatingNewStatus = true;
    this.editingStatus = false;
  }

  cancelCreateStatus(event?: Event) {
    event?.preventDefault();
    this.creatingNewStatus = false;
    this.newStatus = { statusName: '', notes: '' };
  }

  createProductStatus() {
    if (!this.canManageStatuses) return;

    if (!this.newStatus.statusName?.trim()) {
      this.toastr.error('Product status name cannot be empty.');
      return;
    }

    const dto: CreateProductStatusDto = {
      statusName: this.newStatus.statusName.trim(),
      notes: this.newStatus.notes
    };

    this.productStatusService.createProductStatus(dto).subscribe({
      next: (created) => {
        // ✅ update locally
        this.productStatuses = [...this.productStatuses, created];

        // ✅ select it
        this.selectedStatusId = created.productStatusId;
        this.emitSelection();

        this.toastr.success('Product status created!');
        this.cancelCreateStatus();
      },
      error: () => this.toastr.error('Failed to create product status.')
    });
  }

  // --- EDIT ---
  startEditStatus() {
    if (!this.canManageStatuses) return;
    if (!this.selectedStatusId) return;

    const selected = this.productStatuses.find(s => s.productStatusId === this.selectedStatusId);
    if (!selected) return;

    this.editStatus = {
      statusName: selected.statusName,
      notes: selected.notes ?? ''
    };

    this.editingStatus = true;
    this.creatingNewStatus = false;
  }

  cancelEditStatus() {
    this.editingStatus = false;
    this.editStatus = { statusName: '', notes: '' };
  }

  updateProductStatus() {
    if (!this.canManageStatuses) return;
    const id = this.selectedStatusId;
    if (!id) return;

    this.productStatusService.updateProductStatus(id, this.editStatus).subscribe({
      next: () => {
        // ✅ immutably replace in local list so UI updates instantly
        const index = this.productStatuses.findIndex(s => s.productStatusId === id);
        if (index !== -1) {
          const updated: GetProductStatusDto = {
            ...this.productStatuses[index],
            statusName: this.editStatus.statusName,
            notes: this.editStatus.notes
          };

          this.productStatuses = [
            ...this.productStatuses.slice(0, index),
            updated,
            ...this.productStatuses.slice(index + 1),
          ];
        }

        this.toastr.success('Product status updated!');
        this.cancelEditStatus();
      },
      error: () => this.toastr.error('Failed to update product status.')
    });
  }
}
// export class ProductStatusSelectorComponent implements OnInit {
//   @Output() productStatusSelected = new EventEmitter<number>();

//   productStatuses: GetProductStatusDto[] = [];
//   selectedStatusId: number | null = null;
//   isCreatingNew = false;
//   newStatusName = '';
//   newStatusNotes = '';

//   constructor(
//     private productStatusService: ProductStatusService,
//     private toastr: ToastrService
//   ) { }

//   ngOnInit(): void {
//     this.loadStatuses();
//   }

//   loadStatuses() {
//     this.productStatusService.getAllProductStatuses().subscribe({
//       next: (statuses) => this.productStatuses = statuses,
//       error: () => this.toastr.error('Failed to load product statuses.')
//     });
//   }

//   emitSelection() {
//     if (this.selectedStatusId !== null) {
//       this.productStatusSelected.emit(this.selectedStatusId);
//     }
//   }

//   toggleCreate() {
//     this.isCreatingNew = !this.isCreatingNew;
//   }

//   createProductStatus() {
//     if (!this.newStatusName.trim()) {
//       this.toastr.error('Product status name cannot be empty.');
//       return;
//     }

//     const dto: CreateProductStatusDto = {
//       statusName: this.newStatusName.trim(),
//       notes: this.newStatusNotes
//     };

//     this.productStatusService.createProductStatus(dto).subscribe({
//       next: (createdProductStatus: GetProductStatusDto) => {
//         // const newStatus: GetProductStatusDto = {
//         //   productStatusId: createdId,
//         //   statusName: this.newStatusName.trim(),
//         //   notes: this.newStatusNotes
//         // };

//         this.productStatuses = [...this.productStatuses, createdProductStatus];
//         this.selectedStatusId = createdProductStatus.productStatusId;
//         this.emitSelection();

//         this.toastr.success('Product status created!');
//         this.newStatusName = '';
//         this.newStatusNotes = '';
//         this.isCreatingNew = false;
//       },
//       error: () => this.toastr.error('Failed to create product status.')
//     });
//   }
// }
