import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateRoutingStatusDto } from 'src/DTOs/shipments/routes/routingStatus/createRoutingStatusDto';
import { GetRoutingStatusDto } from 'src/DTOs/shipments/routes/routingStatus/getRoutingStatusDto';
import { UpdateRoutingStatusDto } from 'src/DTOs/shipments/routes/routingStatus/updateRoutingStatusDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class RoutingStatusService {
  private readonly path = 'RoutingStatuses';

  constructor(private apiService: ApiService) { }

  getRoutingStatusById(routingStatusId: number): Observable<GetRoutingStatusDto> {
    return this.apiService.getById<GetRoutingStatusDto>(`${this.path}`, routingStatusId);
  }

  getAllRoutingStatuses(): Observable<GetRoutingStatusDto[]> {
    return this.apiService.get<GetRoutingStatusDto[]>(this.path);
  }

  createRoutingStatus(routingStatus: CreateRoutingStatusDto): Observable<void> {
    return this.apiService.post<void, CreateRoutingStatusDto>(this.path, routingStatus);
  }

  updateRoutingStatus(routingStatusId: number, routingStatus: UpdateRoutingStatusDto): Observable<void> {
    return this.apiService.put<void, UpdateRoutingStatusDto>(`${this.path}/${routingStatusId}`, routingStatus);
  }

  deleteRoutingStatus(routingStatusId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${routingStatusId}`);
  }
}

