import { FormsModule, NG_VALUE_ACCESSOR } from '@angular/forms';
import { NgFor, NgIf } from '@angular/common';
import { Component, ElementRef, EventEmitter, forwardRef, HostListener, Input, OnChanges, OnDestroy, OnInit, Output, SimpleChanges, ViewChild } from '@angular/core';
import { CustomerService } from 'src/services/components/customers/customer.service';
import { GetCustomerDto } from 'src/DTOs/customers/getCustomerDto';
import { catchError, of, Subject, takeUntil, timeout } from 'rxjs';
import { Router } from '@angular/router';

@Component({
  selector: 'app-customer-dropdown',
  standalone: true,
  imports: [NgFor, NgIf, FormsModule],
  templateUrl: './customer-dropdown.component.html',
  styleUrl: './customer-dropdown.component.css',
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => CustomerDropdownComponent),
      multi: true,
    },
  ],
})
export class CustomerDropdownComponent implements OnInit, OnDestroy, OnChanges {
  private _value: number | null = null;
  @Input()
  set value(val: number | null) {
    if (val === this._value) return;
    this._value = val;
    this.updateSelectedCustomer();
  }
  get value() {
    return this._value;
  }

  @Output() valueChange = new EventEmitter<number | null>();

  @ViewChild('dropdownContainer') dropdownContainer!: ElementRef;

  customers: GetCustomerDto[] = [];
  filteredCustomers: GetCustomerDto[] = [];
  selectedCustomer: GetCustomerDto | null = null;
  searchTerm: string = '';
  dropdownOpen = false;
  loading = true;

  private destroy$ = new Subject<void>();

  @Input() allowedRoles?: number[];

  constructor(
    private customerService: CustomerService,
    private elementRef: ElementRef
  ) { }

  ngOnInit(): void {
    this.reloadCustomers();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['allowedRoles'] && !changes['allowedRoles'].firstChange) {
      this.reloadCustomers();
    }
  }

  private reloadCustomers() {
    this.loading = true;

    this.customerService
      .getCustomers(this.allowedRoles)
      .pipe(
        takeUntil(this.destroy$)
        // REMOVED timeout and catchError - let the service handle errors
      )
      .subscribe({
        next: (list) => {
          this.customers = list ?? [];
          this.filteredCustomers = [...this.customers];
          this.updateSelectedCustomer();
          this.loading = false;
        },
        error: (err) => {
          console.error('Failed to load customers:', err);
          this.loading = false;
          // Optionally show a user-friendly message
          this.customers = [];
          this.filteredCustomers = [];
        }
      });
  }

  private updateSelectedCustomer() {
    if (this._value) {
      this.selectedCustomer =
        this.customers.find(c => c.customerId === this._value) || null;
    } else {
      this.selectedCustomer = null;
    }
  }

  toggleDropdown() {
    // SIMPLE: Just toggle, no loading checks that cause loops
    this.dropdownOpen = !this.dropdownOpen;

    // Reset search when closing
    if (!this.dropdownOpen) {
      this.searchTerm = '';
      this.filteredCustomers = [...this.customers];
    }
  }

  @HostListener('document:click', ['$event'])
  onClickOutside(event: Event) {
    if (!this.elementRef.nativeElement.contains(event.target)) {
      this.dropdownOpen = false;
      // Don't reset search here - let toggleDropdown handle it when needed
    }
  }

  filterCustomers() {
    if (!this.dropdownOpen) return;

    const search = this.searchTerm.trim().toLowerCase();
    this.filteredCustomers = search
      ? this.customers.filter(c => c.name.toLowerCase().includes(search))
      : [...this.customers];
  }

  selectCustomer(customer: GetCustomerDto) {
    if (this._value !== customer.customerId) {
      this._value = customer.customerId;
      this.selectedCustomer = customer;
      this.valueChange.emit(this._value);
    }
    this.dropdownOpen = false;
    this.searchTerm = ''; // Clear search on selection
  }

  clearSelection() {
    if (this._value !== null) {
      this._value = null;
      this.selectedCustomer = null;
      this.valueChange.emit(null);
    }
    this.dropdownOpen = false;
    this.searchTerm = '';
    this.filteredCustomers = [...this.customers];
  }
}
// export class CustomerDropdownComponent implements OnInit, OnDestroy, OnChanges {
//   private _value: number | null = null;
//   @Input()
//   set value(val: number | null) {
//     if (val === this._value) return;   // recursion guard
//     this._value = val;
//     this.updateSelectedCustomer();
//   }
//   get value() {
//     return this._value;
//   }

