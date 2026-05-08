import { Component, ElementRef, EventEmitter, HostListener, Input, OnInit, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { GetLocationDto } from 'src/DTOs/locations/getLocationDto';
import { LocationsService } from 'src/services/components/locations/locations.service';
import { LocationCreatorComponent } from './location-creator/location-creator.component';

@Component({
  selector: 'app-location-selector',
  standalone: true,
  imports: [CommonModule, FormsModule, LocationCreatorComponent],
  templateUrl: './location-selector.component.html',
  styleUrl: './location-selector.component.css'
})
export class LocationSelectorComponent implements OnInit {
  @Input() value: number | null = null;
  @Output() valueChange = new EventEmitter<number | null>();
  @Output() locationSelected = new EventEmitter<number>();

  locations: GetLocationDto[] = [];
  filteredLocations: GetLocationDto[] = [];
  selectedLocation: GetLocationDto | null = null;
  searchTerm: string = '';
  dropdownOpen = false;
  creatingNewLocation = false;

  constructor(
    private locationsService: LocationsService,
    private elementRef: ElementRef,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.locationsService.loadLocations();
    this.locationsService.locations$.subscribe(locations => {
      this.locations = locations ?? [];
      this.filteredLocations = [...this.locations];
    });
  }

  loadLocations() {
    this.locationsService.getAllLocations().subscribe({
      next: (data) => {
        this.locations = data;
        this.filteredLocations = [...this.locations];

        if (this.value) {
          this.selectedLocation = this.locations.find(l => l.locationId === this.value) || null;
        }
      },
      error: () => this.toastr.error('Failed to load locations')
    });
  }

  toggleDropdown() {
    this.dropdownOpen = !this.dropdownOpen;
    if (!this.dropdownOpen) {
      this.searchTerm = '';
      this.filteredLocations = [...this.locations];
    }
  }

  @HostListener('document:click', ['$event'])
  onClickOutside(event: Event) {
    if (!this.elementRef.nativeElement.contains(event.target)) {
      this.dropdownOpen = false;
    }
  }

  filterLocations() {
    if (!this.dropdownOpen) return;
    const search = this.searchTerm.trim().toLowerCase();
    this.filteredLocations = search
      ? this.locations.filter(l => l.name.toLowerCase().includes(search))
      : [...this.locations];
  }

  selectLocation(location: GetLocationDto) {
    this.selectedLocation = location;
    this.value = location.locationId;
    this.valueChange.emit(this.value); // for two-way binding
    this.locationSelected.emit(this.value); // for external listeners like create-product
    this.dropdownOpen = false;
  }

  clearSelection() {
    this.selectedLocation = null;
    this.value = null;
    this.valueChange.emit(null);
    this.dropdownOpen = false;
    this.searchTerm = '';
    this.filteredLocations = [...this.locations];
  }

  openCreateLocation(event: Event) {
    event.preventDefault();
    this.dropdownOpen = false;
    this.creatingNewLocation = true;
  }

  // onLocationCreated() {
  //   this.toastr.success('Location added!');
  //   this.creatingNewLocation = false;
  //   //this.loadLocations();
  //   this.locationsService.refreshLocations();
  // }
  onLocationCreated(createdLocation: GetLocationDto) {
    this.toastr.success('Location added!');
    this.creatingNewLocation = false;

    this.locations.push(createdLocation);
    this.filteredLocations = [...this.locations];

    this.selectLocation(createdLocation);
  }

  cancelCreateLocation(event?: Event) {
    if (event) event.preventDefault();
    this.creatingNewLocation = false;
    this.dropdownOpen = false;
    this.searchTerm = '';
    this.filteredLocations = [...this.locations];
  }
}
