import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateLayoverTimeDto } from 'src/DTOs/shipments/times/layoverTime/createLayoverTimeDto';
import { GetLayoverTimeDto } from 'src/DTOs/shipments/times/layoverTime/getLayoverTimeDto';
import { UpdateLayoverTimeDto } from 'src/DTOs/shipments/times/layoverTime/updateLayoverTimeDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class LayoverTimesService {
  private readonly path = 'LayoverTimes';

  constructor(private apiService: ApiService) { }

  getLayoverTimeById(layoverTimeId: number): Observable<GetLayoverTimeDto> {
    return this.apiService.getById<GetLayoverTimeDto>(`${this.path}`, layoverTimeId);
  }

  getAllLayoverTimes(): Observable<GetLayoverTimeDto[]> {
    return this.apiService.get<GetLayoverTimeDto[]>(this.path);
  }

  createLayoverTime(layoverTime: CreateLayoverTimeDto): Observable<void> {
    return this.apiService.post<void, CreateLayoverTimeDto>(this.path, layoverTime);
  }

  updateLayoverTime(layoverTimeId: number, layoverTime: UpdateLayoverTimeDto): Observable<void> {
    return this.apiService.put<void, UpdateLayoverTimeDto>(`${this.path}/${layoverTimeId}`, layoverTime);
  }

  deleteLayoverTime(layoverTimeId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${layoverTimeId}`);
  }
}
