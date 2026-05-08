import { NgFor, NgIf } from '@angular/common';
import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { GetTemperatureStatusDto } from 'src/DTOs/temperatures/temperatureStatus/getTemperatureStatusDto';
import { CreateTemperatureStatusDto } from 'src/DTOs/temperatures/temperatureStatus/createTemperatureStatusDto';
import { TemperatureStatusService } from 'src/services/components/temperatures/temperature-status.service';

@Component({
  selector: 'app-temperature-status-selector',
  standalone: true,
  imports: [FormsModule, NgIf, NgFor],
  templateUrl: './temperature-status-selector.component.html',
  styleUrl: './temperature-status-selector.component.css'
})
export class TemperatureStatusSelectorComponent implements OnInit {
  @Output() temperatureStatusSelected = new EventEmitter<number>();

  temperatureStatuses: GetTemperatureStatusDto[] = [];
  selectedStatusId: number | null = null;
  creatingNewStatus = false;
  newStatus: CreateTemperatureStatusDto = { status: '' };

  constructor(
    private temperatureStatusService: TemperatureStatusService,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    this.loadStatuses();
  }

  loadStatuses(): void {
    this.temperatureStatusService.getAllTemperatureStatuses().subscribe({
      next: (data) => this.temperatureStatuses = data,
      error: () => this.toastr.error('Failed to load temperature statuses.')
    });
  }

  onSelect(): void {
    const id = Number(this.selectedStatusId);
    if (id > 0) {
      this.temperatureStatusSelected.emit(id);
    }
  }

  saveNewStatus(): void {
    if (!this.newStatus.status.trim()) {
      this.toastr.warning('Status name is required');
      return;
    }

    this.temperatureStatusService.createTemperatureStatus(this.newStatus).subscribe({
      next: (id) => {
        const createdStatus: GetTemperatureStatusDto = {
          temperatureStatusId: id,
          status: this.newStatus.status
        };

        this.temperatureStatuses.push(createdStatus);

        this.selectedStatusId = id;
        this.temperatureStatusSelected.emit(id);

        this.creatingNewStatus = false;
        this.newStatus.status = '';
        this.toastr.success('Temperature Status created');
      },
      error: () => this.toastr.error('Failed to create status')
    });
  }
}
