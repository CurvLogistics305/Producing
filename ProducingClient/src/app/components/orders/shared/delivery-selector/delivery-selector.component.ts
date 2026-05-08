import { DatePipe, NgIf } from '@angular/common';
import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { LocationSelectorComponent } from 'src/app/components/products/shared/location-selector/location-selector.component';
import { CreateDeliveryDto } from 'src/DTOs/shipments/deliveries/createDeliveryDto';
import { GetDeliveryDto } from 'src/DTOs/shipments/deliveries/getDeliveryDto';
import { DeliveriesService } from 'src/services/components/shipments/deliveries/deliveries.service';

@Component({
  selector: 'app-delivery-selector',
  standalone: true,
  imports: [
    FormsModule,
    NgIf,
    LocationSelectorComponent,
    DatePipe],
  templateUrl: './delivery-selector.component.html',
  styleUrl: './delivery-selector.component.css'
})
export class DeliverySelectorComponent {
  @Output() deliverySelected = new EventEmitter<number>();

  selectedDeliveryId!: number;
  selectedDelivery: GetDeliveryDto | null = null;

  isCreatingDelivery = false;
  isEditing = false;

  newDelivery: CreateDeliveryDto = {
    locationId: null,
    plannedDateTime: new Date(),
    actualArrival: new Date()
  };

  constructor(
    private deliveryService: DeliveriesService,
    private toastr: ToastrService
  ) { }

  onLocationSelected(locationId: number) {
    this.newDelivery.locationId = locationId;
  }

  toggleCreateDelivery(): void {
    this.isCreatingDelivery = !this.isCreatingDelivery;
  }

  createDelivery(): void {
    if (!this.newDelivery.locationId) {
      this.toastr.error('Location is required for delivery.');
      return;
    }

    this.deliveryService.createDelivery(this.newDelivery).subscribe({
      next: (createdDelivery) => {
        this.selectedDelivery = createdDelivery;
        this.selectedDeliveryId = createdDelivery.deliveryId;
        this.deliverySelected.emit(createdDelivery.deliveryId);
        this.isCreatingDelivery = false;
        this.toastr.success('Delivery created successfully!');
      },
      error: () => this.toastr.error('Failed to create delivery.')
    });
  }

  editDelivery(): void {
    if (!this.selectedDelivery) return;

    this.newDelivery = {
      locationId: this.selectedDelivery.locationId,
      plannedDateTime: new Date(this.selectedDelivery.plannedDateTime),
      actualArrival: new Date(this.selectedDelivery.actualArrival)
    };

    this.isEditing = true;
  }

  cancelEdit(): void {
    this.isEditing = false;
    this.isCreatingDelivery = false;

    this.newDelivery = {
      locationId: null,
      plannedDateTime: new Date(),
      actualArrival: new Date()
    };
  }

  updateDelivery(): void {
    if (!this.selectedDeliveryId || !this.newDelivery.locationId) return;

    this.deliveryService.updateDelivery(this.selectedDeliveryId, this.newDelivery).subscribe({
      next: () => {
        this.toastr.success('Delivery updated');

        this.deliveryService.getDeliveryById(this.selectedDeliveryId).subscribe({
          next: (updatedDelivery) => {
            this.selectedDelivery = updatedDelivery;
            this.isEditing = false;
          },
          error: () => this.toastr.error('Failed to refresh delivery after update')
        });
      },
      error: () => this.toastr.error('Failed to update delivery')
    });
  }

  deleteDelivery(): void {
    if (!this.selectedDeliveryId) return;

    this.deliveryService.deleteDelivery(this.selectedDeliveryId).subscribe({
      next: () => {
        this.toastr.success('Delivery deleted');

        this.selectedDeliveryId = 0;
        this.selectedDelivery = null;
        this.isCreatingDelivery = false;
        this.isEditing = false;

        this.newDelivery = {
          locationId: null,
          plannedDateTime: new Date(),
          actualArrival: new Date()
        };

        this.deliverySelected.emit(0);
      },
      error: () => this.toastr.error('Failed to delete delivery')
    });
  }
}