import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateRejectionReasonDto } from 'src/DTOs/offers/rejection/rejectionReason/createRejectionReasonDto';
import { GetRejectionReasonDto } from 'src/DTOs/offers/rejection/rejectionReason/getRejectionReasonDto';
import { UpdateRejectionReasonDto } from 'src/DTOs/offers/rejection/rejectionReason/updateRejectionReasonDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class RejectionReasonService {
  private readonly path = 'RejectionReasons';

  constructor(private apiService: ApiService) { }

  getAllRejectionReasons(): Observable<GetRejectionReasonDto[]> {
    return this.apiService.get<GetRejectionReasonDto[]>(this.path);
  }

  getRejectionReasonById(id: number): Observable<GetRejectionReasonDto> {
    return this.apiService.getById<GetRejectionReasonDto>(this.path, id);
  }

  createRejectionReason(rejectionReason: CreateRejectionReasonDto): Observable<void> {
    return this.apiService.post<void, CreateRejectionReasonDto>(this.path, rejectionReason);
  }

  updateRejectionReason(id: number, rejectionReason: UpdateRejectionReasonDto): Observable<void> {
    return this.apiService.put<void, UpdateRejectionReasonDto>(`${this.path}/${id}`, rejectionReason);
  }

  deleteRejectionReason(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`);
  }
}