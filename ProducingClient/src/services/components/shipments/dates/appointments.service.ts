import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateAppointmentDto } from 'src/DTOs/shipments/dates/appointments/createAppointmentDto';
import { GetAppointmentDto } from 'src/DTOs/shipments/dates/appointments/getAppointmentDto';
import { UpdateAppointmentDto } from 'src/DTOs/shipments/dates/appointments/updateAppointmentDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class AppointmentsService {
  private readonly path = 'Appointments';

  constructor(private apiService: ApiService) { }

  getAppointmentById(appointmentId: number): Observable<GetAppointmentDto> {
    return this.apiService.getById<GetAppointmentDto>(`${this.path}`, appointmentId);
  }

  getAllAppointments(): Observable<GetAppointmentDto[]> {
    return this.apiService.get<GetAppointmentDto[]>(this.path);
  }

  createAppointment(appointment: CreateAppointmentDto): Observable<GetAppointmentDto> {
    return this.apiService.post<GetAppointmentDto, CreateAppointmentDto>(this.path, appointment);
  }

  updateAppointment(appointmentId: number, appointment: UpdateAppointmentDto): Observable<void> {
    return this.apiService.put<void, UpdateAppointmentDto>(`${this.path}/${appointmentId}`, appointment);
  }

  deleteAppointment(appointmentId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${appointmentId}`);
  }
}
