import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateReminderDto } from 'src/DTOs/tasks/reminder/createReminderDto';
import { GetReminderDto } from 'src/DTOs/tasks/reminder/getReminderDto';
import { UpdateReminderDto } from 'src/DTOs/tasks/reminder/updateReminderDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ReminderService {
  private readonly path = 'Reminders';

  constructor(private apiService: ApiService) { }

  getReminderById(reminderId: number): Observable<GetReminderDto> {
    return this.apiService.getById<GetReminderDto>(this.path, reminderId);
  }

  getAllReminders(): Observable<GetReminderDto[]> {
    return this.apiService.get<GetReminderDto[]>(this.path);
  }

  createReminder(reminder: CreateReminderDto): Observable<void> {
    return this.apiService.post<void, CreateReminderDto>(this.path, reminder);
  }

  updateReminder(reminderId: number, reminder: UpdateReminderDto): Observable<void> {
    return this.apiService.put<void, UpdateReminderDto>(`${this.path}/${reminderId}`, reminder);
  }

  deleteReminder(reminderId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${reminderId}`);
  }
}