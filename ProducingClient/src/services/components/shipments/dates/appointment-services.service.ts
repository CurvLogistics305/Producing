import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateAppointmentServiceDto } from 'src/DTOs/shipments/dates/appointmentServices/createAppointmentServiceDto';
import { GetAppointmentServiceDto } from 'src/DTOs/shipments/dates/appointmentServices/getAppointmentServiceDto';
import { UpdateAppointmentServiceDto } from 'src/DTOs/shipments/dates/appointmentServices/updateAppointmentServiceDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class AppointmentServicesService {

  private readonly path = 'AppointmentServices';

  constructor(private apiService: ApiService) { }

  getAppointmentServiceById(appointmentServiceId: number): Observable<GetAppointmentServiceDto> {
    return this.apiService.getById<GetAppointmentServiceDto>(`${this.path}`, appointmentServiceId);
  }

  getAllAppointmentServices(): Observable<GetAppointmentServiceDto[]> {
    return this.apiService.get<GetAppointmentServiceDto[]>(this.path);
  }

  createAppointmentService(appointmentService: CreateAppointmentServiceDto): Observable<void> {
    return this.apiService.post<void, CreateAppointmentServiceDto>(this.path, appointmentService);
  }

  updateAppointmentService(appointmentServiceId: number, appointmentService: UpdateAppointmentServiceDto): Observable<void> {
    return this.apiService.put<void, UpdateAppointmentServiceDto>(`${this.path}/${appointmentServiceId}`, appointmentService);
  }

  deleteAppointmentService(appointmentServiceId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${appointmentServiceId}`);
  }
}
