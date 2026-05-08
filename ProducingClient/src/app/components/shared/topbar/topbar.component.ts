import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Output, Input, output } from '@angular/core';
import { GetCustomerDto } from 'src/DTOs/customers/getCustomerDto';
import { GetAddressDto } from 'src/DTOs/contacts/address/getAddressDto';
import { ToggleViewComponent } from '../toggle-view/toggle-view.component';
import { BreadcrumbComponent } from '../breadcrumb/breadcrumb.component';
import { GetCarrierDto } from 'src/DTOs/carriers/getCarrierDto';
import { GetProductDto } from 'src/DTOs/products/getProductDto';
import { GetOrderDto } from 'src/DTOs/orders/getOrderDto';

//NOTE: FSHIJE KUR TJET ERROR FREE
@Component({
  standalone: true,
  imports: [CommonModule, ToggleViewComponent, BreadcrumbComponent],
  selector: 'app-topbar',
  templateUrl: './topbar.component.html',
  styleUrls: ['./topbar.component.css'],
})
export class TopBarComponent {
  @Input() showTable: boolean = true; // Receive initial state from parent
  @Output() viewChanged = new EventEmitter<boolean>();
  @Input() showToggleView: boolean = true; // Control visibility of ToggleView

  onViewChanged(showTable: boolean): void {
    this.showTable = showTable;
    this.viewChanged.emit(this.showTable);
  }
  @Input() filters: {
    label: string;
    type: string;
    options?: { label: string; value: any }[];
  }[] = [];
  filtersVisible = false;

  toggleFilters() {
    this.filtersVisible = !this.filtersVisible;
  }
  @Input() filteredCustomers: GetCustomerDto[] = [];
  @Input() filteredAddresses: GetAddressDto[] = [];
  @Input() filteredCarriers: GetCarrierDto[] = [];
  @Input() filteredProducts: GetProductDto[] = [];
  @Input() filteredOrders: GetOrderDto[] = [];

  @Output() textFilterChanged = new EventEmitter<{
    label: string;
    value: string;
  }>();

  @Output() dropdownFilterChanged = new EventEmitter<{
    label: string;
    value: any;
  }>();

  @Output() customerSelected = new EventEmitter<GetCustomerDto>();
  @Output() addressSelected = new EventEmitter<GetAddressDto>();
  @Output() carrierSelected = new EventEmitter<GetCarrierDto>();
  @Output() productSelected = new EventEmitter<GetProductDto>();
  @Output() orderSelected = new EventEmitter<GetOrderDto>();

  onTextFilterChange(label: string, event: Event): void {
    const value = (event.target as HTMLInputElement).value;
    this.textFilterChanged.emit({ label, value });
  }

  onDropdownFilterChange(label: string, event: Event): void {
    const value = (event.target as HTMLSelectElement).value;
    this.dropdownFilterChanged.emit({ label, value });
  }

  selectCustomer(customer: GetCustomerDto): void {
    this.customerSelected.emit(customer);
    this.filteredCustomers = [];
  }

  selectAddress(address: GetAddressDto): void {
    this.addressSelected.emit(address);
    this.filteredAddresses = [];
  }

  selectCarrier(carrier: GetCarrierDto): void {
    this.carrierSelected.emit(carrier);
    this.filteredCarriers = [];
  }

  selectProduct(product: GetProductDto): void {
    this.productSelected.emit(product);
    this.filteredProducts = [];
  }

  selectOrder(order: GetOrderDto): void {
    this.orderSelected.emit(order);
    this.filteredOrders = [];
  }
}
