import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateOrderCostDto } from 'src/DTOs/orders/orderCost/createOrderCostDto';
import { GetOrderCostDto } from 'src/DTOs/orders/orderCost/getOrderCostDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class OrderCostService {
  private readonly path = 'OrderCosts';

  constructor(private apiService: ApiService) { }

  getAllOrderCosts(): Observable<GetOrderCostDto[]> {
    return this.apiService.get<GetOrderCostDto[]>(this.path);
  }

  createOrderCost(orderCost: CreateOrderCostDto): Observable<void> {
    return this.apiService.post<void, CreateOrderCostDto>(this.path, orderCost);
  }

  deleteOrderCost(orderId: number, costId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${orderId}/${costId}`);
  }

  getCostIdsByOrderId(orderId: number): Observable<number[]> {
    return this.apiService.get<number[]>(`${this.path}/by-order/${orderId}`);
  }

  // NOTE: Reverse lookup if needed for cost → order mapping
  getOrderIdsByCostId(costId: number): Observable<number[]> {
    return this.apiService.get<number[]>(`${this.path}/by-cost/${costId}`);
  }
}