import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreatePlannedAppointmentDateDto } from 'src/DTOs/shipments/dates/plannedAppointmentDates/createPlannedAppointmentDateDto';
import { GetPlannedAppointmentDateDto } from 'src/DTOs/shipments/dates/plannedAppointmentDates/getPlannedAppointmentDateDto';
import { UpdatePlannedAppointmentDateDto } from 'src/DTOs/shipments/dates/plannedAppointmentDates/updatePlannedAppointmentDateDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class PlannedAppointmentDateService {
  private readonly path = 'PlannedAppointmentDates';

  constructor(private apiService: ApiService) { }

  getPlannedAppointmentDateById(plannedAppointmentDateId: number): Observable<GetPlannedAppointmentDateDto> {
    return this.apiService.getById<GetPlannedAppointmentDateDto>(`${this.path}`, plannedAppointmentDateId);
  }

  getAllPlannedAppointmentDates(): Observable<GetPlannedAppointmentDateDto[]> {
    return this.apiService.get<GetPlannedAppointmentDateDto[]>(this.path);
  }

  createPlannedAppointmentDate(plannedAppointmentDate: CreatePlannedAppointmentDateDto): Observable<void> {
    return this.apiService.post<void, CreatePlannedAppointmentDateDto>(this.path, plannedAppointmentDate);
  }

  updatePlannedAppointmentDate(plannedAppointmentDateId: number, plannedAppointmentDate: UpdatePlannedAppointmentDateDto): Observable<void> {
    return this.apiService.put<void, UpdatePlannedAppointmentDateDto>(`${this.path}/${plannedAppointmentDateId}`, plannedAppointmentDate);
  }

  deletePlannedAppointmentDate(plannedAppointmentDateId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${plannedAppointmentDateId}`);
  }
}
