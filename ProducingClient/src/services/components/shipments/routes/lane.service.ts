import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateLaneDto } from 'src/DTOs/shipments/routes/lane/createLaneDto';
import { GetLaneDto } from 'src/DTOs/shipments/routes/lane/getLaneDto';
import { UpdateLaneDto } from 'src/DTOs/shipments/routes/lane/updateLaneDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class LaneService {
  private readonly path = 'Lanes';

  constructor(private apiService: ApiService) { }

  getLaneById(laneId: number): Observable<GetLaneDto> {
    return this.apiService.getById<GetLaneDto>(this.path, laneId);
  }

  getAllLanes(): Observable<GetLaneDto[]> {
    return this.apiService.get<GetLaneDto[]>(this.path);
  }

  createLane(lane: CreateLaneDto): Observable<GetLaneDto> {
    return this.apiService.post<GetLaneDto, CreateLaneDto>(this.path, lane);
  }

  updateLane(laneId: number, lane: UpdateLaneDto): Observable<void> {
    return this.apiService.put<void, UpdateLaneDto>(`${this.path}/${laneId}`, lane);
  }

  deleteLane(laneId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${laneId}`);
  }
}

