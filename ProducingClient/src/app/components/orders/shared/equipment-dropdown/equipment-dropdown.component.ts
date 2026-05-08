import { CommonModule, NgFor } from '@angular/common';
import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { GetEquipmentDto } from 'src/DTOs/asset/equipment/getEquipmentDto';
import { EquipmentService } from 'src/services/components/assets/equipments/equipment.service';

@Component({
  selector: 'app-equipment-dropdown',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NgFor
  ],
  templateUrl: './equipment-dropdown.component.html',
  styleUrl: './equipment-dropdown.component.css'
})
export class EquipmentDropdownComponent implements OnInit {
  @Input() value: number | null = null;
  @Output() valueChange = new EventEmitter<number>();

  @Input() disabled: boolean = false;

  equipments: GetEquipmentDto[] = [];

  constructor(private equipmentService: EquipmentService) { }

  ngOnInit(): void {
    this.equipmentService.getAllEquipments().subscribe({
      next: (e) => this.equipments = e
    });
  }

  addEquipmentToList(newEquipment: GetEquipmentDto): void {
    this.equipments.push(newEquipment);
    this.value = newEquipment.equipmentId;
    this.valueChange.emit(this.value);
  }
}