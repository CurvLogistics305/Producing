import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { ToastrService } from 'ngx-toastr';
import { CreateLocationDto } from 'src/DTOs/locations/createLocationDto';
import { LocationsService } from 'src/services/components/locations/locations.service';
import { GetContactInfoDto } from 'src/DTOs/contacts/contactInfo/getContactInfoDto';
import { ContactInfoDropdownComponent } from 'src/app/components/shared/contact-info-dropdown/contact-info-dropdown.component';
import { GetLocationDto } from 'src/DTOs/locations/getLocationDto';

@Component({
  selector: 'app-location-creator',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ContactInfoDropdownComponent
  ],
  templateUrl: './location-creator.component.html',
  styleUrl: './location-creator.component.css'
})
export class LocationCreatorComponent {
  @Output() locationCreated = new EventEmitter<GetLocationDto>();
  @Output() closeForm = new EventEmitter<void>();

  // Object controlling collapse state
  sections: { [key: string]: boolean } = {
    general: true,
    scheduling: false,
    coordinates: false,
    contact: false
  };

  // Section definitions for *ngFor
  sectionList = [
    { key: 'general', label: 'General Information' },
    { key: 'scheduling', label: 'Scheduling Info' },
    { key: 'coordinates', label: 'Coordinates' },
    { key: 'contact', label: 'Contact Info' }
  ];

  contactInfo: GetContactInfoDto = {
    contactInfoId: 0,
    name: '',
    title: '',
    nickName: '',
    dateOfBirth: null,
    addressIds: [],
    emailIds: [],
    phoneIds: [],
    createdById: '',
    createdDate: new Date(),
    updatedById: '',
    lastUpdatedOn: new Date(),
    createdBy: {
      userId: '',
      firstName: '',
      lastName: '',
      email: '',
      roles: []
    },
    updatedBy: {
      userId: '',
      firstName: '',
      lastName: '',
      email: '',
      roles: []
    }
  };

  newLocation: CreateLocationDto = {
    contactInfoId: null,
    name: '',
    locationType: '',
    hoursOfOperation: '',
    shippingHours: '',
    receivingHours: '',
    crossDock: false,
    coldStorage: false,
    warehouse: false,
    useApptAsDwellTime: false,
    loCode: '',
    specialInstructions: '',
    directions: '',
    schedulingInfo: '',
    ltlShipmentService: '',
    city: '',
    state: '',
    lon: 0,
    lat: 0,
    nextEta: '',
    nextEtaCalVal: '',
    nextArrivalTime: 0,
    nextMiles: 0
  };

  constructor(
    private locationService: LocationsService,
    private toastr: ToastrService
  ) { }

  toggleSection(key: string) {
    this.sections[key] = !this.sections[key];
  }

  createLocation() {
    if (!this.newLocation.name || !this.newLocation.city) {
      this.toastr.warning('Name and City are required');
      return;
    }

    // if (!this.newLocation.contactInfoId) {
    //   this.toastr.warning('You must select or create contact info before saving the location.');
    //   return;
    // }

    //this.newLocation.createdDate = new Date();

    this.locationService.createLocation(this.newLocation).subscribe({
      next: (createdLocation) => {
        this.toastr.success('Location created successfully!');
        this.locationCreated.emit(createdLocation);
        this.resetForm();
      },
      error: () => this.toastr.error('Failed to create location')
    });
  }

  private resetForm() {
    this.newLocation = {
      contactInfoId: 0,//NOTE: Previously undefined
      name: '',
      locationType: '',
      hoursOfOperation: '',
      shippingHours: '',
      receivingHours: '',
      crossDock: false,
      coldStorage: false,
      warehouse: false,
      useApptAsDwellTime: false,
      loCode: '',
      specialInstructions: '',
      directions: '',
      schedulingInfo: '',
      ltlShipmentService: '',
      city: '',
      state: '',
      lon: 0,
      lat: 0,
      nextEta: '',
      nextEtaCalVal: '',
      nextArrivalTime: 0,
      nextMiles: 0
    };
  }
}