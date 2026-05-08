import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateWithdrawalReasonDto } from 'src/DTOs/offers/withdrawal/withdrawalReason/createWithdrawalReasonDto';
import { GetWithdrawalReasonDto } from 'src/DTOs/offers/withdrawal/withdrawalReason/getWithdrawalReasonDto';
import { UpdateWithdrawalReasonDto } from 'src/DTOs/offers/withdrawal/withdrawalReason/updateWithdrawalReasonDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class WithdrawalReasonService {
  private readonly path = 'WithdrawalReasons';

  constructor(private apiService: ApiService) { }

  getAllWithdrawalReasons(): Observable<GetWithdrawalReasonDto[]> {
    return this.apiService.get<GetWithdrawalReasonDto[]>(this.path);
  }

  getWithdrawalReasonById(id: string): Observable<GetWithdrawalReasonDto> {
    return this.apiService.getById<GetWithdrawalReasonDto>(this.path, id);
  }

  createWithdrawalReason(withdrawalReason: CreateWithdrawalReasonDto): Observable<void> {
    return this.apiService.post<void, CreateWithdrawalReasonDto>(this.path, withdrawalReason);
  }

  updateWithdrawalReason(id: string, withdrawalReason: UpdateWithdrawalReasonDto): Observable<void> {
    return this.apiService.put<void, UpdateWithdrawalReasonDto>(`${this.path}/${id}`, withdrawalReason);
  }

  deleteWithdrawalReason(id: string): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`);
  }
}