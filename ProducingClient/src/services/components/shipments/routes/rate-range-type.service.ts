import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateRateRangeTypeDto } from 'src/DTOs/shipments/routes/rateRangeType/createRateRangeTypeDto';
import { GetRateRangeTypeDto } from 'src/DTOs/shipments/routes/rateRangeType/getRateRangeTypeDto';
import { UpdateRateRangeTypeDto } from 'src/DTOs/shipments/routes/rateRangeType/updateRateRangeTypeDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class RateRangeTypeService {
  private readonly path = 'RateRangeTypes';

  constructor(private apiService: ApiService) { }

  getRateRangeTypeById(rateRangeTypeId: number): Observable<GetRateRangeTypeDto> {
    return this.apiService.getById<GetRateRangeTypeDto>(`${this.path}`, rateRangeTypeId);
  }

  getAllRateRangeTypes(): Observable<GetRateRangeTypeDto[]> {
    return this.apiService.get<GetRateRangeTypeDto[]>(this.path);
  }

  createRateRangeType(rateRangeType: CreateRateRangeTypeDto): Observable<void> {
    return this.apiService.post<void, CreateRateRangeTypeDto>(this.path, rateRangeType);
  }

  updateRateRangeType(rateRangeTypeId: number, rateRangeType: UpdateRateRangeTypeDto): Observable<void> {
    return this.apiService.put<void, UpdateRateRangeTypeDto>(`${this.path}/${rateRangeTypeId}`, rateRangeType);
  }

  deleteRateRangeType(rateRangeTypeId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${rateRangeTypeId}`);
  }
}

