import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { NgIf, NgFor } from '@angular/common';
import { CreateTraceabilityDto } from 'src/DTOs/products/packages/traceability/createTraceabilityDto';
import { GetTraceabilityDto } from 'src/DTOs/products/packages/traceability/getTraceabilityDto';
import { TraceabilityService } from 'src/services/components/products/packages/traceability.service';

@Component({
  selector: 'app-traceability-handler',
  standalone: true,
  imports: [FormsModule, NgIf, NgFor],
  templateUrl: './traceability-handler.component.html',
  styleUrl: './traceability-handler.component.css'
})
export class TraceabilityHandlerComponent implements OnInit {
  traceabilities: GetTraceabilityDto[] = [];
  selectedTraceabilityId: number | null = null;

  isCreatingNewTraceability = false;
  newTraceability: CreateTraceabilityDto = {
    baseIdName: '',
    altBaseIdName: '',
    secondaryIdName: '',
    altSecondaryIdName: '',
    tertiaryIdName: '',
    altTertiaryIdName: ''
  };

  @Output() traceabilitySelected = new EventEmitter<number>();

  constructor(
    private traceabilityService: TraceabilityService,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.loadTraceabilities();
  }

  loadTraceabilities(): void {
    this.traceabilityService.getAllTraceabilities().subscribe({
      next: (data) => this.traceabilities = data,
      error: () => this.toastr.error('Failed to load traceabilities')
    });
  }

  onTraceabilityChange(): void {
    if (this.selectedTraceabilityId) {
      this.traceabilitySelected.emit(this.selectedTraceabilityId);
    }
  }

  toggleCreateNew(): void {
    this.isCreatingNewTraceability = !this.isCreatingNewTraceability;
  }

  createNewTraceability(): void {
    const { baseIdName, secondaryIdName, tertiaryIdName } = this.newTraceability;

    if (!baseIdName || !secondaryIdName || !tertiaryIdName) {
      this.toastr.warning('Base, Secondary, and Tertiary IDs are required');
      return;
    }

    this.traceabilityService.createTraceability(this.newTraceability).subscribe({
      next: (createdTraceability) => {
        this.toastr.success('Traceability created successfully');
        this.selectedTraceabilityId = createdTraceability.traceabilityId;
        this.traceabilitySelected.emit(createdTraceability.traceabilityId);
        this.loadTraceabilities();
        this.isCreatingNewTraceability = false;
      },
      error: () => this.toastr.error('Failed to create traceability')
    });
  }
}
