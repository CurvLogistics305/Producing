import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateTotalSegmentValueDto } from 'src/DTOs/shipments/totalSegmentValue/createTotalSegmentValueDto';
import { GetTotalSegmentValueDto } from 'src/DTOs/shipments/totalSegmentValue/getTotalSegmentValueDto';
import { UpdateTotalSegmentValueDto } from 'src/DTOs/shipments/totalSegmentValue/updateTotalSegmentValueDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class TotalSegmentValueService {
  private readonly path = 'TotalSegmentValues';

  constructor(private apiService: ApiService) { }

  getTotalSegmentValueById(totalSegmentValueId: number): Observable<GetTotalSegmentValueDto> {
    return this.apiService.getById<GetTotalSegmentValueDto>(`${this.path}`, totalSegmentValueId);
  }

  getAllTotalSegmentValues(): Observable<GetTotalSegmentValueDto[]> {
    return this.apiService.get<GetTotalSegmentValueDto[]>(this.path);
  }

  createTotalSegmentValue(totalSegmentValue: CreateTotalSegmentValueDto): Observable<void> {
    return this.apiService.post<void, CreateTotalSegmentValueDto>(this.path, totalSegmentValue);
  }

  updateTotalSegmentValue(totalSegmentValueId: number, totalSegmentValue: UpdateTotalSegmentValueDto): Observable<void> {
    return this.apiService.put<void, UpdateTotalSegmentValueDto>(`${this.path}/${totalSegmentValueId}`, totalSegmentValue);
  }

  deleteTotalSegmentValue(totalSegmentValueId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${totalSegmentValueId}`);
  }
}
