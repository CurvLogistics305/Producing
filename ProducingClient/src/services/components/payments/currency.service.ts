import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateCurrencyDto } from 'src/DTOs/payments/currency/createCurrencyDto';
import { GetCurrencyDto } from 'src/DTOs/payments/currency/getCurrencyDto';
import { UpdateCurrencyDto } from 'src/DTOs/payments/currency/updateCurrencyDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class CurrencyService {
  private readonly path = 'Currencies';

  constructor(private apiService: ApiService) { }

  getCurrencyById(currencyId: number): Observable<GetCurrencyDto> {
    return this.apiService.getById<GetCurrencyDto>(this.path, currencyId);
  }

  getAllCurrencies(): Observable<GetCurrencyDto[]> {
    return this.apiService.get<GetCurrencyDto[]>(this.path);
  }

  createCurrency(currency: CreateCurrencyDto): Observable<number> {
    return this.apiService.post<number, CreateCurrencyDto>(this.path, currency);
  }

  updateCurrency(currencyId: number, currency: UpdateCurrencyDto): Observable<void> {
    return this.apiService.put<void, UpdateCurrencyDto>(`${this.path}/${currencyId}`, currency);
  }

  deleteCurrency(currencyId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${currencyId}`);
  }
}