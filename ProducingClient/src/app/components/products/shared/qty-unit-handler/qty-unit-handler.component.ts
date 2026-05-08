import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NgFor, NgIf } from '@angular/common';
import { ToastrService } from 'ngx-toastr';
import { QtyUnitService } from 'src/services/components/products/metrics/qty-unit.service';
import { CreateQtyUnitDto } from 'src/DTOs/products/metrics/qtyUnit/createQtyUnitDto';
import { UpdateQtyUnitDto } from 'src/DTOs/products/metrics/qtyUnit/updateQtyUnitDto';
import { GetQtyUnitDto } from 'src/DTOs/products/metrics/qtyUnit/getQtyUnitDto';

@Component({
  selector: 'app-qty-unit-handler',
  standalone: true,
  imports: [FormsModule, NgIf, NgFor],
  templateUrl: './qty-unit-handler.component.html',
  styleUrl: './qty-unit-handler.component.css'
})
export class QtyUnitHandlerComponent implements OnInit {
  @Input() label = 'Qty Unit';
  @Input() preloadId: number | null = null;

  @Output() qtyUnitChange = new EventEmitter<GetQtyUnitDto | null>();

  qtyUnit: GetQtyUnitDto = { qtyUnitId: 0, key: '', value: '' };
  isCreated = false;
  editing = false;

  existingQtyUnits: GetQtyUnitDto[] = [];
  selectedQtyUnitId: number | null = null;

  constructor(private qtyUnitService: QtyUnitService, private toastr: ToastrService) { }

  ngOnInit() {
    this.loadExistingQtyUnits();

    if (this.preloadId) {
      this.loadQtyUnit(this.preloadId);
    }
  }

  loadExistingQtyUnits() {
    this.qtyUnitService.getAllQtyUnits().subscribe({
      next: (units) => (this.existingQtyUnits = units),
      error: () => this.toastr.error('Failed to load Qty Units')
    });
  }

  onSelectExisting() {
    if (this.qtyUnit && this.qtyUnit.qtyUnitId) {
      this.isCreated = true;
      this.editing = false;
      this.qtyUnitChange.emit(this.qtyUnit);
    }
  }

  openCreate(event: Event) {
    event.preventDefault();
    this.editing = true;
    this.qtyUnit = { qtyUnitId: 0, key: '', value: '' };
    this.isCreated = false;
    this.selectedQtyUnitId = null;
  }

  create() {
    if (!this.qtyUnit.key || !this.qtyUnit.value) {
      this.toastr.warning('Please fill in both key and value');
      return;
    }

    const duplicate = this.existingQtyUnits.find(
      u => u.key.toLowerCase() === this.qtyUnit.key.toLowerCase() &&
        u.value.toLowerCase() === this.qtyUnit.value.toLowerCase()
    );

    if (duplicate) {
      this.toastr.info('This Qty Unit already exists. Selecting it instead.');
      this.qtyUnit = duplicate;
      this.isCreated = true;
      this.editing = false;
      this.qtyUnitChange.emit(duplicate);
      return;
    }

    const payload: CreateQtyUnitDto = {
      key: this.qtyUnit.key,
      value: this.qtyUnit.value
    };

    this.qtyUnitService.createQtyUnit(payload).subscribe({
      next: (created) => {
        this.qtyUnit = created;
        this.existingQtyUnits.push(created);
        this.isCreated = true;
        this.editing = false;
        this.qtyUnitChange.emit(created);
        this.toastr.success('Qty Unit created');
      },
      error: () => this.toastr.error('Creation failed')
    });
  }

  cancelCreate() {
    this.editing = false;
    this.qtyUnit = { qtyUnitId: 0, key: '', value: '' };
    this.selectedQtyUnitId = null;
  }

  loadQtyUnit(id: number) {
    this.qtyUnitService.getQtyUnitById(id).subscribe({
      next: (qtyUnit) => {
        this.qtyUnit = qtyUnit;
        this.isCreated = true;
        this.editing = false;
      },
      error: () => this.toastr.error('Failed to load Qty Unit')
    });
  }

  save() {
    if (!this.qtyUnit.qtyUnitId || isNaN(this.qtyUnit.qtyUnitId)) {
      this.toastr.error('Invalid Qty Unit ID');
      return;
    }

    const payload: UpdateQtyUnitDto = {
      key: this.qtyUnit.key,
      value: this.qtyUnit.value
    };

    this.qtyUnitService.updateQtyUnit(this.qtyUnit.qtyUnitId, payload).subscribe({
      next: () => {
        this.editing = false;
        this.toastr.success('Qty Unit updated');
      },
      error: () => this.toastr.error('Update failed')
    });
  }

  delete() {
    if (!this.qtyUnit.qtyUnitId || isNaN(this.qtyUnit.qtyUnitId)) {
      this.toastr.error('Invalid Qty Unit ID');
      return;
    }

    this.qtyUnitService.deleteQtyUnit(this.qtyUnit.qtyUnitId).subscribe({
      next: () => {
        this.toastr.success('Qty Unit deleted');
        this.qtyUnitChange.emit(null);
        this.reset();
      },
      error: () => this.toastr.error('Delete failed')
    });
  }

  enableEdit() {
    this.editing = true;
  }

  private reset() {
    this.qtyUnit = { qtyUnitId: 0, key: '', value: '' };
    this.isCreated = false;
    this.editing = true;
    this.selectedQtyUnitId = null;
    this.qtyUnitChange.emit(null);
  }
}