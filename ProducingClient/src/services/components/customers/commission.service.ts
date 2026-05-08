import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateCommissionDto } from 'src/DTOs/customers/commission/createCommissionDto';
import { GetCommissionDto } from 'src/DTOs/customers/commission/getCommissionDto';
import { UpdateCommissionDto } from 'src/DTOs/customers/commission/updateCommissionDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class CommissionService {
  private readonly apiUrl = 'Commissions';

  constructor(private apiService: ApiService) { }

  getCommissionById(commissionId: number): Observable<GetCommissionDto> {
    return this.apiService.get<GetCommissionDto>(`${this.apiUrl}/${commissionId}`);
  }

  getAllCommissions(): Observable<GetCommissionDto[]> {
    return this.apiService.get<GetCommissionDto[]>(this.apiUrl);
  }

  createCommission(commissionDto: CreateCommissionDto): Observable<number> {
    return this.apiService.post<number, CreateCommissionDto>(this.apiUrl, commissionDto);
  }

  updateCommission(commissionId: number, commissionDto: UpdateCommissionDto): Observable<void> {
    return this.apiService.put<void, UpdateCommissionDto>(`${this.apiUrl}/${commissionId}`, commissionDto);
  }

  deleteCommission(commissionId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.apiUrl}/${commissionId}`);
  }
}
