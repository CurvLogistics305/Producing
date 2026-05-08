import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { GetLocationDto } from 'src/DTOs/locations/getLocationDto';
import { CreateLocationInfoDto } from 'src/DTOs/locations/locationInfo/createLocationInfoDto';
import { GetLocationInfoDto } from 'src/DTOs/locations/locationInfo/getLocationInfoDto';
import { LocationInfosService } from 'src/services/components/locations/location-infos.service';
import { LocationsService } from 'src/services/components/locations/locations.service';
import { AppointmentCreatorComponent } from '../appointment-creator/appointment-creator.component';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { LocationSelectorComponent } from 'src/app/components/products/shared/location-selector/location-selector.component';
import { GetAppointmentDto } from 'src/DTOs/shipments/dates/appointments/getAppointmentDto';
import { AppointmentsService } from 'src/services/components/shipments/dates/appointments.service';

@Component({
  selector: 'app-location-info-selector',
  standalone: true,
  imports: [CommonModule, FormsModule, LocationSelectorComponent, AppointmentCreatorComponent],
  templateUrl: './location-info-selector.component.html',
  styleUrl: './location-info-selector.component.css'
})
export class LocationInfoSelectorComponent implements OnInit {
  @Output() locationInfoSelected = new EventEmitter<number>();

  selectedLocationId: number | null = null;
  selectedAppointmentId: number | null = null;
  existingLocationInfos: GetLocationInfoDto[] = [];
  selectedLocationInfoId: number | null = null;

  locationInfoView: {
    locationInfoId: number;
    location?: GetLocationDto;
    appointment?: GetAppointmentDto;
  } | null = null;

  creatingNewLocationInfo = true; // default mode

  constructor(
    private locationInfoService: LocationInfosService,
    private locationsService: LocationsService,
    private appointmentsService: AppointmentsService,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.loadExistingLocationInfos();
  }

  loadExistingLocationInfos() {
    this.locationInfoService.getAllLocationInfos().subscribe({
      next: data => this.existingLocationInfos = data,
      error: () => this.toastr.error('Failed to load LocationInfos')
    });
  }

  get canCreateLocationInfo(): boolean {
    return !!(this.selectedLocationId && this.selectedAppointmentId);
  }

  handleLocationSelected(locationId: number) {
    this.selectedLocationId = locationId;
  }

  handleAppointmentCreated(appointment: GetAppointmentDto) {
    this.selectedAppointmentId = appointment.appointmentId;
  }

  createLocationInfo() {
    if (!this.selectedLocationId || !this.selectedAppointmentId) {
      this.toastr.warning('Please select both Location and Appointment first.');
      return;
    }

    const dto: CreateLocationInfoDto = {
      locationId: this.selectedLocationId,
      appointmentId: this.selectedAppointmentId
    };

    this.locationInfoService.createLocationInfo(dto).subscribe({
      next: (createdLocationInfo) => {
        this.toastr.success('LocationInfo created.');

        this.locationInfoService.getLocationInfo(createdLocationInfo.locationInfoId).subscribe({
          next: (info) => {
            this.locationsService.getLocationById(info.locationId).subscribe({
              next: (loc) => {
                if (!info.appointmentId) {
                  this.toastr.error('Missing appointmentId on LocationInfo');
                  return;
                }

                this.appointmentsService.getAppointmentById(info.appointmentId).subscribe({
                  next: (appt) => {
                    //NOTE: Continue me edit nqeto dyja
                    this.selectedLocationId = loc.locationId;
                    this.selectedAppointmentId = appt.appointmentId;
                    this.locationInfoView = {
                      locationInfoId: info.locationInfoId,
                      location: loc,
                      appointment: appt
                    };
                    this.locationInfoSelected.emit(info.locationInfoId);
                    this.creatingNewLocationInfo = false;
                  },
                  error: () => this.toastr.error('Failed to fetch appointment')
                });
              },
              error: () => this.toastr.error('Failed to fetch location')
            });
          },
          error: () => this.toastr.error('Failed to fetch created LocationInfo')
        });
      },
      error: () => this.toastr.error('Failed to create LocationInfo')
    });
  }

  emitExistingSelection() {
    if (this.selectedLocationInfoId) {
      this.locationInfoSelected.emit(this.selectedLocationInfoId);
    }
  }
}