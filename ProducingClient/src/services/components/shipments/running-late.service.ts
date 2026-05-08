import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateRunningLateDto } from 'src/DTOs/shipments/runningLate/createRunningLateDto';
import { GetRunningLateDto } from 'src/DTOs/shipments/runningLate/getRunningLateDto';
import { UpdateRunningLateDto } from 'src/DTOs/shipments/runningLate/updateRunningLateDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class RunningLateService {
  private readonly path = 'RunningLates';

  constructor(private apiService: ApiService) { }

  getRunningLateById(runningLateId: number): Observable<GetRunningLateDto> {
    return this.apiService.getById<GetRunningLateDto>(`${this.path}`, runningLateId);
  }

  getAllRunningLates(): Observable<GetRunningLateDto[]> {
    return this.apiService.get<GetRunningLateDto[]>(this.path);
  }

  createRunningLate(runningLate: CreateRunningLateDto): Observable<void> {
    return this.apiService.post<void, CreateRunningLateDto>(this.path, runningLate);
  }

  updateRunningLate(runningLateId: number, runningLate: UpdateRunningLateDto): Observable<void> {
    return this.apiService.put<void, UpdateRunningLateDto>(`${this.path}/${runningLateId}`, runningLate);
  }

  deleteRunningLate(runningLateId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${runningLateId}`);
  }
}
