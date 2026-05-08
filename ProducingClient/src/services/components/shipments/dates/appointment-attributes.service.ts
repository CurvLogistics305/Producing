import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateAppointmentAttributeDto } from 'src/DTOs/shipments/dates/appointmentAttributes/createAppointmentAttributeDto';
import { GetAppointmentAttributeDto } from 'src/DTOs/shipments/dates/appointmentAttributes/getAppointmentAttributeDto';
import { UpdateAppointmentAttributeDto } from 'src/DTOs/shipments/dates/appointmentAttributes/updateAppointmentAttributeDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class AppointmentAttributesService {
  private readonly path = 'AppointmentAttributes';

  constructor(private apiService: ApiService) { }

  getAppointmentAttributeById(appointmentAttributeId: number): Observable<GetAppointmentAttributeDto> {
    return this.apiService.getById<GetAppointmentAttributeDto>(`${this.path}`, appointmentAttributeId);
  }

  getAllAppointmentAttributes(): Observable<GetAppointmentAttributeDto[]> {
    return this.apiService.get<GetAppointmentAttributeDto[]>(this.path);
  }

  createAppointmentAttribute(appointmentAttribute: CreateAppointmentAttributeDto): Observable<GetAppointmentAttributeDto> {
    return this.apiService.post<GetAppointmentAttributeDto, CreateAppointmentAttributeDto>(this.path, appointmentAttribute);
  }

  updateAppointmentAttribute(appointmentAttributeId: number, appointmentAttribute: UpdateAppointmentAttributeDto): Observable<void> {
    return this.apiService.put<void, UpdateAppointmentAttributeDto>(`${this.path}/${appointmentAttributeId}`, appointmentAttribute);
  }

  deleteAppointmentAttribute(appointmentAttributeId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${appointmentAttributeId}`);
  }
}
