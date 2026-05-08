import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { BatchCreateOrderAuditLogDto } from 'src/DTOs/orders/orderAuditLog/batchCreateOrderAuditLogDto';
import { GetOrderAuditLogDto } from 'src/DTOs/orders/orderAuditLog/getOrderAuditLogDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({ providedIn: 'root' })
export class OrderAuditLogService {
  private readonly path = 'OrderAuditLogs';

  constructor(private api: ApiService) {}

  getByOrderId(orderId: number): Observable<GetOrderAuditLogDto[]> {
    return this.api.get<GetOrderAuditLogDto[]>(`${this.path}/by-order/${orderId}`);
  }

  batchCreate(dto: BatchCreateOrderAuditLogDto): Observable<void> {
    return this.api.post<void, BatchCreateOrderAuditLogDto>(`${this.path}/batch`, dto);
  }
}
