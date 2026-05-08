import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateLastFreeDayDto } from 'src/DTOs/shipments/lastFreeDay/createLastFreeDayDto';
import { GetLastFreeDayDto } from 'src/DTOs/shipments/lastFreeDay/getLastFreeDayDto';
import { UpdateLastFreeDayDto } from 'src/DTOs/shipments/lastFreeDay/updateLastFreeDayDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class LastFreeDayService {
  private readonly path = 'LastFreeDays';

  constructor(private apiService: ApiService) { }

  getLastFreeDayById(lastFreeDayId: number): Observable<GetLastFreeDayDto> {
    return this.apiService.getById<GetLastFreeDayDto>(this.path, lastFreeDayId);
  }

  getAllLastFreeDays(): Observable<GetLastFreeDayDto[]> {
    return this.apiService.get<GetLastFreeDayDto[]>(this.path);
  }

  createLastFreeDay(lastFreeDay: CreateLastFreeDayDto): Observable<void> {
    return this.apiService.post<void, CreateLastFreeDayDto>(this.path, lastFreeDay);
  }

  updateLastFreeDay(lastFreeDayId: number, lastFreeDay: UpdateLastFreeDayDto): Observable<void> {
    return this.apiService.put<void, UpdateLastFreeDayDto>(`${this.path}/${lastFreeDayId}`, lastFreeDay);
  }

  deleteLastFreeDay(lastFreeDayId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${lastFreeDayId}`);
  }
}
