import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NgFor, NgIf } from '@angular/common';
import { ToastrService } from 'ngx-toastr';
import { QuantityService } from 'src/services/components/products/metrics/quantity.service';
import { CreateQuantityDto } from 'src/DTOs/products/metrics/quantity/createQuantityDto';
import { UpdateQuantityDto } from 'src/DTOs/products/metrics/quantity/updateQuantityDto';
import { GetQuantityDto } from 'src/DTOs/products/metrics/quantity/getQuantityDto';

@Component({
  selector: 'app-quantity-handler',
  standalone: true,
  imports: [FormsModule, NgIf, NgFor],
  templateUrl: './quantity-handler.component.html',
  styleUrl: './quantity-handler.component.css'
})
export class QuantityHandlerComponent implements OnInit {
  @Input() label = 'Quantity';
  @Input() preloadId: number | null = null;

  @Output() quantityChange = new EventEmitter<GetQuantityDto | null>();

  quantity: GetQuantityDto = { quantityId: 0, amount: 0, unit: '' };
  isCreated = false;
  editing = false;
  existingQuantities: GetQuantityDto[] = [];
  selectedQuantityId: number | null = null;

  constructor(private quantityService: QuantityService, private toastr: ToastrService) { }

  ngOnInit() {
    this.loadExistingQuantities();

    if (this.preloadId) {
      this.loadQuantity(this.preloadId);
    }
  }

  loadExistingQuantities() {
    this.quantityService.getAllQuantities().subscribe({
      next: (quantities) => this.existingQuantities = quantities,
      error: () => this.toastr.error('Failed to load existing quantities.')
    });
  }

  onSelectExisting() {
    if (this.selectedQuantityId) {
      const selectedQuantity = this.existingQuantities.find(q => q.quantityId === this.selectedQuantityId);
      if (selectedQuantity) {
        this.quantity = selectedQuantity;
        this.isCreated = true;
        this.editing = false;
        this.quantityChange.emit(this.quantity);
      }
    }
  }

  enableCreate(event: Event) {
    event.preventDefault();
    this.editing = true;
    this.isCreated = false;
    this.selectedQuantityId = null;
    this.quantity = { quantityId: 0, amount: 0, unit: '' };
  }

  cancelCreate() {
    this.editing = false;
    this.quantity = { quantityId: 0, amount: 0, unit: '' };
  }

  create() {
    if (!this.quantity.amount || !this.quantity.unit) {
      this.toastr.warning('Please provide amount and unit.');
      return;
    }

    // Check for duplicates
    const duplicate = this.existingQuantities.find(
      q => q.amount === this.quantity.amount && q.unit.trim().toLowerCase() === this.quantity.unit.trim().toLowerCase()
    );

    if (duplicate) {
      this.toastr.info('Quantity already exists. Selecting it instead.');
      this.quantity = duplicate;
      this.isCreated = true;
      this.editing = false;
      this.selectedQuantityId = duplicate.quantityId;
      this.quantityChange.emit(duplicate);
      return;
    }

    const payload: CreateQuantityDto = { amount: this.quantity.amount, unit: this.quantity.unit };

    this.quantityService.createQuantity(payload).subscribe({
      next: (createdQuantity) => {
        this.quantity = createdQuantity;
        this.existingQuantities.push(createdQuantity);
        this.isCreated = true;
        this.editing = false;
        this.selectedQuantityId = createdQuantity.quantityId;
        this.quantityChange.emit(this.quantity);
        this.toastr.success('Quantity created');
      },
      error: () => this.toastr.error('Creation failed')
    });
  }

  loadQuantity(id: number) {
    this.quantityService.getQuantityById(id).subscribe({
      next: (quantity) => {
        this.quantity = quantity;
        this.isCreated = true;
        this.editing = false;
        this.selectedQuantityId = quantity.quantityId;
      },
      error: () => this.toastr.error('Failed to load quantity')
    });
  }

  save() {
    if (!this.quantity.quantityId || isNaN(this.quantity.quantityId)) {
      this.toastr.error('Invalid Quantity ID');
      return;
    }

    const payload: UpdateQuantityDto = { amount: this.quantity.amount, unit: this.quantity.unit };

    this.quantityService.updateQuantity(this.quantity.quantityId, payload).subscribe({
      next: () => {
        this.editing = false;
        this.toastr.success('Quantity updated');
      },
      error: () => this.toastr.error('Update failed')
    });
  }

  delete() {
    if (!this.quantity.quantityId || isNaN(this.quantity.quantityId)) {
      this.toastr.error('Invalid Quantity ID');
      return;
    }

    this.quantityService.deleteQuantity(this.quantity.quantityId).subscribe({
      next: () => {
        this.toastr.success('Quantity deleted');
        this.quantityChange.emit(null);
        this.reset();
      },
      error: () => this.toastr.error('Failed to delete quantity')
    });
  }

  enableEdit() {
    this.editing = true;
  }

  private reset() {
    this.quantity = { quantityId: 0, amount: 0, unit: '' };
    this.isCreated = false;
    this.editing = false;
    this.selectedQuantityId = null;
    this.quantityChange.emit(null);
  }
}