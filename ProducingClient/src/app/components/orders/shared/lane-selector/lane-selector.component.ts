import { NgFor, NgIf } from '@angular/common';
import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { CreateLaneDto } from 'src/DTOs/shipments/routes/lane/createLaneDto';
import { GetLaneDto } from 'src/DTOs/shipments/routes/lane/getLaneDto';
import { LaneService } from 'src/services/components/shipments/routes/lane.service';

@Component({
  selector: 'app-lane-selector',
  standalone: true,
  imports: [FormsModule, NgFor, NgIf],
  templateUrl: './lane-selector.component.html',
  styleUrl: './lane-selector.component.css'
})
//NOTE: COMPONENT SUSPECT TO BE REMOVED
export class LaneSelectorComponent implements OnInit {
  @Output() laneSelected = new EventEmitter<number>();

  lanes: GetLaneDto[] = [];
  selectedLaneId: number | null = null;
  isCreatingLane = false;
  isEditingLane = false;

  newLane: CreateLaneDto = {
    start: '',
    end: ''
  };

  constructor(
    private laneService: LaneService,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.loadLanes();
  }

  loadLanes(): void {
    this.laneService.getAllLanes().subscribe({
      next: (data) => (this.lanes = data),
      error: () => this.toastr.error('Failed to load lanes.')
    });
  }

  toggleCreateLane(): void {
    this.isCreatingLane = !this.isCreatingLane;
    this.isEditingLane = false;
    this.resetForm();
  }

  createLane(): void {
    if (!this.newLane.start || !this.newLane.end) {
      this.toastr.error('Start and End locations are required.');
      return;
    }

    this.laneService.createLane(this.newLane).subscribe({
      next: (createdLane) => {
        this.toastr.success('Lane created successfully!');
        this.selectedLaneId = createdLane.laneId;
        this.laneSelected.emit(createdLane.laneId);
        this.loadLanes();
        this.cancelEdit(); // Reset flags + form
      },
      error: () => this.toastr.error('Failed to create lane.')
    });
  }

  updateLane(): void {
    if (this.selectedLaneId == null || !this.newLane.start || !this.newLane.end) {
      this.toastr.error('Cannot update: ID or fields missing');
      return;
    }

    this.laneService.updateLane(this.selectedLaneId, this.newLane).subscribe({
      next: () => {
        this.toastr.success('Lane updated successfully');
        this.loadLanes();
        this.cancelEdit(); // Reset flags + form
      },
      error: () => this.toastr.error('Failed to update lane')
    });
  }

  editLane(): void {
    const selected = this.lanes.find(l => l.laneId === this.selectedLaneId);
    if (!selected) return;

    this.newLane = {
      start: selected.start,
      end: selected.end
    };

    this.isCreatingLane = true;
    this.isEditingLane = true;
  }

  deleteLane(): void {
    if (!this.selectedLaneId) return;

    this.laneService.deleteLane(this.selectedLaneId).subscribe({
      next: () => {
        this.toastr.success('Lane deleted');
        this.selectedLaneId = null;
        this.laneSelected.emit(0);
        this.loadLanes();
        this.cancelEdit(); // Clean up form state
      },
      error: () => this.toastr.error('Failed to delete lane')
    });
  }

  selectLane(laneId: number | null): void {
    this.selectedLaneId = laneId;
    this.laneSelected.emit(laneId ?? 0);
  }

  cancelEdit(): void {
    this.resetForm();
    this.isCreatingLane = false;
    this.isEditingLane = false;
  }

  resetForm(): void {
    this.newLane = {
      start: '',
      end: ''
    };
  }
}
