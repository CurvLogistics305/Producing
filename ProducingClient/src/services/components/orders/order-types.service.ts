import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateOrderTypeDto } from 'src/DTOs/orders/orderType/createOrderTypeDto';
import { GetOrderTypeDto } from 'src/DTOs/orders/orderType/getOrderTypeDto';
import { UpdateOrderTypeDto } from 'src/DTOs/orders/orderType/updateOrderTypeDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class OrderTypesService {

  private readonly path = 'OrderTypes';

  constructor(private apiService: ApiService) { }

  getOrderTypeById(orderTypeId: number): Observable<GetOrderTypeDto> {
    return this.apiService.getById<GetOrderTypeDto>(this.path, orderTypeId);
  }

  getAllOrderTypes(): Observable<GetOrderTypeDto[]> {
    return this.apiService.get<GetOrderTypeDto[]>(this.path);
  }

  createOrderType(orderType: CreateOrderTypeDto): Observable<GetOrderTypeDto> {
    return this.apiService.post<GetOrderTypeDto, CreateOrderTypeDto>(this.path, orderType);
  }

  updateOrderType(orderTypeId: number, orderType: UpdateOrderTypeDto): Observable<void> {
    return this.apiService.put<void, UpdateOrderTypeDto>(`${this.path}/${orderTypeId}`, orderType);
  }

  deleteOrderType(orderTypeId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${orderTypeId}`);
  }
}
