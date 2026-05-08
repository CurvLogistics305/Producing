import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NgIf, NgFor } from '@angular/common';
import { ToastrService } from 'ngx-toastr';
import { SpecialConditionService } from 'src/services/components/products/special-condition.service';
import { CreateSpecialConditionDto } from 'src/DTOs/products/specialConditions/createSpecialConditionDto';
import { GetSpecialConditionDto } from 'src/DTOs/products/specialConditions/getSpecialConditionDto';

@Component({
  selector: 'app-special-conditions-handler',
  standalone: true,
  imports: [FormsModule, NgIf, NgFor],
  templateUrl: './special-conditions-handler.component.html',
  styleUrl: './special-conditions-handler.component.css'
})
export class SpecialConditionsHandlerComponent implements OnInit {
  specialConditions: GetSpecialConditionDto[] = [];
  selectedSpecialConditionId: number | null = null;

  isCreatingNewSpecialCondition = false;
  newSpecialCondition: CreateSpecialConditionDto = {
    isHazmat: false,
    isOdorSensitive: false,
    isPerishable: false
  };

  @Output() specialConditionSelected = new EventEmitter<number>();

  constructor(
    private specialConditionService: SpecialConditionService,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.loadSpecialConditions();
  }

  loadSpecialConditions(): void {
    this.specialConditionService.getAllSpecialConditions().subscribe({
      next: (data) => (this.specialConditions = data),
      error: () => this.toastr.error('Failed to load special conditions')
    });
  }

  onSpecialConditionChange(): void {
    if (this.selectedSpecialConditionId) {
      this.specialConditionSelected.emit(this.selectedSpecialConditionId);
    }
  }

  toggleCreateNew(): void {
    this.isCreatingNewSpecialCondition = !this.isCreatingNewSpecialCondition;
  }

  createNewSpecialCondition(): void {
    this.specialConditionService.createSpecialCondition(this.newSpecialCondition).subscribe({
      next: (createdSpecialCondition) => {
        this.toastr.success('Special condition created successfully');
        this.selectedSpecialConditionId = createdSpecialCondition.specialConditionId;
        this.specialConditionSelected.emit(createdSpecialCondition.specialConditionId);
        this.isCreatingNewSpecialCondition = false;
        this.newSpecialCondition = {
          isHazmat: false,
          isOdorSensitive: false,
          isPerishable: false
        };
        this.loadSpecialConditions();
      },
      error: () => this.toastr.error('Failed to create special condition')
    });
  }
}
