import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateOrderSharesDto } from 'src/DTOs/orders/orderShare/createOrderSharesDto';
import { GetOrderShareDto } from 'src/DTOs/orders/orderShare/getOrderShareDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class OrderSharesService {
  private readonly path = 'OrderShares';

  constructor(private apiService: ApiService) { }

  // -------------------------
  // GET: shares for an order
  // -------------------------
  getByOrderId(orderId: number): Observable<GetOrderShareDto[]> {
    return this.apiService.get<GetOrderShareDto[]>(
      `${this.path}/order/${orderId}`
    );
  }

  // -------------------------
  // GET: shares for a user
  // -------------------------
  getByUserId(userId: string): Observable<GetOrderShareDto[]> {
    return this.apiService.get<GetOrderShareDto[]>(
      `${this.path}/user/${userId}`
    );
  }

  // -------------------------
  // POST: create / replace shares
  // -------------------------
  createOrReplaceShares(dto: CreateOrderSharesDto): Observable<void> {
    return this.apiService.post<void, CreateOrderSharesDto>(
      `${this.path}`,
      dto
    );
  }

  // -------------------------
  // DELETE: remove all shares for order
  // -------------------------
  deleteByOrderId(orderId: number): Observable<void> {
    return this.apiService.delete<void>(
      `${this.path}/order/${orderId}`
    );
  }
}