import { NgIf, NgFor, CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnChanges, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { CreateUnitDto } from 'src/DTOs/products/metrics/unit/createUnitDto';
import { GetUnitDto } from 'src/DTOs/products/metrics/unit/getUnitDto';
import { CreateVolumeDto } from 'src/DTOs/products/metrics/volume/createVolumeDto';
import { GetVolumeDto } from 'src/DTOs/products/metrics/volume/getVolumeDto';
import { UnitService } from 'src/services/components/products/metrics/unit.service';
import { VolumeService } from 'src/services/components/products/metrics/volume.service';

@Component({
  selector: 'app-volume-handler',
  standalone: true,
  imports: [
    FormsModule,
    CommonModule,
    NgIf,
    NgFor
  ],
  templateUrl: './volume-handler.component.html',
  styleUrl: './volume-handler.component.css'
})
export class VolumeHandlerComponent implements OnInit, OnChanges {
  volumes: GetVolumeDto[] = [];
  units: GetUnitDto[] = [];

  @Input() selectedId: number | null | undefined = null;

  selectedVolumeId: number | null = null;
  newVolume: CreateVolumeDto = { value: 0, unitId: 0 };

  isCreatingNewVolume = false;
  isCreatingNewUnit = false;
  newUnit: CreateUnitDto = { key: '', value: '' };

  @Output() volumeSelected = new EventEmitter<number>();

  constructor(
    private volumeService: VolumeService,
    private unitService: UnitService,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.loadVolumes();
    this.loadUnits();
  }

  ngOnChanges(): void {
    if (this.selectedId != null) {
      this.selectedVolumeId = this.selectedId;
    }
  }

  loadVolumes(): void {
    this.volumeService.getAllVolumes().subscribe({
      next: (data) => (this.volumes = data),
      error: () => this.toastr.error('Failed to load volumes')
    });
  }

  loadUnits(): void {
    this.unitService.getAllUnits().subscribe({
      next: (data) => (this.units = data),
      error: () => this.toastr.error('Failed to load units')
    });
  }

  getUnitLabel(unitId: number): string {
    const unit = this.units.find(u => u.unitId === unitId);
    return unit ? `${unit.key} (${unit.value})` : '';
  }

  onVolumeChange(): void {
    if (this.selectedVolumeId) {
      this.volumeSelected.emit(this.selectedVolumeId);
    }
  }

  toggleCreateNew(): void {
    this.isCreatingNewVolume = !this.isCreatingNewVolume;
  }

  toggleCreateUnit(): void {
    this.isCreatingNewUnit = !this.isCreatingNewUnit;
  }

  createUnit(): void {
    if (!this.newUnit.key || !this.newUnit.value) {
      this.toastr.warning('Both Unit Key and Value are required');
      return;
    }

    this.unitService.createUnit(this.newUnit).subscribe({
      next: (createdUnit) => {
        this.toastr.success('Unit created successfully');

        this.units = [...this.units, createdUnit];

        this.newVolume.unitId = createdUnit.unitId;

        this.newUnit = { key: '', value: '' };
        this.isCreatingNewUnit = false;
      },
      error: () => this.toastr.error('Failed to create unit')
    });
  }

  cancelNewVolume(): void {
    this.isCreatingNewVolume = false;
    this.isCreatingNewUnit = false;

    // Reset both forms
    this.newVolume = { value: 0, unitId: 0 };
    this.newUnit = { key: '', value: '' };
  }

  createNewVolume(): void {
    if (!this.newVolume.value || this.newVolume.unitId === 0) {
      this.toastr.warning('Volume value and unit are required');
      return;
    }

    this.volumeService.createVolume(this.newVolume).subscribe({
      next: (createdVolume) => {
        this.toastr.success('Volume created successfully');

        // 🔁 Append to list directly
        this.volumes.push(createdVolume);

        // ✅ Set and emit
        this.selectedVolumeId = createdVolume.volumeId;
        this.volumeSelected.emit(createdVolume.volumeId);

        // Reset
        this.newVolume = { value: 0, unitId: 0 };
        this.isCreatingNewVolume = false;
        this.isCreatingNewUnit = false;
      },
      error: () => this.toastr.error('Failed to create volume')
    });
  }
}