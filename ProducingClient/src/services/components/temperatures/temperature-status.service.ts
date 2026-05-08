import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateTemperatureStatusDto } from 'src/DTOs/temperatures/temperatureStatus/createTemperatureStatusDto';
import { GetTemperatureStatusDto } from 'src/DTOs/temperatures/temperatureStatus/getTemperatureStatusDto';
import { UpdateTemperatureStatusDto } from 'src/DTOs/temperatures/temperatureStatus/updateTemperatureStatusDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class TemperatureStatusService {
  private readonly path = 'TemperatureStatuses';

  constructor(private apiService: ApiService) { }

  getTemperatureStatusById(temperatureStatusId: number): Observable<GetTemperatureStatusDto> {
    return this.apiService.getById<GetTemperatureStatusDto>(this.path, temperatureStatusId);
  }

  getAllTemperatureStatuses(): Observable<GetTemperatureStatusDto[]> {
    return this.apiService.get<GetTemperatureStatusDto[]>(this.path);
  }

  createTemperatureStatus(temperatureStatus: CreateTemperatureStatusDto): Observable<number> {
    return this.apiService.post<number, CreateTemperatureStatusDto>(this.path, temperatureStatus);
  }

  updateTemperatureStatus(temperatureStatusId: number, temperatureStatus: UpdateTemperatureStatusDto): Observable<void> {
    return this.apiService.put<void, UpdateTemperatureStatusDto>(`${this.path}/${temperatureStatusId}`, temperatureStatus);
  }

  deleteTemperatureStatus(temperatureStatusId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${temperatureStatusId}`);
  }
}