import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateLateThresholdDto } from 'src/DTOs/shipments/thresholds/lateThresholds/createLateThresholdDto';
import { GetLateThresholdDto } from 'src/DTOs/shipments/thresholds/lateThresholds/getLateThreholdDto';
import { UpdateLateThresholdDto } from 'src/DTOs/shipments/thresholds/lateThresholds/updateLateThresholdDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class LateThresholdsService {
  private readonly path = 'LateThresholds';

  constructor(private apiService: ApiService) { }

  getLateThresholdById(lateThresholdId: number): Observable<GetLateThresholdDto> {
    return this.apiService.getById<GetLateThresholdDto>(`${this.path}`, lateThresholdId);
  }

  getAllLateThresholds(): Observable<GetLateThresholdDto[]> {
    return this.apiService.get<GetLateThresholdDto[]>(this.path);
  }

  createLateThreshold(lateThreshold: CreateLateThresholdDto): Observable<void> {
    return this.apiService.post<void, CreateLateThresholdDto>(this.path, lateThreshold);
  }

  updateLateThreshold(lateThresholdId: number, lateThreshold: UpdateLateThresholdDto): Observable<void> {
    return this.apiService.put<void, UpdateLateThresholdDto>(`${this.path}/${lateThresholdId}`, lateThreshold);
  }

  deleteLateThreshold(lateThresholdId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${lateThresholdId}`);
  }
}
