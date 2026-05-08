import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { CreateShipmentStartDateDto } from 'src/DTOs/shipments/dates/shipmentDate/createShipmentStartDateDto';
import { GetShipmentStartDateDto } from 'src/DTOs/shipments/dates/shipmentDate/getShipmentStartDateDto';
import { ShipmentStartDateService } from 'src/services/components/shipments/dates/shipment-start-date.service';

@Component({
  selector: 'app-shipment-start-date-creator',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './shipment-start-date-creator.component.html',
  styleUrl: './shipment-start-date-creator.component.css'
})
export class ShipmentStartDateCreatorComponent {
  @Output() shipmentStartDateCreated = new EventEmitter<GetShipmentStartDateDto>();
  @Output() cancelEvent = new EventEmitter<void>();

  newShipmentStartDate: CreateShipmentStartDateDto = {
    type: '',
    date: new Date(),
    timeZone: ''
  };

  constructor(
    private shipmentStartDateService: ShipmentStartDateService,
    private toastr: ToastrService) { }

  createShipmentStartDate(): void {
    if (!this.newShipmentStartDate.type || !this.newShipmentStartDate.date || !this.newShipmentStartDate.timeZone) {
      this.toastr.warning('All fields are required.');
      return;
    }

    this.shipmentStartDateService.createShipmentStartDate(this.newShipmentStartDate).subscribe({
      next: () => {
        this.shipmentStartDateService.getAllShipmentStartDates().subscribe((data) => {
          const createdStartDate = data[data.length - 1]; // Assume last created
          this.shipmentStartDateCreated.emit(createdStartDate);
          this.toastr.success('Shipment Start Date created successfully.');
        });
      },
      error: () => this.toastr.error('Failed to create Shipment Start Date.')
    });
  }

  cancel(): void {
    this.cancelEvent.emit();
  }
}