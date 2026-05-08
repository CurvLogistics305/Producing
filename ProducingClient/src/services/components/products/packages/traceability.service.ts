import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateTraceabilityDto } from 'src/DTOs/products/packages/traceability/createTraceabilityDto';
import { GetTraceabilityDto } from 'src/DTOs/products/packages/traceability/getTraceabilityDto';
import { UpdateTraceabilityDto } from 'src/DTOs/products/packages/traceability/updateTraceabilityDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class TraceabilityService {
  private readonly path = 'Traceabilities';

  constructor(private apiService: ApiService) { }

  getTraceabilityById(traceabilityId: number): Observable<GetTraceabilityDto> {
    return this.apiService.getById<GetTraceabilityDto>(this.path, traceabilityId);
  }

  getAllTraceabilities(): Observable<GetTraceabilityDto[]> {
    return this.apiService.get<GetTraceabilityDto[]>(this.path);
  }

  createTraceability(traceability: CreateTraceabilityDto): Observable<GetTraceabilityDto> {
    return this.apiService.post<GetTraceabilityDto, CreateTraceabilityDto>(this.path, traceability);
  }

  updateTraceability(traceabilityId: number, traceability: UpdateTraceabilityDto): Observable<void> {
    return this.apiService.put<void, UpdateTraceabilityDto>(`${this.path}/${traceabilityId}`, traceability);
  }

  deleteTraceability(traceabilityId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${traceabilityId}`);
  }
}
