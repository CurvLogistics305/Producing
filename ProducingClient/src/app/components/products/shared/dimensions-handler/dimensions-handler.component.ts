import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CreateDimensionDto } from 'src/DTOs/products/metrics/dimension/createDimensionDto';
import { GetDimensionDto } from 'src/DTOs/products/metrics/dimension/getDimensionDto';

@Component({
  selector: 'app-dimensions-handler',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './dimensions-handler.component.html',
  styleUrl: './dimensions-handler.component.css'
})
export class DimensionsHandlerComponent {
  @Input() existingDimension?: GetDimensionDto;
  @Output() dimensionSelected = new EventEmitter<CreateDimensionDto>();

  dimension: CreateDimensionDto = {
    length: 0,
    width: 0,
    height: 0,
    unit: 'cm' // Default unit
  };

  isEditing = false;

  ngOnInit() {
    if (this.existingDimension) {
      this.isEditing = true;
      this.dimension = {
        length: this.existingDimension.length,
        width: this.existingDimension.width,
        height: this.existingDimension.height,
        unit: this.existingDimension.unit
      };
    }
  }

  saveDimension() {
    if (this.dimension.length <= 0 || this.dimension.width <= 0 || this.dimension.height <= 0) {
      alert('Please enter valid dimensions.');
      return;
    }

    this.dimensionSelected.emit(this.dimension);
  }

  cancel() {
    this.dimension = { length: 0, width: 0, height: 0, unit: 'cm' };
    this.isEditing = false;
  }
}
