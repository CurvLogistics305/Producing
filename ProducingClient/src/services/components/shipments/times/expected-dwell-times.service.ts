import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateExpectedDwellTimeDto } from 'src/DTOs/shipments/times/expectedDwellTime/createExpectedDwellTimeDto';
import { GetExpectedDwellTimeDto } from 'src/DTOs/shipments/times/expectedDwellTime/getExpectedDwellTimeDto';
import { UpdateExpectedDwellTimeDto } from 'src/DTOs/shipments/times/expectedDwellTime/updateExpectedDwellTimeDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ExpectedDwellTimesService {
  private readonly path = 'ExpectedDwellTimes';

  constructor(private apiService: ApiService) { }

  getExpectedDwellTimeById(expectedDwellTimeId: number): Observable<GetExpectedDwellTimeDto> {
    return this.apiService.getById<GetExpectedDwellTimeDto>(`${this.path}`, expectedDwellTimeId);
  }

  getAllExpectedDwellTimes(): Observable<GetExpectedDwellTimeDto[]> {
    return this.apiService.get<GetExpectedDwellTimeDto[]>(this.path);
  }

  createExpectedDwellTime(expectedDwellTime: CreateExpectedDwellTimeDto): Observable<void> {
    return this.apiService.post<void, CreateExpectedDwellTimeDto>(this.path, expectedDwellTime);
  }

  updateExpectedDwellTime(expectedDwellTimeId: number, expectedDwellTime: UpdateExpectedDwellTimeDto): Observable<void> {
    return this.apiService.put<void, UpdateExpectedDwellTimeDto>(`${this.path}/${expectedDwellTimeId}`, expectedDwellTime);
  }

  deleteExpectedDwellTime(expectedDwellTimeId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${expectedDwellTimeId}`);
  }
}
