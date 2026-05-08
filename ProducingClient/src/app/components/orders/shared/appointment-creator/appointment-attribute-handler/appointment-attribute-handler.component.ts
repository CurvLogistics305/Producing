import { CommonModule } from '@angular/common';
import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { CreateAppointmentAttributeDto } from 'src/DTOs/shipments/dates/appointmentAttributes/createAppointmentAttributeDto';
import { GetAppointmentAttributeDto } from 'src/DTOs/shipments/dates/appointmentAttributes/getAppointmentAttributeDto';
import { AppointmentAttributesService } from 'src/services/components/shipments/dates/appointment-attributes.service';
import { CarrierDropdownComponent } from '../../carrier-dropdown/carrier-dropdown.component';
import { DirectionDropdownComponent } from '../../direction-dropdown/direction-dropdown.component';
import { EquipmentSelectorComponent } from '../../equipment-selector/equipment-selector.component';

@Component({
  selector: 'app-appointment-attribute-handler',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    CarrierDropdownComponent,
    DirectionDropdownComponent,
    EquipmentSelectorComponent
  ],
  templateUrl: './appointment-attribute-handler.component.html',
  styleUrl: './appointment-attribute-handler.component.css'
})
export class AppointmentAttributeHandlerComponent implements OnInit {
  @Output() attributeSelected = new EventEmitter<number | null>();

  appointmentAttributes: GetAppointmentAttributeDto[] = [];
  selectedAttributeId: number | null = null;

  creatingNew = false;
  isEquipmentFormActive = false;

  newAttribute: CreateAppointmentAttributeDto = {
    equipmentId: 0,
    carrierId: 0,
    directionId: 0,
    typeInfo: '',
    serviceType: '',
    trailerType: '',
    noteIds: [],
    appointmentServiceIds: [],
    userIds: [],
    orderIds: []
  };

  constructor(
    private appointmentAttributeService: AppointmentAttributesService,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.loadAttributes();
  }

  loadAttributes(): void {
    this.appointmentAttributeService.getAllAppointmentAttributes().subscribe({
      next: (data) => (this.appointmentAttributes = data),
      error: () => this.toastr.error('Failed to load appointment attributes.')
    });
  }

  selectAttribute(): void {
    this.attributeSelected.emit(this.selectedAttributeId);
  }

  createAttribute(): void {
    this.appointmentAttributeService.createAppointmentAttribute(this.newAttribute).subscribe({
      next: (createdAppointmentAttribute) => {
        this.toastr.success('Appointment attribute created!');
        this.selectedAttributeId = createdAppointmentAttribute.appointmentAttributeId;
        this.attributeSelected.emit(createdAppointmentAttribute.appointmentAttributeId);
        this.creatingNew = false;
        this.resetForm();
        this.loadAttributes();
      },
      error: () => this.toastr.error('Failed to create appointment attribute.')
    });
  }

  cancelCreate(): void {
    this.creatingNew = false;
  }

  private resetForm(): void {
    this.newAttribute = {
      equipmentId: 0,
      carrierId: 0,
      directionId: 0,
      typeInfo: '',
      serviceType: '',
      trailerType: '',
      noteIds: [],
      appointmentServiceIds: [],
      userIds: [],
      orderIds: []
    };
  }
}
