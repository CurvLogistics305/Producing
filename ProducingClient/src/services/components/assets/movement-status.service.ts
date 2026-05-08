import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateMovementStatusDto } from 'src/DTOs/asset/movementStatus/createMovementStatusDto';
import { GetMovementStatusDto } from 'src/DTOs/asset/movementStatus/getMovementStatusDto';
import { UpdateMovementStatusDto } from 'src/DTOs/asset/movementStatus/updateMovementStatusDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class MovementStatusService {
  private readonly path = 'MovementStatuses';

  constructor(private apiService: ApiService) { }

  getMovementStatusById(movementStatusId: number): Observable<GetMovementStatusDto> {
    return this.apiService.get<GetMovementStatusDto>(`${this.path}/${movementStatusId}`);
  }

  getAllMovementStatuses(): Observable<GetMovementStatusDto[]> {
    return this.apiService.get<GetMovementStatusDto[]>(this.path);
  }

  createMovementStatus(movementStatus: CreateMovementStatusDto): Observable<number> {
    return this.apiService.post<number, CreateMovementStatusDto>(this.path, movementStatus);
  }

  updateMovementStatus(movementStatusId: number, movementStatus: UpdateMovementStatusDto): Observable<void> {
    return this.apiService.put<void, UpdateMovementStatusDto>(`${this.path}/${movementStatusId}`, movementStatus);
  }

  deleteMovementStatus(movementStatusId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${movementStatusId}`);
  }
}