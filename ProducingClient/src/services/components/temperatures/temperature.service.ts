import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateTemperatureDto } from 'src/DTOs/temperatures/createTemperatureDto';
import { GetTemperatureDto } from 'src/DTOs/temperatures/getTemperatureDto';
import { UpdateTemperatureDto } from 'src/DTOs/temperatures/updateTemperatureDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class TemperatureService {
  private readonly path = 'Temperatures';

  constructor(private apiService: ApiService) { }

  getTemperatureById(temperatureId: number): Observable<GetTemperatureDto> {
    return this.apiService.getById<GetTemperatureDto>(this.path, temperatureId);
  }

  getAllTemperatures(): Observable<GetTemperatureDto[]> {
    return this.apiService.get<GetTemperatureDto[]>(this.path);
  }

  createTemperature(temperature: CreateTemperatureDto): Observable<GetTemperatureDto> {
    return this.apiService.post<GetTemperatureDto, CreateTemperatureDto>(this.path, temperature);
  }

  updateTemperature(temperatureId: number, temperature: UpdateTemperatureDto): Observable<void> {
    return this.apiService.put<void, UpdateTemperatureDto>(`${this.path}/${temperatureId}`, temperature);
  }

  deleteTemperature(temperatureId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${temperatureId}`);
  }
}