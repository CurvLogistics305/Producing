import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { CreateGlobalRouteDto } from 'src/DTOs/shipments/routes/globalRoute/createGlobalRouteDto';
import { GlobalRouteService } from 'src/services/components/shipments/routes/global-route.service';

@Component({
  selector: 'app-global-route-creator',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './global-route-creator.component.html',
  styleUrl: './global-route-creator.component.css'
})
export class GlobalRouteCreatorComponent {
  @Output() routeCreated = new EventEmitter<number>();

  newRoute: CreateGlobalRouteDto = {
    globalLocationId: 0,
    appointmentNo: '',
    name: '',
    schedulingType: '',
    stopType: '',
    timezone: '',
    locode: '',
    segmentId: '',
    segmentSequence: 0,
    sequence: 0,
    state: '',
    appointmentId: 0,
    shipmentAttributeId: 0,
    expectedDwellTimeId: 0,
    layoverTimeId: 0,
    plannedDateId: 0,
    originalAppointmentDateId: 0,
    plannedAppointmentDateId: 0,
    transportationId: 0,
    fragmentDistanceId: 0,
    stopLevelFragmentDistanceId: 0
  };

  constructor(
    private globalRouteService: GlobalRouteService,
    private toastr: ToastrService
  ) { }

  // Basic Validation
  isValid(): boolean {
    return this.newRoute.name.trim() !== '' && this.newRoute.globalLocationId > 0;
  }

  // Submit New Global Route
  submit() {
    if (this.isValid()) {
      this.globalRouteService.createGlobalRoute(this.newRoute).subscribe(() => {
        this.toastr.success('Global Route created successfully!');
        this.routeCreated.emit(this.newRoute.globalLocationId); // Emit event for parent to handle
        this.resetForm();
      });
    } else {
      this.toastr.error('Please fill in the required fields.');
    }
  }

  resetForm() {
    this.newRoute = {
      globalLocationId: 0,
      appointmentNo: '',
      name: '',
      schedulingType: '',
      stopType: '',
      timezone: '',
      locode: '',
      segmentId: '',
      segmentSequence: 0,
      sequence: 0,
      state: '',
      appointmentId: 0,
      shipmentAttributeId: 0,
      expectedDwellTimeId: 0,
      layoverTimeId: 0,
      plannedDateId: 0,
      originalAppointmentDateId: 0,
      plannedAppointmentDateId: 0,
      transportationId: 0,
      fragmentDistanceId: 0,
      stopLevelFragmentDistanceId: 0
    };
  }
}