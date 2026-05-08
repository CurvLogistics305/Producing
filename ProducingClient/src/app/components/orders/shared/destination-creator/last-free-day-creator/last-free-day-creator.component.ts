import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { CreateLastFreeDayDto } from 'src/DTOs/shipments/lastFreeDay/createLastFreeDayDto';
import { GetLastFreeDayDto } from 'src/DTOs/shipments/lastFreeDay/getLastFreeDayDto';
import { LastFreeDayService } from 'src/services/components/shipments/last-free-day.service';

@Component({
  selector: 'app-last-free-day-creator',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './last-free-day-creator.component.html',
  styleUrl: './last-free-day-creator.component.css'
})
export class LastFreeDayCreatorComponent {
  @Output() lastFreeDayCreated = new EventEmitter<GetLastFreeDayDto>();
  @Output() cancelEvent = new EventEmitter<void>();

  newLastFreeDay: CreateLastFreeDayDto = {
    date: new Date(),
    timeZone: '',
    hasTime: false
  };

  constructor(private lastFreeDayService: LastFreeDayService, private toastr: ToastrService) { }

  createLastFreeDay(): void {
    if (!this.newLastFreeDay.date || !this.newLastFreeDay.timeZone) {
      this.toastr.warning('All fields are required.');
      return;
    }

    this.lastFreeDayService.createLastFreeDay(this.newLastFreeDay).subscribe({
      next: () => {
        this.lastFreeDayService.getAllLastFreeDays().subscribe((data) => {
          const createdDay = data[data.length - 1]; // Assume last created
          this.lastFreeDayCreated.emit(createdDay);
          this.toastr.success('Last Free Day created successfully.');
        });
      },
      error: () => this.toastr.error('Failed to create Last Free Day.')
    });
  }

  cancel(): void {
    this.cancelEvent.emit();
  }
}