import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateOrderProductDto } from 'src/DTOs/orders/orderProduct/createOrderProductDto';
import { GetOrderProductDto } from 'src/DTOs/orders/orderProduct/getOrderProductDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class OrderProductService {
  private readonly path = 'OrderProducts';

  constructor(private apiService: ApiService) { }

  // getOrderProduct(orderId: number, productId: number): Observable<GetOrderProductDto> {
  //   return this.apiService.get<GetOrderProductDto>(`${this.path}/${orderId}/${productId}`);
  // }

  getOrderProduct(id: number): Observable<GetOrderProductDto> {
    return this.apiService.get<GetOrderProductDto>(`${this.path}/${id}`);
  }


  getAllOrderProducts(): Observable<GetOrderProductDto[]> {
    return this.apiService.get<GetOrderProductDto[]>(this.path);
  }

  getOrderIdsByProductId(productId: number): Observable<number[]> {
    return this.apiService.get<number[]>(`${this.path}/orders/${productId}`);
  }

  getProductIdsByOrderId(orderId: number): Observable<number[]> {
    return this.apiService.get<number[]>(`${this.path}/products/${orderId}`);
  }

  createOrderProduct(orderProduct: CreateOrderProductDto): Observable<void> {
    return this.apiService.post<void, CreateOrderProductDto>(this.path, orderProduct);
  }

  // deleteOrderProduct(orderId: number, productId: number): Observable<void> {
  //   return this.apiService.delete<void>(`${this.path}/${orderId}/${productId}`);
  // }

  deleteOrderProduct(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`);
  }

  createBulkOrderProducts(orderProducts: CreateOrderProductDto[]): Observable<void> {
    return this.apiService.post<void, CreateOrderProductDto[]>(
      `${this.path}/bulk`,
      orderProducts
    );
  }
}