//   @Output() valueChange = new EventEmitter<number | null>();

//   @ViewChild('dropdownContainer') dropdownContainer!: ElementRef;

//   customers: GetCustomerDto[] = [];
//   filteredCustomers: GetCustomerDto[] = [];
//   selectedCustomer: GetCustomerDto | null = null;
//   searchTerm: string = '';
//   dropdownOpen = false;

//   private destroy$ = new Subject<void>();

//   @Input() allowedRoles?: number[]; // undefined = ALL customers

//   constructor(private customerService: CustomerService,
//     private elementRef: ElementRef
//   ) { }

//   // ngOnInit(): void {
//   //   this.customerService.getAllCustomers()
//   //     .pipe(takeUntil(this.destroy$))
//   //     .subscribe(list => {
//   //       this.customers = list ?? [];
//   //       this.filteredCustomers = [...this.customers];
//   //       this.updateSelectedCustomer();
//   //     });
//   // }
//   ngOnInit(): void {
//     this.reloadCustomers();
//   }

//   ngOnDestroy(): void {
//     this.destroy$.next();
//     this.destroy$.complete();
//   }

//   ngOnChanges(changes: SimpleChanges): void {
//     if (changes['allowedRoles'] && !changes['allowedRoles'].firstChange) {
//       this.reloadCustomers();
//     }
//   }

//   private reloadCustomers() {
//     this.customerService
//       .getCustomers(this.allowedRoles)
//       .pipe(takeUntil(this.destroy$))
//       .subscribe(list => {
//         this.customers = list ?? [];
//         this.filteredCustomers = [...this.customers];
//         this.updateSelectedCustomer();
//       });
//   }

//   private updateSelectedCustomer() {
//     if (this._value) {
//       this.selectedCustomer =
//         this.customers.find(c => c.customerId === this._value) || null;
//     } else {
//       this.selectedCustomer = null;
//     }
//   }

//   // loadCustomers() {
//   //   this.customerService.getAllCustomers().subscribe((data) => {
//   //     this.customers = data;
//   //     this.filteredCustomers = [...this.customers];

//   //     if (this.value) {
//   //       this.selectedCustomer = this.customers.find(c => c.customerId === this.value) || null;
//   //     }
//   //   });
//   // }

//   toggleDropdown() {
//     this.dropdownOpen = !this.dropdownOpen;
//     if (!this.dropdownOpen) {
//       this.searchTerm = '';
//       this.filteredCustomers = [...this.customers];
//     }
//   }

//   /** Close dropdown when clicking outside */
//   @HostListener('document:click', ['$event'])
//   onClickOutside(event: Event) {
//     if (!this.elementRef.nativeElement.contains(event.target)) {
//       this.dropdownOpen = false;
//     }
//   }

//   filterCustomers() {
//     if (!this.dropdownOpen) return;
//     const search = this.searchTerm.trim().toLowerCase();
//     this.filteredCustomers = search
//       ? this.customers.filter(c => c.name.toLowerCase().includes(search))
//       : [...this.customers];
//   }

//   selectCustomer(customer: GetCustomerDto) {
//     if (this._value !== customer.customerId) {
//       this._value = customer.customerId;
//       this.selectedCustomer = customer;
//       this.valueChange.emit(this._value);
//     }

//     this.dropdownOpen = false;
//   }

//   clearSelection() {
//     if (this._value !== null) {
//       this._value = null;
//       this.selectedCustomer = null;
//       this.valueChange.emit(null);
//     }

//     this.dropdownOpen = false;
//     this.searchTerm = '';
//     this.filteredCustomers = [...this.customers];
//   }
// }