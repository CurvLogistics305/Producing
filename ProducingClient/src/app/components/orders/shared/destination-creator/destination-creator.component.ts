import { DatePipe, NgIf, NgFor } from '@angular/common';
import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
//import { AddressHandlerComponent } from 'src/app/components/shared/contact-info-manager/address-handler/address-handler.component';
import { CreateAddressDto } from 'src/DTOs/contacts/address/createAddressDto';
import { GetAddressDto } from 'src/DTOs/contacts/address/getAddressDto';
import { GetShipmentStartDateDto } from 'src/DTOs/shipments/dates/shipmentDate/getShipmentStartDateDto';
import { CreateDestinationDto } from 'src/DTOs/shipments/destination/createDestinationDto';
import { GetDestinationDto } from 'src/DTOs/shipments/destination/getDestinationDto';
import { GetLastFreeDayDto } from 'src/DTOs/shipments/lastFreeDay/getLastFreeDayDto';
import { AddressService } from 'src/services/components/contactInfo/address.service';
import { ShipmentStartDateService } from 'src/services/components/shipments/dates/shipment-start-date.service';
import { DestinationService } from 'src/services/components/shipments/destination.service';
import { LastFreeDayService } from 'src/services/components/shipments/last-free-day.service';
import { ShipmentStartDateCreatorComponent } from './shipment-start-date-creator/shipment-start-date-creator.component';
import { LastFreeDayCreatorComponent } from './last-free-day-creator/last-free-day-creator.component';

@Component({
  selector: 'app-destination-creator',
  standalone: true,
  imports: [
    FormsModule,
    NgIf,
    NgFor,
    LastFreeDayCreatorComponent,
    ShipmentStartDateCreatorComponent,
    //AddressHandlerComponent,
    DatePipe
  ],
  templateUrl: './destination-creator.component.html',
  styleUrl: './destination-creator.component.css'
})
export class DestinationCreatorComponent {
  @Output() destinationCreated = new EventEmitter<GetDestinationDto>();

  newDestination: CreateDestinationDto = {
    name: '',
    location: '',
    timeZone: '',
    lastFreeDayId: 0,
    shipmentDateId: 0,
    addressId: 0
  };

  lastFreeDays: GetLastFreeDayDto[] = [];
  shipmentStartDates: GetShipmentStartDateDto[] = [];
  newAddress: CreateAddressDto | null = null;

  isCreatingLastFreeDay = false;
  isCreatingShipmentStartDate = false;

  constructor(
    private destinationService: DestinationService,
    private lastFreeDayService: LastFreeDayService,
    private shipmentStartDateService: ShipmentStartDateService,
    private addressService: AddressService,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.loadLastFreeDays();
    this.loadShipmentDates();
  }

  loadLastFreeDays(): void {
    this.lastFreeDayService.getAllLastFreeDays().subscribe({
      next: (data) => (this.lastFreeDays = data),
      error: () => this.toastr.error('Failed to load Last Free Days.')
    });
  }

  loadShipmentDates(): void {
    this.shipmentStartDateService.getAllShipmentStartDates().subscribe({
      next: (data) => (this.shipmentStartDates = data),
      error: () => this.toastr.error('Failed to load Shipment Dates.')
    });
  }

  createDestination(): void {
    if (!this.newDestination.name || !this.newDestination.location || !this.newDestination.timeZone) {
      this.toastr.warning('All fields are required.');
      return;
    }

    this.destinationService.createDestination(this.newDestination).subscribe({
      next: (createdDestinationId) => {
        this.toastr.success('Destination created successfully.');
        this.destinationService.getDestinationById(createdDestinationId).subscribe((createdDestination) => {
          this.destinationCreated.emit(createdDestination);
        });
      },
      error: () => this.toastr.error('Failed to create destination.')
    });
  }

  handleAddressCreated(addresses: GetAddressDto[]): void {
    if (addresses.length > 0) {
      this.newAddress = {
        line1: addresses[0].line1,
        line2: addresses[0].line2,
        city: addresses[0].city,
        state: addresses[0].state,
        zip: addresses[0].zip,
        lon: addresses[0].lon,
        lat: addresses[0].lat,
        type: addresses[0].type,
        isPrimary: addresses[0].isPrimary,
        countryId: addresses[0].countryId,
        contactInfoId: 0
      };
    }
  }

  finalizeDestination(): void {
    this.destinationService.createDestination(this.newDestination).subscribe({
      next: (createdDestinationId) => {
        this.toastr.success('Destination created successfully.');
        this.destinationService.getDestinationById(createdDestinationId).subscribe((createdDestination) => {
          this.destinationCreated.emit(createdDestination);
        });
      },
      error: () => this.toastr.error('Failed to create destination.')
    });
  }

  // ✅ Open Last Free Day Creator
  openCreateLastFreeDay(): void {
    this.isCreatingLastFreeDay = true;
  }

  // ✅ Handle New Last Free Day Created
  handleNewLastFreeDay(newDay: GetLastFreeDayDto): void {
    this.lastFreeDays.push(newDay);
    this.newDestination.lastFreeDayId = newDay.lastFreeDayId;
    this.isCreatingLastFreeDay = false;
  }

  // ✅ Open Shipment Date Creator
  openCreateShipmentStartDate(): void {
    this.isCreatingShipmentStartDate = true;
  }

  // ✅ Handle New Shipment Date Created
  handleNewShipmentStartDate(newDate: GetShipmentStartDateDto): void {
    this.shipmentStartDates.push(newDate);
    this.newDestination.shipmentDateId = newDate.shipmentStartDateId;
    this.isCreatingShipmentStartDate = false;
  }
}
