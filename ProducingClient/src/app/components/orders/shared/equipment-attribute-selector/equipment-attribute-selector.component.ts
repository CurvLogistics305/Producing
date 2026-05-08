import { CommonModule, NgFor, NgIf } from '@angular/common';
import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TemperatureHandlerComponent } from 'src/app/components/products/shared/temperature-handler/temperature-handler.component';
import { WeightHandlerComponent } from 'src/app/components/products/shared/weight-handler/weight-handler.component';
import { GetEquipmentAttributeDto } from 'src/DTOs/asset/equipment/equipmentAttribute/getEquipmentAttributeDto';
import { EquipmentAttributeService } from 'src/services/components/assets/equipments/equipment-attribute.service';

@Component({
  selector: 'app-equipment-attribute-selector',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NgIf,
    NgFor,
    WeightHandlerComponent,
    TemperatureHandlerComponent
  ],
  templateUrl: './equipment-attribute-selector.component.html',
  styleUrl: './equipment-attribute-selector.component.css'
})
export class EquipmentAttributeSelectorComponent implements OnInit {
  equipmentAttributes: GetEquipmentAttributeDto[] = [];
  selectedAttributeId: number | null = null;
  creatingNew = false;

  newAttribute: Partial<GetEquipmentAttributeDto> = {
    description: '',
    active: true,
    weightId: undefined,
    temperatureId: undefined
  };

  @Output() attributeSelected = new EventEmitter<number | null>();
  @Output() formActive = new EventEmitter<boolean>();

  constructor(private equipmentAttributeService: EquipmentAttributeService) { }

  ngOnInit(): void {
    this.loadAttributes();
  }

  loadAttributes(): void {
    this.equipmentAttributeService.getAllEquipmentAttributes().subscribe({
      next: data => (this.equipmentAttributes = data),
      error: () => console.error('Failed to load equipment attributes')
    });
  }

  submitAttribute(): void {
    if (!this.newAttribute.weightId || !this.newAttribute.temperatureId) return;

    const dto = {
      description: this.newAttribute.description ?? '',
      active: this.newAttribute.active ?? true,
      weightId: this.newAttribute.weightId,
      temperatureId: this.newAttribute.temperatureId
    };

    this.equipmentAttributeService.createEquipmentAttribute(dto).subscribe({
      next: (createdEquipmentAttribute) => {
        this.selectedAttributeId = createdEquipmentAttribute.equipmentAttributeId;
        this.attributeSelected.emit(createdEquipmentAttribute.equipmentAttributeId);
        this.creatingNew = false;
        this.formActive.emit(false);
        this.loadAttributes();
      },
      error: () => console.error('Failed to create equipment attribute')
    });
  }

  cancel(): void {
    this.creatingNew = false;
    this.newAttribute = {};
    this.formActive.emit(false);
  }

  startCreate(): void {
    this.creatingNew = true;
    this.formActive.emit(true);
  }

  selectExisting(): void {
    this.attributeSelected.emit(this.selectedAttributeId);
  }
}
