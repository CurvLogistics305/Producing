import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateRejectionDto } from 'src/DTOs/offers/rejection/createRejectionDto';
import { GetRejectionDto } from 'src/DTOs/offers/rejection/getRejectionDto';
import { UpdateRejectionDto } from 'src/DTOs/offers/rejection/updateRejectionDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class RejectionService {
  private readonly path = 'Rejections';

  constructor(private apiService: ApiService) { }

  getAllRejections(): Observable<GetRejectionDto[]> {
    return this.apiService.get<GetRejectionDto[]>(this.path);
  }

  getRejectionById(id: number): Observable<GetRejectionDto> {
    return this.apiService.getById<GetRejectionDto>(this.path, id);
  }

  createRejection(rejection: CreateRejectionDto): Observable<void> {
    return this.apiService.post<void, CreateRejectionDto>(this.path, rejection);
  }

  updateRejection(id: number, rejection: UpdateRejectionDto): Observable<void> {
    return this.apiService.put<void, UpdateRejectionDto>(`${this.path}/${id}`, rejection);
  }

  deleteRejection(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`);
  }
}