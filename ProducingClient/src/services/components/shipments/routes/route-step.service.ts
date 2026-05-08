import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateRouteStepDto } from 'src/DTOs/shipments/routes/routeStep/createRouteStepDto';
import { GetRouteStepDto } from 'src/DTOs/shipments/routes/routeStep/getRouteStepDto';
import { UpdateRouteStepDto } from 'src/DTOs/shipments/routes/routeStep/updateRouteStepDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class RouteStepService {
  private readonly path = 'RouteSteps';

  constructor(private apiService: ApiService) { }

  getRouteStepById(routeStepId: number): Observable<GetRouteStepDto> {
    return this.apiService.getById<GetRouteStepDto>(`${this.path}`, routeStepId);
  }

  getAllRouteSteps(): Observable<GetRouteStepDto[]> {
    return this.apiService.get<GetRouteStepDto[]>(this.path);
  }

  createRouteStep(routeStep: CreateRouteStepDto): Observable<void> {
    return this.apiService.post<void, CreateRouteStepDto>(this.path, routeStep);
  }

  updateRouteStep(routeStepId: number, routeStep: UpdateRouteStepDto): Observable<void> {
    return this.apiService.put<void, UpdateRouteStepDto>(`${this.path}/${routeStepId}`, routeStep);
  }

  deleteRouteStep(routeStepId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${routeStepId}`);
  }
}
