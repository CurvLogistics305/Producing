import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateBillingDto } from 'src/DTOs/payments/billing/createBillingDto';
import { GetBillingDto } from 'src/DTOs/payments/billing/getBillingDto';
import { UpdateBillingDto } from 'src/DTOs/payments/billing/updateBillingDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root',
})
export class BillingService {
  private readonly path = 'Billings';

  constructor(private apiService: ApiService) {}

  getBillingById(billingId: number): Observable<GetBillingDto> {
    return this.apiService.getById<GetBillingDto>(this.path, billingId);
  }

  getAllBillings(): Observable<GetBillingDto[]> {
    return this.apiService.get<GetBillingDto[]>(this.path);
  }

  createBilling(billing: CreateBillingDto): Observable<void> {
    return this.apiService.post<void, CreateBillingDto>(this.path, billing);
  }

  updateBilling(
    billingId: number,
    billing: UpdateBillingDto
  ): Observable<void> {
    return this.apiService.put<void, UpdateBillingDto>(
      `${this.path}/${billingId}`,
      billing
    );
  }

  deleteBilling(billingId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${billingId}`);
  }

  getBillingsByCustomerId(customerId: number): Observable<GetBillingDto[]> {
    return this.apiService.get<GetBillingDto[]>(
      `${this.path}/by-customerId/${customerId}`
    );
  }

  getBillingIdsByCustomerId(customerId: number): Observable<number[]> {
    return this.apiService.get<number[]>(
      `${this.path}/ids-by-customerId/${customerId}`
    ); //array with id's
  }
}
