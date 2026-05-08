import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateReceiverQuoteDto } from 'src/DTOs/offers/quote/receiverQuote/createReceiverQuoteDto';
import { GetReceiverQuoteDto } from 'src/DTOs/offers/quote/receiverQuote/getReceiverQuoteDto';
import { UpdateReceiverQuoteDto } from 'src/DTOs/offers/quote/receiverQuote/updateReceiverQuoteDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ReceiverQuoteService {
  private readonly path = 'ReceiverQuotes';

  constructor(private apiService: ApiService) { }

  getAllReceiverQuotes(): Observable<GetReceiverQuoteDto[]> {
    return this.apiService.get<GetReceiverQuoteDto[]>(this.path);
  }

  getReceiverQuoteById(id: number): Observable<GetReceiverQuoteDto> {
    return this.apiService.getById<GetReceiverQuoteDto>(this.path, id);
  }

  createReceiverQuote(receiverQuote: CreateReceiverQuoteDto): Observable<void> {
    return this.apiService.post<void, CreateReceiverQuoteDto>(this.path, receiverQuote);
  }

  updateReceiverQuote(id: number, receiverQuote: UpdateReceiverQuoteDto): Observable<void> {
    return this.apiService.put<void, UpdateReceiverQuoteDto>(`${this.path}/${id}`, receiverQuote);
  }

  deleteReceiverQuote(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`);
  }
}
