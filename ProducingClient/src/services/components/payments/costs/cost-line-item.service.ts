import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateCostLineItemDto } from 'src/DTOs/payments/costs/costLineItem/createCostLineItemDto';
import { GetCostLineItemDto } from 'src/DTOs/payments/costs/costLineItem/getCostLineItemDto';
import { UpdateCostLineItemDto } from 'src/DTOs/payments/costs/costLineItem/updateCostLineItemDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class CostLineItemService {
  private readonly path = 'CostLineItems';

  constructor(private apiService: ApiService) { }

  getCostLineItemById(costLineItemId: number): Observable<GetCostLineItemDto> {
    return this.apiService.getById<GetCostLineItemDto>(this.path, costLineItemId);
  }

  getAllCostLineItems(): Observable<GetCostLineItemDto[]> {
    return this.apiService.get<GetCostLineItemDto[]>(this.path);
  }

  createCostLineItem(costLineItem: CreateCostLineItemDto): Observable<void> {
    return this.apiService.post<void, CreateCostLineItemDto>(this.path, costLineItem);
  }

  updateCostLineItem(costLineItemId: number, costLineItem: UpdateCostLineItemDto): Observable<void> {
    return this.apiService.put<void, UpdateCostLineItemDto>(`${this.path}/${costLineItemId}`, costLineItem);
  }

  deleteCostLineItem(costLineItemId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${costLineItemId}`);
  }

  getCostLineItemsByCostId(costId: number): Observable<GetCostLineItemDto[]> {
    return this.apiService.get<GetCostLineItemDto[]>(`${this.path}/by-cost/${costId}`);
  }
}
