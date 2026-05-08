import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { CreateWeightDto } from 'src/DTOs/products/metrics/weight/createWeightDto';
import { GetWeightDto } from 'src/DTOs/products/metrics/weight/getWeightDto';
import { WeightService } from 'src/services/components/products/metrics/weight.service';
import { NgIf, NgFor } from '@angular/common';

@Component({
  selector: 'app-weight-handler',
  standalone: true,
  imports: [FormsModule, NgIf, NgFor],
  templateUrl: './weight-handler.component.html',
  styleUrl: './weight-handler.component.css'
})
export class WeightHandlerComponent implements OnInit {
  @Output() weightSelected = new EventEmitter<number>(); // Emit WeightId to parent
  @Input() value: number | null = null;

  weights: GetWeightDto[] = [];
  selectedWeightId: number | null = null;

  newWeight: CreateWeightDto = {
    weightType: 'net',
    net: null,
    gross: null,
    unit: 'lbs',
    amount: null
  };

  isCreatingNew = false;

  weightTypes = [
    { value: 'net', label: 'Net Weight' },
    { value: 'gross', label: 'Gross Weight' }
  ];

  weightUnits = [
    { value: 'kg', label: 'Kilograms (kg)' },
    { value: 'lbs', label: 'Pounds (lbs)' },
    { value: 'g', label: 'Grams (g)' },
    { value: 'oz', label: 'Ounces (oz)' }
  ];

  constructor(
    private weightService: WeightService,
    private toastr: ToastrService
  ) { }

  ngOnInit() {
    this.loadWeights();
    this.selectedWeightId = this.value ?? null; // Bind from parent
  }

  loadWeights() {
    this.weightService.getAllWeights().subscribe({
      next: (weights) => {
        this.weights = weights;

        if (this.value) {
          const exists = weights.find(w => w.weightId === this.value);
          if (exists) {
            this.selectedWeightId = this.value;
          }
        }
      },
      error: () => this.toastr.error('Failed to load weights.')
    });
  }

  onWeightSelect() {
    if (this.selectedWeightId !== null) {
      this.weightSelected.emit(this.selectedWeightId);
    }
  }

  openNewWeightForm() {
    this.isCreatingNew = true;
  }

  validationErrors: string[] = [];

  validateNewWeight(): string[] {
    const errors: string[] = [];

    if (!this.newWeight.weightType) {
      errors.push("You're missing the Weight Type.");
    }

    if (!this.newWeight.unit) {
      errors.push("You're missing the Unit.");
    }

    if (this.newWeight.amount == null || this.newWeight.amount <= 0) {
      errors.push("You're missing a valid Amount.");
    }

    if (this.newWeight.net == null) {
      errors.push("You're missing the Net Weight.");
    } else if (this.newWeight.net < 0) {
      errors.push("Net Weight cannot be negative.");
    }

    if (this.newWeight.gross == null) {
      errors.push("You're missing the Gross Weight.");
    } else if (this.newWeight.gross < 0) {
      errors.push("Gross Weight cannot be negative.");
    }

    if (
      this.newWeight.net != null &&
      this.newWeight.gross != null &&
      this.newWeight.gross < this.newWeight.net
    ) {
      errors.push("Gross Weight cannot be less than Net Weight.");
    }

    return errors;
  }

  createNewWeight() {
    this.validationErrors = this.validateNewWeight();

    if (this.validationErrors.length > 0) {
      // Optional: keep toastr minimal
      this.toastr.error('Please fix the errors below.');
      return;
    }

    this.weightService.createWeight(this.newWeight).subscribe({
      next: (weightId) => {
        if (typeof weightId !== 'number' || isNaN(weightId)) {
          this.toastr.error('Invalid weight ID received.');
          return;
        }

        const newWeight: GetWeightDto = {
          weightId,
          weightType: this.newWeight.weightType,
          unit: this.newWeight.unit,
          amount: this.newWeight.amount!,
          net: this.newWeight.net ?? 0,
          gross: this.newWeight.gross ?? 0
        };

        this.weights = [...this.weights, newWeight];
        this.selectedWeightId = weightId;
        this.weightSelected.emit(weightId);

        this.isCreatingNew = false;
        this.resetNewWeight();

        this.toastr.success('Weight added successfully.');
      },
      error: () => this.toastr.error('Failed to add weight.')
    });
  }
  
  resetNewWeight() {
    this.validationErrors = [];

    this.newWeight = {
      weightType: 'net',
      net: null,
      gross: null,
      unit: 'lbs',
      amount: null
    };
  }
}
