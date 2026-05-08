import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateThresholdDto } from 'src/DTOs/shipments/thresholds/createThresholdDto';
import { GetThresholdDto } from 'src/DTOs/shipments/thresholds/getThresholdDto';
import { UpdateThresholdDto } from 'src/DTOs/shipments/thresholds/updateThresholdDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ThresholdsService {
  private readonly path = 'Thresholds';

  constructor(private apiService: ApiService) { }

  getThresholdById(thresholdId: number): Observable<GetThresholdDto> {
    return this.apiService.getById<GetThresholdDto>(`${this.path}`, thresholdId);
  }

  getAllThresholds(): Observable<GetThresholdDto[]> {
    return this.apiService.get<GetThresholdDto[]>(this.path);
  }

  createThreshold(threshold: CreateThresholdDto): Observable<void> {
    return this.apiService.post<void, CreateThresholdDto>(this.path, threshold);
  }

  updateThreshold(thresholdId: number, threshold: UpdateThresholdDto): Observable<void> {
    return this.apiService.put<void, UpdateThresholdDto>(`${this.path}/${thresholdId}`, threshold);
  }

  deleteThreshold(thresholdId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${thresholdId}`);
  }
}
