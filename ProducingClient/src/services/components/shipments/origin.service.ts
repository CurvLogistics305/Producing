import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateOriginDto } from 'src/DTOs/shipments/origin/createOriginDto';
import { GetOriginDto } from 'src/DTOs/shipments/origin/getOriginDto';
import { UpdateOriginDto } from 'src/DTOs/shipments/origin/updateOriginDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class OriginService {
  private readonly path = 'Origins';

  constructor(private apiService: ApiService) { }

  getOriginById(originId: number): Observable<GetOriginDto> {
    return this.apiService.getById<GetOriginDto>(`${this.path}`, originId);
  }

  getAllOrigins(): Observable<GetOriginDto[]> {
    return this.apiService.get<GetOriginDto[]>(this.path);
  }

  createOrigin(origin: CreateOriginDto): Observable<number> {
    return this.apiService.post<number, CreateOriginDto>(this.path, origin);
  }

  updateOrigin(originId: number, origin: UpdateOriginDto): Observable<void> {
    return this.apiService.put<void, UpdateOriginDto>(`${this.path}/${originId}`, origin);
  }

  deleteOrigin(originId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${originId}`);
  }
}
