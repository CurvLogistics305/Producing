import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateRouteDto } from 'src/DTOs/shipments/routes/createRouteDto';
import { GetRouteDto } from 'src/DTOs/shipments/routes/getRouteDto';
import { UpdateRouteDto } from 'src/DTOs/shipments/routes/updateRouteDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class RouteService {
  private readonly path = 'Routes';

  constructor(private apiService: ApiService) { }

  getRouteById(routeId: number): Observable<GetRouteDto> {
    return this.apiService.getById<GetRouteDto>(`${this.path}`, routeId);
  }

  getAllRoutes(): Observable<GetRouteDto[]> {
    return this.apiService.get<GetRouteDto[]>(this.path);
  }

  createRoute(route: CreateRouteDto): Observable<void> {
    return this.apiService.post<void, CreateRouteDto>(this.path, route);
  }

  updateRoute(routeId: number, route: UpdateRouteDto): Observable<void> {
    return this.apiService.put<void, UpdateRouteDto>(`${this.path}/${routeId}`, route);
  }

  deleteRoute(routeId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${routeId}`);
  }
}
