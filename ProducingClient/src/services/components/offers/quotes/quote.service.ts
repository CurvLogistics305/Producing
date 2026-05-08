import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateQuoteDto } from 'src/DTOs/offers/quote/createQuoteDto';
import { GetQuoteDto } from 'src/DTOs/offers/quote/getQuoteDto';
import { UpdateQuoteDto } from 'src/DTOs/offers/quote/updateQuoteDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class QuoteService {
  private readonly path = 'Quotes';

  constructor(private apiService: ApiService) { }

  getAllQuotes(): Observable<GetQuoteDto[]> {
    return this.apiService.get<GetQuoteDto[]>(this.path);
  }

  getQuoteById(id: number): Observable<GetQuoteDto> {
    return this.apiService.getById<GetQuoteDto>(this.path, id);
  }

  createQuote(quote: CreateQuoteDto): Observable<void> {
    return this.apiService.post<void, CreateQuoteDto>(this.path, quote);
  }

  updateQuote(id: number, quote: UpdateQuoteDto): Observable<void> {
    return this.apiService.put<void, UpdateQuoteDto>(`${this.path}/${id}`, quote);
  }

  deleteQuote(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`);
  }
}