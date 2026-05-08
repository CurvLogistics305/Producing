import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateFeeDto } from 'src/DTOs/payments/fee/createFeeDto';
import { GetFeeDto } from 'src/DTOs/payments/fee/getFeeDto';
import { UpdateFeeDto } from 'src/DTOs/payments/fee/updateFeeDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class FeeService {
  private readonly path = 'Fees';

  constructor(private apiService: ApiService) { }

  getFeeById(feeId: number): Observable<GetFeeDto> {
    return this.apiService.getById<GetFeeDto>(this.path, feeId);
  }

  getAllFees(): Observable<GetFeeDto[]> {
    return this.apiService.get<GetFeeDto[]>(this.path);
  }

  createFee(fee: CreateFeeDto): Observable<void> {
    return this.apiService.post<void, CreateFeeDto>(this.path, fee);
  }

  updateFee(feeId: number, fee: UpdateFeeDto): Observable<void> {
    return this.apiService.put<void, UpdateFeeDto>(`${this.path}/${feeId}`, fee);
  }

  deleteFee(feeId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${feeId}`);
  }

  getFeesByPaymentId(paymentId: number): Observable<GetFeeDto[]> {
    return this.apiService.get<GetFeeDto[]>(`${this.path}/by-payment/${paymentId}`);
  }
}