import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateWithdrawalDto } from 'src/DTOs/offers/withdrawal/createWithdrawalDto';
import { GetWithdrawalDto } from 'src/DTOs/offers/withdrawal/getWithdrawalDto';
import { UpdateWithdrawalDto } from 'src/DTOs/offers/withdrawal/updateWithdrawalDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class WithdrawalService {
  private readonly path = 'Withdrawals';

  constructor(private apiService: ApiService) { }

  getAllWithdrawals(): Observable<GetWithdrawalDto[]> {
    return this.apiService.get<GetWithdrawalDto[]>(this.path);
  }

  getWithdrawalById(id: number): Observable<GetWithdrawalDto> {
    return this.apiService.getById<GetWithdrawalDto>(this.path, id);
  }

  createWithdrawal(withdrawal: CreateWithdrawalDto): Observable<void> {
    return this.apiService.post<void, CreateWithdrawalDto>(this.path, withdrawal);
  }

  updateWithdrawal(id: number, withdrawal: UpdateWithdrawalDto): Observable<void> {
    return this.apiService.put<void, UpdateWithdrawalDto>(`${this.path}/${id}`, withdrawal);
  }

  deleteWithdrawal(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`);
  }
}
