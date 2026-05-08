import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreatePaymentTermDto } from 'src/DTOs/payments/paymentTerm/createpaymentTermDto';
import { GetPaymentTermDto } from 'src/DTOs/payments/paymentTerm/getpaymentTermDto';
import { UpdatePaymentTermDto } from 'src/DTOs/payments/paymentTerm/updatepaymentTermDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class PaymentTermService {
  private readonly path = 'PaymentTerms';

  constructor(private apiService: ApiService) { }

  getPaymentTermById(paymentTermId: number): Observable<GetPaymentTermDto> {
    return this.apiService.getById<GetPaymentTermDto>(this.path, paymentTermId);
  }

  getAllPaymentTerms(): Observable<GetPaymentTermDto[]> {
    return this.apiService.get<GetPaymentTermDto[]>(this.path);
  }

  createPaymentTerm(paymentTerm: CreatePaymentTermDto): Observable<void> {
    return this.apiService.post<void, CreatePaymentTermDto>(this.path, paymentTerm);
  }

  updatePaymentTerm(paymentTermId: number, paymentTerm: UpdatePaymentTermDto): Observable<void> {
    return this.apiService.put<void, UpdatePaymentTermDto>(`${this.path}/${paymentTermId}`, paymentTerm);
  }

  deletePaymentTerm(paymentTermId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${paymentTermId}`);
  }
}