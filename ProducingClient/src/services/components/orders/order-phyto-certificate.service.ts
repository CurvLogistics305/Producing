import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateOrderPhytoCertificateDto } from 'src/DTOs/orders/orderPhytoCertificate/createOrderPhytoCertificateDto';
import { GetOrderPhytoCertificateDto } from 'src/DTOs/orders/orderPhytoCertificate/getOrderPhytoCertificateDto';
import { UpdateOrderPhytoCertificateDto } from 'src/DTOs/orders/orderPhytoCertificate/updateOrderPhytoCertificateDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({ providedIn: 'root' })
export class OrderPhytoCertificateService {
  private readonly path = 'OrderPhytoCertificates';

  constructor(private api: ApiService) {}

  getByOrderId(orderId: number): Observable<GetOrderPhytoCertificateDto | null> {
    return this.api.get<GetOrderPhytoCertificateDto | null>(`${this.path}/by-order/${orderId}`);
  }

  create(dto: CreateOrderPhytoCertificateDto): Observable<number> {
    return this.api.post<number, CreateOrderPhytoCertificateDto>(this.path, dto);
  }

  update(certificateId: number, dto: UpdateOrderPhytoCertificateDto): Observable<void> {
    return this.api.put<void, UpdateOrderPhytoCertificateDto>(`${this.path}/${certificateId}`, dto);
  }
}
