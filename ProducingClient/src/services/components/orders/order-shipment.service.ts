import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateOrderShipmentDto } from 'src/DTOs/orders/orderShipment/createOrderShipmentDto';
import { GetOrderShipmentDto } from 'src/DTOs/orders/orderShipment/getOrderShipmentDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class OrderShipmentService {
  private readonly path = 'OrderShipments';

  constructor(private apiService: ApiService) { }

  getOrderShipment(orderId: number, shipmentId: number): Observable<GetOrderShipmentDto> {
    return this.apiService.get<GetOrderShipmentDto>(`${this.path}/${orderId}/${shipmentId}`);
  }

  getAllOrderShipments(): Observable<GetOrderShipmentDto[]> {
    return this.apiService.get<GetOrderShipmentDto[]>(this.path);
  }

  getOrdersByShipmentId(shipmentId: number): Observable<number[]> {
    return this.apiService.get<number[]>(`${this.path}/orders/${shipmentId}`);
  }

  getShipmentsByOrderId(orderId: number): Observable<number[]> {
    return this.apiService.get<number[]>(`${this.path}/shipments/${orderId}`);
  }

  createOrderShipment(orderShipment: CreateOrderShipmentDto): Observable<void> {
    return this.apiService.post<void, CreateOrderShipmentDto>(this.path, orderShipment);
  }

  deleteOrderShipment(orderId: number, shipmentId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${orderId}/${shipmentId}`);
  }
}
