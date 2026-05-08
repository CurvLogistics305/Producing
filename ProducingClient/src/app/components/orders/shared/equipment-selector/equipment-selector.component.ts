import { CommonModule, NgIf, NgFor } from "@angular/common";
import { Component, OnInit, Input, Output, EventEmitter, ViewChild } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { CreateEquipmentDto } from "src/DTOs/asset/equipment/createEquipmentDto";
import { EquipmentService } from "src/services/components/assets/equipments/equipment.service";
import { EquipmentAttributeSelectorComponent } from "../equipment-attribute-selector/equipment-attribute-selector.component";
import { EquipmentDropdownComponent } from "../equipment-dropdown/equipment-dropdown.component";

@Component({
  selector: 'app-equipment-selector',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NgIf,
    EquipmentDropdownComponent,
    EquipmentAttributeSelectorComponent
  ],
  templateUrl: './equipment-selector.component.html',
  styleUrl: './equipment-selector.component.css'
})
export class EquipmentSelectorComponent implements OnInit {
  @Input() value: number | null = null;
  @Output() valueChange = new EventEmitter<number | null>();

  creating = false;
  formIsActive = false;

  @ViewChild(EquipmentDropdownComponent) dropdownRef!: EquipmentDropdownComponent;

  @Output() formActive = new EventEmitter<boolean>();

  newEquipment: Partial<CreateEquipmentDto> = {
    equipmentType: '',
    qty: 1,
    size: '',
    equipmentAttributeId: 0
  };

  constructor(private equipmentService: EquipmentService) { }

  ngOnInit(): void { }

  startCreate(): void {
    this.creating = true;
    this.formActive.emit(true);
  }

  submit(): void {
    if (!this.newEquipment.equipmentType || !this.newEquipment.size || this.newEquipment.equipmentAttributeId == null) return;

    const dto: CreateEquipmentDto = {
      equipmentType: this.newEquipment.equipmentType!,
      qty: this.newEquipment.qty ?? 1,
      size: this.newEquipment.size!,
      equipmentAttributeId: this.newEquipment.equipmentAttributeId!
    };

    this.equipmentService.createEquipment(dto).subscribe({
      next: (createdEquipment) => {
        this.value = createdEquipment.equipmentId;
        this.valueChange.emit(createdEquipment.equipmentId);
        this.dropdownRef.addEquipmentToList(createdEquipment);

        this.creating = false;
        this.formActive.emit(false);
        this.newEquipment = {};
      },
      error: () => console.error('Failed to create equipment')
    });
  }

  cancel(): void {
    this.creating = false;
    this.newEquipment = {};
    this.formIsActive = false;
    this.formActive.emit(false);
  }

  handleAttributeSelected(attrId: number | null) {
    this.newEquipment.equipmentAttributeId = attrId ?? undefined;
  }
}
