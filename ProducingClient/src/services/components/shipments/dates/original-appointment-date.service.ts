import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateOriginalAppointmentDateDto } from 'src/DTOs/shipments/dates/originalAppointmentDates/createOriginalAppointmentDate';
import { GetOriginalAppointmentDateDto } from 'src/DTOs/shipments/dates/originalAppointmentDates/getOriginalAppointmentDate';
import { UpdateOriginalAppointmentDateDto } from 'src/DTOs/shipments/dates/originalAppointmentDates/updateOriginalAppointmentDate';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class OriginalAppointmentDateService {
  private readonly path = 'OriginalAppointmentDates';

  constructor(private apiService: ApiService) { }

  getOriginalAppointmentDateById(originalAppointmentDateId: number): Observable<GetOriginalAppointmentDateDto> {
    return this.apiService.getById<GetOriginalAppointmentDateDto>(`${this.path}`, originalAppointmentDateId);
  }

  getAllOriginalAppointmentDates(): Observable<GetOriginalAppointmentDateDto[]> {
    return this.apiService.get<GetOriginalAppointmentDateDto[]>(this.path);
  }

  createOriginalAppointmentDate(originalAppointmentDate: CreateOriginalAppointmentDateDto): Observable<void> {
    return this.apiService.post<void, CreateOriginalAppointmentDateDto>(this.path, originalAppointmentDate);
  }

  updateOriginalAppointmentDate(originalAppointmentDateId: number, originalAppointmentDate: UpdateOriginalAppointmentDateDto): Observable<void> {
    return this.apiService.put<void, UpdateOriginalAppointmentDateDto>(`${this.path}/${originalAppointmentDateId}`, originalAppointmentDate);
  }

  deleteOriginalAppointmentDate(originalAppointmentDateId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${originalAppointmentDateId}`);
  }
}
