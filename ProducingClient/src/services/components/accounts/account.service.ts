import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateAccountDto } from 'src/DTOs/accounts/createAccountDto';
import { GetAccountDto } from 'src/DTOs/accounts/getAccountDto';
import { UpdateAccountDto } from 'src/DTOs/accounts/updateAccountDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class AccountService {
  private readonly path = 'Accounts';

  constructor(private apiService: ApiService) { }

  getAllAccounts(): Observable<GetAccountDto[]> {
    return this.apiService.get<GetAccountDto[]>(this.path);
  }

  getAccountById(accountId: number): Observable<GetAccountDto> {
    return this.apiService.get<GetAccountDto>(`${this.path}/${accountId}`);
  }

  createAccount(account: CreateAccountDto): Observable<number> {
    return this.apiService.post<number, CreateAccountDto>(this.path, account);
  }

  updateAccount(accountId: number, account: UpdateAccountDto): Observable<void> {
    return this.apiService.put<void, UpdateAccountDto>(`${this.path}/${accountId}`, account);
  }

  deleteAccount(accountId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${accountId}`);
  }
}