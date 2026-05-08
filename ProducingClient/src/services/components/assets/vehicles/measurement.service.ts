import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateMeasurementDto } from 'src/DTOs/asset/vehicles/measurement/createMeasurementDto';
import { GetMeasurementDto } from 'src/DTOs/asset/vehicles/measurement/getMeasurementDto';
import { UpdateMeasurementDto } from 'src/DTOs/asset/vehicles/measurement/updateMeasurementDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class MeasurementService {
  private readonly path = 'Measurements';

  constructor(private apiService: ApiService) { }

  getAllMeasurements(): Observable<GetMeasurementDto[]> {
    return this.apiService.get<GetMeasurementDto[]>(this.path);
  }

  getMeasurementById(measurementId: number): Observable<GetMeasurementDto> {
    return this.apiService.get<GetMeasurementDto>(`${this.path}/${measurementId}`);
  }

  createMeasurement(measurement: CreateMeasurementDto): Observable<number> {
    return this.apiService.post<number, CreateMeasurementDto>(this.path, measurement);
  }

  updateMeasurement(measurementId: number, measurement: UpdateMeasurementDto): Observable<void> {
    return this.apiService.put<void, UpdateMeasurementDto>(`${this.path}/${measurementId}`, measurement);
  }

  deleteMeasurement(measurementId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${measurementId}`);
  }
}
