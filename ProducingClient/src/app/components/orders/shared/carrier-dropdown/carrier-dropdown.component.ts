import { NgFor, NgIf } from '@angular/common';
import { Component, ElementRef, EventEmitter, forwardRef, HostListener, Input, OnDestroy, OnInit, Output, ViewChild } from '@angular/core';
import { NG_VALUE_ACCESSOR, FormsModule } from '@angular/forms';
import { CarrierService } from 'src/services/components/carriers/carriers.service';
import { GetCarrierDto } from 'src/DTOs/carriers/getCarrierDto';
import { Subject, takeUntil } from 'rxjs';

@Component({
  selector: 'app-carrier-dropdown',
  standalone: true,
  imports: [NgFor, NgIf, FormsModule],
  templateUrl: './carrier-dropdown.component.html',
  styleUrl: './carrier-dropdown.component.css',
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => CarrierDropdownComponent),
      multi: true,
    },
  ],
})
export class CarrierDropdownComponent implements OnInit, OnDestroy {
  //@Input() value: number | null = null;
  private _value: number | null = null;

  @Input()
  set value(val: number | null) {
    // Prevent infinite recursion
    if (val === this._value) return;

    this._value = val;
    this.updateSelectedCarrier();
  }
  get value() {
    return this._value;
  }

  @Output() valueChange = new EventEmitter<number | null>();

  @ViewChild('dropdownContainer') dropdownContainer!: ElementRef;

  carriers: GetCarrierDto[] = [];
  filteredCarriers: GetCarrierDto[] = [];
  selectedCarrier: GetCarrierDto | null = null;
  searchTerm: string = '';
  dropdownOpen = false;

  private destroy$ = new Subject<void>();

  constructor(private carrierService: CarrierService,
    private elementRef: ElementRef
  ) { }

  // ngOnInit(): void {
  //   this.loadCarriers();
  // }
  ngOnInit(): void {
    // React to the global carrier store
    this.carrierService.carriers$
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        // Update list and refresh visible selection
        this.carriers = this.carrierService['carriersSubject'].value ?? [];
        this.filteredCarriers = [...this.carriers];
        this.updateSelectedCarrier();
      });

    //NOTE: Potential change conflict getAll vs getPaged on both carrier and customer
    // Load initial carriers only once
    this.carrierService.getAllCarriers().subscribe(data => {
      const list = data ?? [];
      this.carrierService.setCarriers(list); // feed the store
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private updateSelectedCarrier() {
    if (this._value) {
      this.selectedCarrier =
        this.carriers.find(c => c.carrierId === this._value) || null;
    } else {
      this.selectedCarrier = null;
    }
  }

  loadCarriers() {
    this.carrierService.getAllCarriers().subscribe((data) => {
      this.carriers = data;
      this.filteredCarriers = [...this.carriers];

      if (this.value) {
        this.selectedCarrier = this.carriers.find(c => c.carrierId === this.value) || null;
      }
    });
  }

  toggleDropdown() {
    this.dropdownOpen = !this.dropdownOpen;
    if (!this.dropdownOpen) {
      this.searchTerm = ''; // Reset search when closed
      this.filteredCarriers = [...this.carriers]; // Restore full list
    }
  }

  @HostListener('document:click', ['$event'])
  onClickOutside(event: Event) {
    if (!this.elementRef.nativeElement.contains(event.target)) {
      this.dropdownOpen = false;
    }
  }

  filterCarriers() {
    if (!this.dropdownOpen) return;
    const search = this.searchTerm.trim().toLowerCase();
    this.filteredCarriers = search
      ? this.carriers.filter(c => c.name.toLowerCase().includes(search))
      : [...this.carriers];
  }

  selectCarrier(carrier: GetCarrierDto) {
    if (this._value !== carrier.carrierId) {
      this._value = carrier.carrierId;
      this.selectedCarrier = carrier;
      this.valueChange.emit(this._value);
    }

    this.dropdownOpen = false;
  }

  clearSelection() {
    if (this._value !== null) {
      this._value = null;
      this.selectedCarrier = null;
      this.valueChange.emit(null);
    }
    this.dropdownOpen = false;
    this.searchTerm = '';
    this.filteredCarriers = [...this.carriers]; // Reset carrier list
  }
}
