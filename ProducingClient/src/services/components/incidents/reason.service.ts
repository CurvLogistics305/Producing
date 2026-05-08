import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateReasonDto } from 'src/DTOs/incidents/reason/createReasonDto';
import { GetReasonDto } from 'src/DTOs/incidents/reason/getReasonDto';
import { UpdateReasonDto } from 'src/DTOs/incidents/reason/updateReasonDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ReasonService {
  private readonly path = 'Reasons';

  constructor(private apiService: ApiService) { }

  getReasonById(reasonId: number): Observable<GetReasonDto> {
    return this.apiService.getById<GetReasonDto>(this.path, reasonId);
  }

  getAllReasons(): Observable<GetReasonDto[]> {
    return this.apiService.get<GetReasonDto[]>(this.path);
  }

  createReason(reason: CreateReasonDto): Observable<void> {
    return this.apiService.post<void, CreateReasonDto>(this.path, reason);
  }

  updateReason(reasonId: number, reason: UpdateReasonDto): Observable<void> {
    return this.apiService.put<void, UpdateReasonDto>(`${this.path}/${reasonId}`, reason);
  }

  deleteReason(reasonId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${reasonId}`);
  }
}