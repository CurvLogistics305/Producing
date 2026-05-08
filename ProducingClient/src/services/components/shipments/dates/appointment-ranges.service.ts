import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateAppointmentRangeDto } from 'src/DTOs/shipments/dates/appointmentRanges/createAppointmentRangeDto';
import { GetAppointmentRangeDto } from 'src/DTOs/shipments/dates/appointmentRanges/getAppointmentRangeDto';
import { UpdateAppointmentRangeDto } from 'src/DTOs/shipments/dates/appointmentRanges/updateAppointmentRangeDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class AppointmentRangesService {

  private readonly path = 'AppointmentRanges';

  constructor(private apiService: ApiService) { }

  getAppointmentRangeById(appointmentRangeId: number): Observable<GetAppointmentRangeDto> {
    return this.apiService.getById<GetAppointmentRangeDto>(`${this.path}`, appointmentRangeId);
  }

  getAllAppointmentRanges(): Observable<GetAppointmentRangeDto[]> {
    return this.apiService.get<GetAppointmentRangeDto[]>(this.path);
  }

  createAppointmentRange(appointmentRange: CreateAppointmentRangeDto): Observable<void> {
    return this.apiService.post<void, CreateAppointmentRangeDto>(this.path, appointmentRange);
  }

  updateAppointmentRange(appointmentRangeId: number, appointmentRange: UpdateAppointmentRangeDto): Observable<void> {
    return this.apiService.put<void, UpdateAppointmentRangeDto>(`${this.path}/${appointmentRangeId}`, appointmentRange);
  }

  deleteAppointmentRange(appointmentRangeId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${appointmentRangeId}`);
  }
}
