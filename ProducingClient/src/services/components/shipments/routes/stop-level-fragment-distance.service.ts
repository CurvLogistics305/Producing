import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateStopLevelFragmentDistanceDto } from 'src/DTOs/shipments/routes/stopLevelFragmentDistance/createStopLevelFragmentDistanceDto';
import { GetStopLevelFragmentDistanceDto } from 'src/DTOs/shipments/routes/stopLevelFragmentDistance/getStopLevelFragmentDistanceDto';
import { UpdateStopLevelFragmentDistanceDto } from 'src/DTOs/shipments/routes/stopLevelFragmentDistance/updateStopLevelFragmentDistanceDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class StopLevelFragmentDistanceService {
  private readonly path = 'StopLevelFragmentDistances';

  constructor(private apiService: ApiService) { }

  getStopLevelFragmentDistanceById(stopLevelFragmentDistanceId: number): Observable<GetStopLevelFragmentDistanceDto> {
    return this.apiService.getById<GetStopLevelFragmentDistanceDto>(`${this.path}`, stopLevelFragmentDistanceId);
  }

  getAllStopLevelFragmentDistances(): Observable<GetStopLevelFragmentDistanceDto[]> {
    return this.apiService.get<GetStopLevelFragmentDistanceDto[]>(this.path);
  }

  createStopLevelFragmentDistance(stopLevelFragmentDistance: CreateStopLevelFragmentDistanceDto): Observable<void> {
    return this.apiService.post<void, CreateStopLevelFragmentDistanceDto>(this.path, stopLevelFragmentDistance);
  }

  updateStopLevelFragmentDistance(stopLevelFragmentDistanceId: number, stopLevelFragmentDistance: UpdateStopLevelFragmentDistanceDto): Observable<void> {
    return this.apiService.put<void, UpdateStopLevelFragmentDistanceDto>(`${this.path}/${stopLevelFragmentDistanceId}`, stopLevelFragmentDistance);
  }

  deleteStopLevelFragmentDistance(stopLevelFragmentDistanceId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${stopLevelFragmentDistanceId}`);
  }
}
