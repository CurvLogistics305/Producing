import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateRateRangeDto } from 'src/DTOs/shipments/routes/rateRange/createRateRangeDto';
import { GetRateRangeDto } from 'src/DTOs/shipments/routes/rateRange/getRateRangeDto';
import { UpdateRateRangeDto } from 'src/DTOs/shipments/routes/rateRange/updateRateRangeDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class RateRangeService {
  private readonly path = 'RateRanges';

  constructor(private apiService: ApiService) { }

  getRateRangeById(rateRangeId: number): Observable<GetRateRangeDto> {
    return this.apiService.getById<GetRateRangeDto>(`${this.path}`, rateRangeId);
  }

  getAllRateRanges(): Observable<GetRateRangeDto[]> {
    return this.apiService.get<GetRateRangeDto[]>(this.path);
  }

  createRateRange(rateRange: CreateRateRangeDto): Observable<void> {
    return this.apiService.post<void, CreateRateRangeDto>(this.path, rateRange);
  }

  updateRateRange(rateRangeId: number, rateRange: UpdateRateRangeDto): Observable<void> {
    return this.apiService.put<void, UpdateRateRangeDto>(`${this.path}/${rateRangeId}`, rateRange);
  }

  deleteRateRange(rateRangeId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${rateRangeId}`);
  }
}

