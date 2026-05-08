import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Invoice } from 'src/models/payment/invoice';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class InvoicesService {

  private readonly path = 'Invoices';

  constructor(private apiService: ApiService) { }

  getInvoices(): Observable<Invoice[]> {
    return this.apiService.get<Invoice[]>(this.path);
  }

  getInvoice(id: number): Observable<Invoice> {
    return this.apiService.getById<Invoice>(this.path, id);
  }

  createInvoice(invoice: Invoice): Observable<Invoice> {
    return this.apiService.post<Invoice, Invoice>(this.path, invoice);
  }

  updateInvoice(id: number, invoice: Invoice): Observable<void> {
    return this.apiService.put<void, Invoice>(`${this.path}/${id}`, invoice);
  }

  deleteInvoice(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`);
  }
}
