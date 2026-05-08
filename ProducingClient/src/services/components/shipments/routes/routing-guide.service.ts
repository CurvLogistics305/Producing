import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateRoutingGuideDto } from 'src/DTOs/shipments/routes/routingGuide/createRoutingGuideDto';
import { GetRoutingGuideDto } from 'src/DTOs/shipments/routes/routingGuide/getRoutingGuideDto';
import { UpdateRoutingGuideDto } from 'src/DTOs/shipments/routes/routingGuide/updateRoutingGuideDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class RoutingGuideService {
  private readonly path = 'RoutingGuides';

  constructor(private apiService: ApiService) { }

  getRoutingGuideById(routingGuideId: number): Observable<GetRoutingGuideDto> {
    return this.apiService.getById<GetRoutingGuideDto>(`${this.path}`, routingGuideId);
  }

  getAllRoutingGuides(): Observable<GetRoutingGuideDto[]> {
    return this.apiService.get<GetRoutingGuideDto[]>(this.path);
  }

  createRoutingGuide(routingGuide: CreateRoutingGuideDto): Observable<void> {
    return this.apiService.post<void, CreateRoutingGuideDto>(this.path, routingGuide);
  }

  updateRoutingGuide(routingGuideId: number, routingGuide: UpdateRoutingGuideDto): Observable<void> {
    return this.apiService.put<void, UpdateRoutingGuideDto>(`${this.path}/${routingGuideId}`, routingGuide);
  }

  deleteRoutingGuide(routingGuideId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${routingGuideId}`);
  }
}

