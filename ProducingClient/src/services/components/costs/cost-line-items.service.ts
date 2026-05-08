import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateCostLineItemDto } from 'src/DTOs/payments/costs/costLineItem/createCostLineItemDto';
import { GetCostLineItemDto } from 'src/DTOs/payments/costs/costLineItem/getCostLineItemDto';
import { UpdateCostLineItemDto } from 'src/DTOs/payments/costs/costLineItem/updateCostLineItemDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class CostLineItemsService {
  private readonly path = 'CostLineItems';

  constructor(private apiService: ApiService) { }

  getCostLineItems(): Observable<GetCostLineItemDto[]> {
    return this.apiService.get<GetCostLineItemDto[]>(this.path);
  }

  getCostLineItem(id: number): Observable<GetCostLineItemDto> {
    return this.apiService.getById<GetCostLineItemDto>(this.path, id);
  }

  createCostLineItem(costLineItem: CreateCostLineItemDto): Observable<number> {
    return this.apiService.post<number, CreateCostLineItemDto>(this.path, costLineItem);
  }

  updateCostLineItem(id: number, costLineItem: UpdateCostLineItemDto): Observable<void> {
    return this.apiService.put<void, UpdateCostLineItemDto>(`${this.path}/${id}`, costLineItem);
  }

  deleteCostLineItem(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`);
  }

  getCostLineItemsByCostId(costId: number): Observable<GetCostLineItemDto[]> {
    return this.apiService.get<GetCostLineItemDto[]>(`${this.path}/by-cost/${costId}`);
  }
}
