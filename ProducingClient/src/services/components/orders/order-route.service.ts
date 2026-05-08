import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateOrderRouteDto } from 'src/DTOs/orders/orderRoute/createOrderRouteDto';
import { GetOrderRouteDto } from 'src/DTOs/orders/orderRoute/getOrderRouteDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class OrderRouteService {
  private readonly path = 'OrderRoutes';

  constructor(private apiService: ApiService) { }

  getAllOrderRoutes(): Observable<GetOrderRouteDto[]> {
    return this.apiService.get<GetOrderRouteDto[]>(this.path);
  }

  createOrderRoute(orderRoute: CreateOrderRouteDto): Observable<void> {
    return this.apiService.post<void, CreateOrderRouteDto>(this.path, orderRoute);
  }

  deleteOrderRoute(orderId: number, routeId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${orderId}/${routeId}`);
  }
}