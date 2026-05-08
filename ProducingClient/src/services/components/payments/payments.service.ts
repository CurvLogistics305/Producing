import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreatePaymentDto } from 'src/DTOs/payments/createPaymentDto';
import { GetPaymentDto } from 'src/DTOs/payments/getPaymentDto';
import { UpdatePaymentDto } from 'src/DTOs/payments/updatePaymentDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class PaymentService {
  private readonly path = 'Payments';

  constructor(private apiService: ApiService) { }

  getPaymentById(paymentId: number): Observable<GetPaymentDto> {
    return this.apiService.getById<GetPaymentDto>(this.path, paymentId);
  }

  getAllPayments(): Observable<GetPaymentDto[]> {
    return this.apiService.get<GetPaymentDto[]>(this.path);
  }

  createPayment(payment: CreatePaymentDto): Observable<void> {
    return this.apiService.post<void, CreatePaymentDto>(this.path, payment);
  }

  updatePayment(paymentId: number, payment: UpdatePaymentDto): Observable<void> {
    return this.apiService.put<void, UpdatePaymentDto>(`${this.path}/${paymentId}`, payment);
  }

  deletePayment(paymentId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${paymentId}`);
  }

  getPaymentsByInvoiceId(invoiceId: number): Observable<GetPaymentDto[]> {
    return this.apiService.get<GetPaymentDto[]>(`${this.path}/by-invoice/${invoiceId}`);
  }
}
