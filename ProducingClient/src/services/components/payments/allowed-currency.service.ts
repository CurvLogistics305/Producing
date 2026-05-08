import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateAllowedCurrencyDto } from 'src/DTOs/payments/allowedCurrency/createAllowedCurrencyDto';
import { GetAllowedCurrencyDto } from 'src/DTOs/payments/allowedCurrency/getAllowedCurrencyDto';
import { UpdateAllowedCurrencyDto } from 'src/DTOs/payments/allowedCurrency/updateAllowedCurrencyDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class AllowedCurrencyService {
  private readonly path = 'AllowedCurrencies';

  constructor(private apiService: ApiService) { }

  getAllowedCurrencyById(allowedCurrencyId: number): Observable<GetAllowedCurrencyDto> {
    return this.apiService.getById<GetAllowedCurrencyDto>(this.path, allowedCurrencyId);
  }

  getAllAllowedCurrencies(): Observable<GetAllowedCurrencyDto[]> {
    return this.apiService.get<GetAllowedCurrencyDto[]>(this.path);
  }

  createAllowedCurrency(allowedCurrency: CreateAllowedCurrencyDto): Observable<void> {
    return this.apiService.post<void, CreateAllowedCurrencyDto>(this.path, allowedCurrency);
  }

  updateAllowedCurrency(allowedCurrencyId: number, allowedCurrency: UpdateAllowedCurrencyDto): Observable<void> {
    return this.apiService.put<void, UpdateAllowedCurrencyDto>(`${this.path}/${allowedCurrencyId}`, allowedCurrency);
  }

  deleteAllowedCurrency(allowedCurrencyId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${allowedCurrencyId}`);
  }
}