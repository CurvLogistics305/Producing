import { NgFor, NgIf } from '@angular/common';
import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { CreateTemperatureDto } from 'src/DTOs/temperatures/createTemperatureDto';
import { GetTemperatureDto } from 'src/DTOs/temperatures/getTemperatureDto';
import { GetTemperatureStatusDto } from 'src/DTOs/temperatures/temperatureStatus/getTemperatureStatusDto';
import { TemperatureStatusService } from 'src/services/components/temperatures/temperature-status.service';
import { TemperatureService } from 'src/services/components/temperatures/temperature.service';
import { TemperatureStatusSelectorComponent } from './temperature-status-selector/temperature-status-selector.component';

@Component({
  selector: 'app-temperature-handler',
  standalone: true,
  imports: [FormsModule, NgIf, NgFor, TemperatureStatusSelectorComponent],
  templateUrl: './temperature-handler.component.html',
  styleUrl: './temperature-handler.component.css'
})
export class TemperatureHandlerComponent implements OnInit {
  @Output() temperatureSelected = new EventEmitter<number>();

  temperatures: GetTemperatureDto[] = [];
  temperatureStatuses: GetTemperatureStatusDto[] = [];

  selectedTemperatureId: number | null = null;

  showCreateForm = false;

  newTemperature: CreateTemperatureDto = {
    temperatureName: '',
    temp: 0,
    unit: '°C',
    max: 0,
    min: 0,
    temperatureStatusId: 0
  };

  constructor(
    private temperatureService: TemperatureService,
    private temperatureStatusService: TemperatureStatusService,
    private toastr: ToastrService
  ) { }

  ngOnInit() {
    this.loadTemperatures();
    this.loadTemperatureStatuses();
  }

  toggleCreateForm(event: Event): void {
    event.preventDefault();
    this.showCreateForm = !this.showCreateForm;
  }

  loadTemperatures() {
    this.temperatureService.getAllTemperatures().subscribe({
      next: (data) => this.temperatures = data,
      error: () => this.toastr.error('Failed to load temperatures.')
    });
  }

  loadTemperatureStatuses() {
    this.temperatureStatusService.getAllTemperatureStatuses().subscribe({
      next: (data) => this.temperatureStatuses = data,
      error: () => this.toastr.error('Failed to load temperature statuses.')
    });
  }

  onTemperatureSelect() {
    if (this.selectedTemperatureId) {
      this.temperatureSelected.emit(this.selectedTemperatureId);
    }
  }

  onStatusSelected(statusId: number) {
    this.newTemperature.temperatureStatusId = Number(statusId);
  }

  setTemperatureStatusId(id: number) {
    this.newTemperature.temperatureStatusId = id;
  }

  saveTemperature() {
    if (!this.newTemperature.temperatureName || this.newTemperature.temperatureStatusId <= 0) {
      this.toastr.error('Temperature name and status are required.');
      return;
    }

    this.temperatureService.createTemperature(this.newTemperature).subscribe({
      next: (createdTemperature) => {
        this.toastr.success('Temperature added successfully.');
        this.selectedTemperatureId = createdTemperature.temperatureId;
        this.temperatureSelected.emit(createdTemperature.temperatureId);
        this.loadTemperatures();
        this.resetForm();
        this.showCreateForm = false;
      },
      error: () => this.toastr.error('Failed to save temperature.')
    });
  }

  resetForm() {
    this.newTemperature = {
      temperatureName: '',
      temp: 0,
      unit: '°C',
      max: 0,
      min: 0,
      temperatureStatusId: 0
    };
    this.showCreateForm = false;
  }
}