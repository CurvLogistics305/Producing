import { NgFor } from '@angular/common';
import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { CreateDirectionDto } from 'src/DTOs/orders/directions/createDirectionDto';
import { GetDirectionDto } from 'src/DTOs/orders/directions/getDirectionDto';
import { UpdateDirectionDto } from 'src/DTOs/orders/directions/updateDirectionDto';
import { DirectionService } from 'src/services/components/orders/direction.service';

@Component({
  selector: 'app-direction-creator',
  standalone: true,
  imports: [FormsModule, NgFor],
  templateUrl: './direction-creator.component.html',
  styleUrl: './direction-creator.component.css'
})
export class DirectionCreatorComponent implements OnInit {
  @Output() directionCreated = new EventEmitter<GetDirectionDto>();

  directions: GetDirectionDto[] = [];
  newDirection: CreateDirectionDto = { key: '', value: '' };
  editingDirection: GetDirectionDto | null = null;

  constructor(
    private directionService: DirectionService,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.loadDirections();
  }

  loadDirections(): void {
    this.directionService.getAllDirections().subscribe({
      next: (directions) => (this.directions = directions),
      error: () => this.toastr.error('Failed to load directions.')
    });
  }

  createDirection(): void {
    if (!this.newDirection.key || !this.newDirection.value) {
      this.toastr.warning('Both Key and Value are required.');
      return;
    }

    this.directionService.createDirection(this.newDirection).subscribe({
      next: () => {
        this.toastr.success('Direction created successfully.');
        this.directionService.getAllDirections().subscribe((directions) => {
          const newDirection = directions[directions.length - 1]; // Assuming last one is new
          this.directionCreated.emit(newDirection); // ✅ Emit the new direction
        });
        this.newDirection = { key: '', value: '' }; // Reset form
      },
      error: () => this.toastr.error('Failed to create direction.')
    });
  }

  editDirection(direction: GetDirectionDto): void {
    this.editingDirection = { ...direction };
  }

  updateDirection(): void {
    if (!this.editingDirection) return;

    const updatedDirection: CreateDirectionDto = {
      key: this.editingDirection.key,
      value: this.editingDirection.value
    };

    this.directionService.updateDirection(this.editingDirection.directionId, updatedDirection).subscribe({
      next: () => {
        this.toastr.success('Direction updated successfully.');
        this.editingDirection = null;
        this.loadDirections();
      },
      error: () => this.toastr.error('Failed to update direction.')
    });
  }

  deleteDirection(directionId: number): void {
    this.directionService.deleteDirection(directionId).subscribe({
      next: () => {
        this.toastr.success('Direction deleted successfully.');
        this.loadDirections();
      },
      error: () => this.toastr.error('Failed to delete direction.')
    });
  }

  cancelEdit(): void {
    this.editingDirection = null;
  }
}