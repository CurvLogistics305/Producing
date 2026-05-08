import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateDirectionDto } from 'src/DTOs/orders/directions/createDirectionDto';
import { GetDirectionDto } from 'src/DTOs/orders/directions/getDirectionDto';
import { UpdateDirectionDto } from 'src/DTOs/orders/directions/updateDirectionDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class DirectionService {
  private readonly path = 'Directions';

  constructor(private apiService: ApiService) { }

  getDirectionById(directionId: number): Observable<GetDirectionDto> {
    return this.apiService.getById<GetDirectionDto>(this.path, directionId);
  }

  getAllDirections(): Observable<GetDirectionDto[]> {
    return this.apiService.get<GetDirectionDto[]>(this.path);
  }

  createDirection(direction: CreateDirectionDto): Observable<number> {
    return this.apiService.post<number, CreateDirectionDto>(this.path, direction);
  }

  updateDirection(directionId: number, direction: UpdateDirectionDto): Observable<void> {
    return this.apiService.put<void, UpdateDirectionDto>(`${this.path}/${directionId}`, direction);
  }

  deleteDirection(directionId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${directionId}`);
  }
}
