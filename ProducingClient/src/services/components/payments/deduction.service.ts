import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateDeductionDto } from 'src/DTOs/payments/deduction/createDeductionDto';
import { GetDeductionDto } from 'src/DTOs/payments/deduction/getDeductionDto';
import { UpdateDeductionDto } from 'src/DTOs/payments/deduction/updateDeductionDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class DeductionService {
  private readonly path = 'Deductions';

  constructor(private apiService: ApiService) { }

  getDeductionById(deductionId: number): Observable<GetDeductionDto> {
    return this.apiService.getById<GetDeductionDto>(this.path, deductionId);
  }

  getAllDeductions(): Observable<GetDeductionDto[]> {
    return this.apiService.get<GetDeductionDto[]>(this.path);
  }

  createDeduction(deduction: CreateDeductionDto): Observable<void> {
    return this.apiService.post<void, CreateDeductionDto>(this.path, deduction);
  }

  updateDeduction(deductionId: number, deduction: UpdateDeductionDto): Observable<void> {
    return this.apiService.put<void, UpdateDeductionDto>(`${this.path}/${deductionId}`, deduction);
  }

  deleteDeduction(deductionId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${deductionId}`);
  }
}