import { DatePipe, NgIf } from '@angular/common';
import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { CreatePickUpDto } from 'src/DTOs/shipments/pickUps/createPickUpDto';
import { PickUpsService } from 'src/services/components/shipments/pickUps/pick-ups.service';
import { LocationSelectorComponent } from 'src/app/components/products/shared/location-selector/location-selector.component';
import { GetPickUpDto } from 'src/DTOs/shipments/pickUps/getPickUpDto';

@Component({
  selector: 'app-pick-up-selector',
  standalone: true,
  imports: [
    FormsModule,
    NgIf,
    LocationSelectorComponent,
    DatePipe],
  templateUrl: './pick-up-selector.component.html',
  styleUrl: './pick-up-selector.component.css'
})
export class PickUpSelectorComponent {
  @Output() pickUpSelected = new EventEmitter<number>();

  selectedPickUpId: number | null = null;
  selectedPickUp: GetPickUpDto | null = null;

  isCreatingPickUp = false;
  isEditing = false;

  newPickUp: CreatePickUpDto = {
    locationId: null,
    plannedDateTime: new Date(),
    actualArrival: new Date()
  };

  constructor(
    private pickUpService: PickUpsService,
    private toastr: ToastrService
  ) { }

  onLocationSelected(locationId: number) {
    this.newPickUp.locationId = locationId;
  }

  toggleCreatePickUp(): void {
    this.isCreatingPickUp = !this.isCreatingPickUp;
  }

  createPickUp(): void {
    if (!this.newPickUp.locationId) {
      this.toastr.error('Location is required for pickup.');
      return;
    }

    this.pickUpService.createPickUp(this.newPickUp).subscribe({
      next: (createdPickUp) => {
        this.selectedPickUp = createdPickUp;
        this.selectedPickUpId = createdPickUp.pickUpId;
        this.pickUpSelected.emit(createdPickUp.pickUpId);
        this.isCreatingPickUp = false;
        this.toastr.success('Pickup created successfully!');
      },
      error: () => this.toastr.error('Failed to create pickup.')
    });
  }

  editPickUp(): void {
    if (!this.selectedPickUp) return;

    this.newPickUp = {
      locationId: this.selectedPickUp.locationId,
      plannedDateTime: new Date(this.selectedPickUp.plannedDateTime),
      actualArrival: new Date(this.selectedPickUp.actualArrival)
    };

    this.isEditing = true;
  }

  cancelEdit(): void {
    this.isEditing = false;
    this.isCreatingPickUp = false;

    this.newPickUp = {
      locationId: null,
      plannedDateTime: new Date(),
      actualArrival: new Date()
    };
  }

  updatePickUp(): void {
    if (this.selectedPickUpId === null || !this.newPickUp.locationId) {
      this.toastr.error('Invalid pickup update call: ID or location missing');
      return;
    }

    this.pickUpService.updatePickUp(this.selectedPickUpId, this.newPickUp).subscribe({
      next: () => {
        this.toastr.success('Pickup updated');

        this.pickUpService.getPickUpById(this.selectedPickUpId!).subscribe({
          next: (updatedPickUp) => {
            this.selectedPickUp = updatedPickUp;
            this.isEditing = false;
          },
          error: () => this.toastr.error('Failed to refresh pickup after update')
        });
      },
      error: () => this.toastr.error('Failed to update pickup')
    });
  }

  deletePickUp(): void {
    if (this.selectedPickUpId === null) {
      this.toastr.error('Invalid pickup delete call: ID is null');
      return;
    }

    this.pickUpService.deletePickUp(this.selectedPickUpId).subscribe({
      next: () => {
        this.toastr.success('Pickup deleted');

        this.selectedPickUpId = null;
        this.selectedPickUp = null;
        this.isCreatingPickUp = false;
        this.isEditing = false;

        this.newPickUp = {
          locationId: null,
          plannedDateTime: new Date(),
          actualArrival: new Date()
        };

        this.pickUpSelected.emit(0);
      },
      error: () => this.toastr.error('Failed to delete pickup')
    });
  }
}