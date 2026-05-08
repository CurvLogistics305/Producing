import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreatePlannedDateDto } from 'src/DTOs/shipments/dates/plannedDate/createPlannedDateDto';
import { GetPlannedDateDto } from 'src/DTOs/shipments/dates/plannedDate/getPlannedDateDto';
import { UpdatePlannedDateDto } from 'src/DTOs/shipments/dates/plannedDate/updatePlannedDateDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class PlannedDateService {
  private readonly path = 'PlannedDates';

  constructor(private apiService: ApiService) { }

  getPlannedDateById(plannedDateId: number): Observable<GetPlannedDateDto> {
    return this.apiService.getById<GetPlannedDateDto>(`${this.path}`, plannedDateId);
  }

  getAllPlannedDates(): Observable<GetPlannedDateDto[]> {
    return this.apiService.get<GetPlannedDateDto[]>(this.path);
  }

  createPlannedDate(plannedDate: CreatePlannedDateDto): Observable<void> {
    return this.apiService.post<void, CreatePlannedDateDto>(this.path, plannedDate);
  }

  updatePlannedDate(plannedDateId: number, plannedDate: UpdatePlannedDateDto): Observable<void> {
    return this.apiService.put<void, UpdatePlannedDateDto>(`${this.path}/${plannedDateId}`, plannedDate);
  }

  deletePlannedDate(plannedDateId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${plannedDateId}`);
  }
}
