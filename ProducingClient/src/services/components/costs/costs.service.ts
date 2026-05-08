import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateCostDto } from 'src/DTOs/payments/costs/createCostDto';
import { GetCostDto } from 'src/DTOs/payments/costs/getCostDto';
import { UpdateCostDto } from 'src/DTOs/payments/costs/updateCostDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class CostsService {
  private readonly path = 'Costs';

  constructor(private apiService: ApiService) { }

  getCosts(): Observable<GetCostDto[]> {
    return this.apiService.get<GetCostDto[]>(this.path);
  }

  getCost(id: number): Observable<GetCostDto> {
    return this.apiService.getById<GetCostDto>(this.path, id);
  }

  createCost(cost: CreateCostDto): Observable<GetCostDto> {
    return this.apiService.post<GetCostDto, CreateCostDto>(this.path, cost);
  }

  updateCost(id: number, cost: UpdateCostDto): Observable<void> {
    return this.apiService.put<void, UpdateCostDto>(`${this.path}/${id}`, cost);
  }

  deleteCost(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`);
  }
}
