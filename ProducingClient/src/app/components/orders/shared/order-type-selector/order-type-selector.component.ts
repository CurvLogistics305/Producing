import { Component, EventEmitter, OnInit, Output, Input } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NgFor, NgIf } from '@angular/common';
import { ToastrService } from 'ngx-toastr';
import { OrderTypesService } from 'src/services/components/orders/order-types.service';
import { CreateOrderTypeDto } from 'src/DTOs/orders/orderType/createOrderTypeDto';
import { GetOrderTypeDto } from 'src/DTOs/orders/orderType/getOrderTypeDto';

@Component({
  selector: 'app-order-type-selector',
  standalone: true,
  imports: [FormsModule, NgIf, NgFor],
  templateUrl: './order-type-selector.component.html',
  styleUrl: './order-type-selector.component.css'
})
export class OrderTypeSelectorComponent implements OnInit {
  @Input() value: number | null = null;
  @Output() valueChange = new EventEmitter<number>();

  orderTypes: GetOrderTypeDto[] = [];
  selectedOrderTypeId: number | null = null;

  isCreating = false;
  newOrderType: CreateOrderTypeDto = {
    name: ''
  };

  constructor(
    private orderTypeService: OrderTypesService,
    private toastr: ToastrService
  ) { }

  ngOnInit() {
    this.loadOrderTypes();
  }

  loadOrderTypes() {
    this.orderTypeService.getAllOrderTypes().subscribe({
      next: (types) => {
        this.orderTypes = types;
        if (this.value) {
          this.selectedOrderTypeId = this.value;
        }
      },
      error: () => this.toastr.error('Failed to load order types.')
    });
  }

  onOrderTypeSelect() {
    if (this.selectedOrderTypeId !== null) {
      this.valueChange.emit(this.selectedOrderTypeId);
    }
  }

  openCreateForm() {
    this.isCreating = true;
  }

  toggleCreate(): void {
    this.isCreating = !this.isCreating;
  }

  createOrderType() {
    if (!this.newOrderType.name) {
      this.toastr.error('Order Type name is required.');
      return;
    }

    this.orderTypeService.createOrderType(this.newOrderType).subscribe({
      next: (createdOrderType) => {
        const newType: GetOrderTypeDto = { orderTypeId: createdOrderType.orderTypeId, ...this.newOrderType };
        this.orderTypes.push(newType);
        this.selectedOrderTypeId = createdOrderType.orderTypeId;
        this.valueChange.emit(createdOrderType.orderTypeId);
        this.toastr.success('Order type created successfully!');
        this.newOrderType = { name: '' };
        this.isCreating = false;
      },
      error: () => this.toastr.error('Failed to create order type.')
    });
  }
}
