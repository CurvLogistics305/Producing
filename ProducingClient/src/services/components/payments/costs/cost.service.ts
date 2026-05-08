import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateCostDto } from 'src/DTOs/payments/costs/createCostDto';
import { GetCostDto } from 'src/DTOs/payments/costs/getCostDto';
import { UpdateCostDto } from 'src/DTOs/payments/costs/updateCostDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class CostService {
  private readonly path = 'Costs';

  constructor(private apiService: ApiService) { }

  getCostById(costId: number): Observable<GetCostDto> {
    return this.apiService.getById<GetCostDto>(this.path, costId);
  }

  getAllCosts(): Observable<GetCostDto[]> {
    return this.apiService.get<GetCostDto[]>(this.path);
  }

  createCost(cost: CreateCostDto): Observable<number> {
    return this.apiService.post<number, CreateCostDto>(this.path, cost);
  }

  updateCost(costId: number, cost: UpdateCostDto): Observable<void> {
    return this.apiService.put<void, UpdateCostDto>(`${this.path}/${costId}`, cost);
  }

  deleteCost(costId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${costId}`);
  }
}
