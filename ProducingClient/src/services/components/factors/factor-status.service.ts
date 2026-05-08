import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateFactorStatusDto } from 'src/DTOs/factors/factorStatus/createFactorStatusDto';
import { GetFactorStatusDto } from 'src/DTOs/factors/factorStatus/getFactorStatusDto';
import { UpdateFactorStatusDto } from 'src/DTOs/factors/factorStatus/updateFactorStatusDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class FactorStatusService {
  private readonly apiUrl = 'FactorStatuses';

  constructor(private apiService: ApiService) { }

  createFactorStatus(factorStatus: CreateFactorStatusDto): Observable<number> {
    return this.apiService.post<number, CreateFactorStatusDto>(this.apiUrl, factorStatus);
  }

  getFactorStatusById(factorStatusId: number): Observable<GetFactorStatusDto> {
    return this.apiService.get<GetFactorStatusDto>(`${this.apiUrl}/${factorStatusId}`);
  }

  getAllFactorStatuses(): Observable<GetFactorStatusDto[]> {
    return this.apiService.get<GetFactorStatusDto[]>(this.apiUrl);
  }

  updateFactorStatus(factorStatusId: number, factorStatus: UpdateFactorStatusDto): Observable<void> {
    return this.apiService.put<void, UpdateFactorStatusDto>(`${this.apiUrl}/${factorStatusId}`, factorStatus);
  }

  deleteFactorStatus(factorStatusId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.apiUrl}/${factorStatusId}`);
  }
}
