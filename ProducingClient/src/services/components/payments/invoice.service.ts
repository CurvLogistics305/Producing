import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateInvoiceDto } from 'src/DTOs/payments/invoice/createInvoiceDto';
import { GetInvoiceDto } from 'src/DTOs/payments/invoice/getInvoiceDto';
import { UpdateInvoiceDto } from 'src/DTOs/payments/invoice/updateInvoiceDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class InvoiceService {
  private readonly path = 'Invoices';

  constructor(private apiService: ApiService) { }

  getInvoiceById(invoiceId: number): Observable<GetInvoiceDto> {
    return this.apiService.getById<GetInvoiceDto>(this.path, invoiceId);
  }

  getAllInvoices(): Observable<GetInvoiceDto[]> {
    return this.apiService.get<GetInvoiceDto[]>(this.path);
  }

  createInvoice(invoice: CreateInvoiceDto): Observable<void> {
    return this.apiService.post<void, CreateInvoiceDto>(this.path, invoice);
  }

  updateInvoice(invoiceId: number, invoice: UpdateInvoiceDto): Observable<void> {
    return this.apiService.put<void, UpdateInvoiceDto>(`${this.path}/${invoiceId}`, invoice);
  }

  deleteInvoice(invoiceId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${invoiceId}`);
  }
}
