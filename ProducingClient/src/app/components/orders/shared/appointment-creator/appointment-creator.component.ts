import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { GetAppointmentAttributeDto } from 'src/DTOs/shipments/dates/appointmentAttributes/getAppointmentAttributeDto';
import { CreateAppointmentDto } from 'src/DTOs/shipments/dates/appointments/createAppointmentDto';
import { AppointmentAttributesService } from 'src/services/components/shipments/dates/appointment-attributes.service';
import { AppointmentsService } from 'src/services/components/shipments/dates/appointments.service';
import { AppointmentAttributeHandlerComponent } from './appointment-attribute-handler/appointment-attribute-handler.component';
import { GetAppointmentDto } from 'src/DTOs/shipments/dates/appointments/getAppointmentDto';

@Component({
  selector: 'app-appointment-creator',
  standalone: true,
  imports: [
    FormsModule
    // ,
    // AppointmentAttributeHandlerComponent
  ],
  templateUrl: './appointment-creator.component.html',
  styleUrl: './appointment-creator.component.css'
})
export class AppointmentCreatorComponent {
  @Output() appointmentCreated = new EventEmitter<GetAppointmentDto>();

  // selectedAttributeId: number | null = null;

  newAppointment: CreateAppointmentDto = {
    confirmationNumber: '',
    startDate: null,
    endDate: null,
    timeZone: '',
    hasTime: false
    //,appointmentAttributeId: null
  };

  // appointmentAttributes: GetAppointmentAttributeDto[] = [];

  constructor(
    private appointmentService: AppointmentsService,
    //private appointmentAttributeService: AppointmentAttributesService,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    //this.loadAppointmentAttributes();
  }

  // loadAppointmentAttributes(): void {
  //   this.appointmentAttributeService.getAllAppointmentAttributes().subscribe({
  //     next: (data) => (this.appointmentAttributes = data),
  //     error: () => this.toastr.error('Failed to load appointment attributes.')
  //   });
  // }

  createAppointment(): void {
    if (!this.newAppointment.confirmationNumber || !this.newAppointment.startDate || !this.newAppointment.endDate) {
      this.toastr.warning('All fields are required.');
      return;
    }

    //this.newAppointment.appointmentAttributeId = this.selectedAttributeId ?? undefined;

    this.appointmentService.createAppointment(this.newAppointment).subscribe({
      next: (createdAppointment) => {
        this.toastr.success('Appointment created successfully.');
        this.appointmentCreated.emit(createdAppointment);
      },
      error: () => this.toastr.error('Failed to create appointment.')
    });
  }

  cancel(): void {
    this.appointmentCreated.emit(); // Emit 0 to indicate cancel
  }
}
