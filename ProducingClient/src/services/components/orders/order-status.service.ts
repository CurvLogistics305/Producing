import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateOrderStatusDto } from 'src/DTOs/orders/orderStatus/createOrderStatusDto';
import { GetOrderStatusDto } from 'src/DTOs/orders/orderStatus/getOrderStatusDto';
import { UpdateOrderStatusDto } from 'src/DTOs/orders/orderStatus/updateOrderStatusDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class OrderStatusService {
  private readonly path = 'OrderStatuses';

  constructor(private apiService: ApiService) { }

  getOrderStatusById(orderStatusId: number): Observable<GetOrderStatusDto> {
    return this.apiService.getById<GetOrderStatusDto>(this.path, orderStatusId);
  }

  getAllOrderStatuses(): Observable<GetOrderStatusDto[]> {
    return this.apiService.get<GetOrderStatusDto[]>(this.path);
  }

  createOrderStatus(orderStatus: CreateOrderStatusDto): Observable<GetOrderStatusDto> {
    return this.apiService.post<GetOrderStatusDto, CreateOrderStatusDto>(this.path, orderStatus);
  }

  updateOrderStatus(orderStatusId: number, orderStatus: UpdateOrderStatusDto): Observable<void> {
    return this.apiService.put<void, UpdateOrderStatusDto>(`${this.path}/${orderStatusId}`, orderStatus);
  }

  deleteOrderStatus(orderStatusId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${orderStatusId}`);
  }
}