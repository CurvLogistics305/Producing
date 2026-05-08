import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreatePaymentStatusDto } from 'src/DTOs/payments/paymentStatus/createPaymentStatusDto';
import { GetPaymentStatusDto } from 'src/DTOs/payments/paymentStatus/getPaymentStatusDto';
import { UpdatePaymentStatusDto } from 'src/DTOs/payments/paymentStatus/updatePaymentStatsuDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class PaymentStatusService {
  private readonly path = 'PaymentStatuses';

  constructor(private apiService: ApiService) { }

  getPaymentStatusById(paymentStatusId: number): Observable<GetPaymentStatusDto> {
    return this.apiService.getById<GetPaymentStatusDto>(this.path, paymentStatusId);
  }

  getAllPaymentStatuses(): Observable<GetPaymentStatusDto[]> {
    return this.apiService.get<GetPaymentStatusDto[]>(this.path);
  }

  createPaymentStatus(paymentStatus: CreatePaymentStatusDto): Observable<void> {
    return this.apiService.post<void, CreatePaymentStatusDto>(this.path, paymentStatus);
  }

  updatePaymentStatus(paymentStatusId: number, paymentStatus: UpdatePaymentStatusDto): Observable<void> {
    return this.apiService.put<void, UpdatePaymentStatusDto>(`${this.path}/${paymentStatusId}`, paymentStatus);
  }

  deletePaymentStatus(paymentStatusId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${paymentStatusId}`);
  }
}
