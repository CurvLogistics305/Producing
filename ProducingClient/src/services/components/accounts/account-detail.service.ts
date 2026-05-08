import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateAccountDetailDto } from 'src/DTOs/accounts/accountDetail/createAccountDetailDto';
import { GetAccountDetailDto } from 'src/DTOs/accounts/accountDetail/getAccountDetailDto';
import { UpdateAccountDetailDto } from 'src/DTOs/accounts/accountDetail/updateAccountDetailDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class AccountDetailService {
  private readonly path = 'AccountDetails';

  constructor(private apiService: ApiService) { }

  getAllAccountDetails(): Observable<GetAccountDetailDto[]> {
    return this.apiService.get<GetAccountDetailDto[]>(this.path);
  }

  getAccountDetailById(accountDetailId: number): Observable<GetAccountDetailDto> {
    return this.apiService.get<GetAccountDetailDto>(`${this.path}/${accountDetailId}`);
  }

  createAccountDetail(accountDetail: CreateAccountDetailDto): Observable<number> {
    return this.apiService.post<number, CreateAccountDetailDto>(this.path, accountDetail);
  }

  updateAccountDetail(accountDetailId: number, accountDetail: UpdateAccountDetailDto): Observable<void> {
    return this.apiService.put<void, UpdateAccountDetailDto>(`${this.path}/${accountDetailId}`, accountDetail);
  }

  deleteAccountDetail(accountDetailId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${accountDetailId}`);
  }
}