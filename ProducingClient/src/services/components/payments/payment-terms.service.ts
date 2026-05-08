import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { PaymentTerms } from 'src/models/payment/paymentTerms';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class PaymentTermsService {

  private readonly path = 'PaymentTerms';

  constructor(private apiService: ApiService) { }

  getPaymentTerms(): Observable<PaymentTerms[]> {
    return this.apiService.get<PaymentTerms[]>(this.path);
  }

  getPaymentTerm(id: number): Observable<PaymentTerms> {
    return this.apiService.getById<PaymentTerms>(this.path, id);
  }

  createPaymentTerm(paymentTerm: PaymentTerms): Observable<PaymentTerms> {
    return this.apiService.post<PaymentTerms, PaymentTerms>(this.path, paymentTerm);
  }

  updatePaymentTerm(id: number, paymentTerm: PaymentTerms): Observable<void> {
    return this.apiService.put<void, PaymentTerms>(`${this.path}/${id}`, paymentTerm);
  }

  deletePaymentTerm(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`);
  }
}
