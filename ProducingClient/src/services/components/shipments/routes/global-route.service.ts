import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateGlobalRouteDto } from 'src/DTOs/shipments/routes/globalRoute/createGlobalRouteDto';
import { GetGlobalRouteDto } from 'src/DTOs/shipments/routes/globalRoute/getGlobalRouteDto';
import { UpdateGlobalRouteDto } from 'src/DTOs/shipments/routes/globalRoute/updateGlobalRouteDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class GlobalRouteService {
  private readonly path = 'GlobalRoutes';

  constructor(private apiService: ApiService) { }

  getGlobalRouteById(globalRouteId: number): Observable<GetGlobalRouteDto> {
    return this.apiService.getById<GetGlobalRouteDto>(`${this.path}`, globalRouteId);
  }

  getAllGlobalRoutes(): Observable<GetGlobalRouteDto[]> {
    return this.apiService.get<GetGlobalRouteDto[]>(this.path);
  }

  createGlobalRoute(globalRoute: CreateGlobalRouteDto): Observable<void> {
    return this.apiService.post<void, CreateGlobalRouteDto>(this.path, globalRoute);
  }

  updateGlobalRoute(globalRouteId: number, globalRoute: UpdateGlobalRouteDto): Observable<void> {
    return this.apiService.put<void, UpdateGlobalRouteDto>(`${this.path}/${globalRouteId}`, globalRoute);
  }

  deleteGlobalRoute(globalRouteId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${globalRouteId}`);
  }
}
