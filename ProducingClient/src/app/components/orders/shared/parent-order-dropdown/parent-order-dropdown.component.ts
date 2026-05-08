import { NgFor, NgIf } from "@angular/common";
import { Component, forwardRef, OnInit, Input, Output, EventEmitter, ElementRef, HostListener } from "@angular/core";
import { ControlValueAccessor, FormsModule, NG_VALUE_ACCESSOR } from "@angular/forms";
import { GetParentOrderDto } from "src/DTOs/orders/getParentOrderDto";
import { OrderService } from "src/services/components/orders/order.service";

//NOTE: SUSPECT TO BE REMOVED
@Component({
  selector: 'app-parent-order-dropdown',
  standalone: true,
  imports: [NgFor, NgIf, FormsModule],
  templateUrl: './parent-order-dropdown.component.html',
  styleUrl: './parent-order-dropdown.component.css',
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => ParentOrderDropdownComponent),
      multi: true,
    },
  ],
})
export class ParentOrderDropdownComponent implements OnInit, ControlValueAccessor {
  @Input() value: number | null = null;
  @Output() valueChange = new EventEmitter<number | null>();

  parentOrders: GetParentOrderDto[] = [];
  filteredParentOrders: GetParentOrderDto[] = [];
  selectedParentOrder: GetParentOrderDto | null = null;
  searchTerm: string = '';
  dropdownOpen: boolean = false;

  private onChange: (value: any) => void = () => { };
  private onTouched: () => void = () => { };

  constructor(private orderService: OrderService, private elementRef: ElementRef) { }

  ngOnInit(): void {
    //this.loadParentOrders();
  }

  // loadParentOrders() {
  //   this.orderService.getParentOrders().subscribe((data) => {
  //     this.parentOrders = data;
  //     this.filteredParentOrders = [...this.parentOrders];

  //     if (this.value) {
  //       this.selectedParentOrder = this.parentOrders.find(p => p.orderId === this.value) || null;
  //     }
  //   });
  // }

  toggleDropdown() {
    this.dropdownOpen = !this.dropdownOpen;
    if (!this.dropdownOpen) {
      this.searchTerm = ''; // Reset search when closed
      this.filteredParentOrders = [...this.parentOrders];
    }
  }

  @HostListener('document:click', ['$event'])
  onClickOutside(event: Event) {
    if (!this.elementRef.nativeElement.contains(event.target)) {
      this.dropdownOpen = false;
    }
  }

  filterParentOrders() {
    if (!this.dropdownOpen) return;
    const search = this.searchTerm.trim().toLowerCase();
    this.filteredParentOrders = search
      ? this.parentOrders.filter(p => p.customId.toLowerCase().includes(search))
      : [...this.parentOrders];
  }

  selectParentOrder(parent: GetParentOrderDto) {
    this.selectedParentOrder = parent;
    this.value = parent.orderId;
    this.valueChange.emit(this.value);
    this.onChange(this.value); // Notify form
    this.dropdownOpen = false;
  }

  clearSelection() {
    this.selectedParentOrder = null;
    this.value = null;
    this.valueChange.emit(null);
    this.onChange(null); // Notify form
    this.dropdownOpen = false;
    this.searchTerm = '';
    this.filteredParentOrders = [...this.parentOrders];
  }

  // --- ✅ REQUIRED BY ControlValueAccessor ---
  writeValue(value: any): void {
    this.value = value;
    this.selectedParentOrder = this.parentOrders.find(p => p.orderId === value) || null;
  }

  registerOnChange(fn: any): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: any): void {
    this.onTouched = fn;
  }
}
