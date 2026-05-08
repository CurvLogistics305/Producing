import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreatePaymentMethodDto } from 'src/DTOs/payments/paymentMethod/createPaymentMethodDto';
import { GetPaymentMethodDto } from 'src/DTOs/payments/paymentMethod/getPaymentMethodDto';
import { UpdatePaymentMethodDto } from 'src/DTOs/payments/paymentMethod/updatePaymentMethodDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class PaymentMethodService {
  private readonly path = 'PaymentMethods';

  constructor(private apiService: ApiService) { }

  getPaymentMethodById(paymentMethodId: number): Observable<GetPaymentMethodDto> {
    return this.apiService.getById<GetPaymentMethodDto>(this.path, paymentMethodId);
  }

  getAllPaymentMethods(): Observable<GetPaymentMethodDto[]> {
    return this.apiService.get<GetPaymentMethodDto[]>(this.path);
  }

  createPaymentMethod(paymentMethod: CreatePaymentMethodDto): Observable<void> {
    return this.apiService.post<void, CreatePaymentMethodDto>(this.path, paymentMethod);
  }

  updatePaymentMethod(paymentMethodId: number, paymentMethod: UpdatePaymentMethodDto): Observable<void> {
    return this.apiService.put<void, UpdatePaymentMethodDto>(`${this.path}/${paymentMethodId}`, paymentMethod);
  }

  deletePaymentMethod(paymentMethodId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${paymentMethodId}`);
  }
}
