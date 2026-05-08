import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateOrderStatusHistoryDto } from 'src/DTOs/orders/orderStatusHistory/createOrderStatusHistoryDto';
import { GetOrderStatusHistoryDto } from 'src/DTOs/orders/orderStatusHistory/getOrderStatusHistoryDto';
import { UpdateOrderStatusHistoryDto } from 'src/DTOs/orders/orderStatusHistory/updateOrderStatusHistoryDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class OrderStatusHistoryService {
  private readonly path = 'OrderStatusHistories';

  constructor(private apiService: ApiService) { }

  getOrderStatusHistoryById(
    orderStatusHistoryId: number
  ): Observable<GetOrderStatusHistoryDto> {
    return this.apiService.getById<GetOrderStatusHistoryDto>(
      this.path,
      orderStatusHistoryId
    );
  }

  createOrderStatusHistory(orderStatusHistory: CreateOrderStatusHistoryDto): Observable<void> {
    return this.apiService.post<void, CreateOrderStatusHistoryDto>(this.path, orderStatusHistory);
  }

  updateOrderStatusHistory(orderStatusHistoryId: number, orderStatusHistory: UpdateOrderStatusHistoryDto): Observable<void> {
    return this.apiService.put<void, UpdateOrderStatusHistoryDto>(`${this.path}/${orderStatusHistoryId}`, orderStatusHistory);
  }

  deleteOrderStatusHistory(
    orderStatusHistoryId: number
  ): Observable<void> {
    return this.apiService.delete<void>(
      `${this.path}/${orderStatusHistoryId}`
    );
  }

  getOrderStatusHistoryByOrderId(
    orderId: number
  ): Observable<GetOrderStatusHistoryDto[]> {
    return this.apiService.get<GetOrderStatusHistoryDto[]>(
      `${this.path}/by-order/${orderId}`
    );
  }
}