import { Injectable } from '@angular/core';
import { ApiService } from '../global/api.service';
import { catchError, map, Observable } from 'rxjs';
import { QuickBooksCustomer } from 'src/models/quickBooks/quickbooks-customer';
import { QuickBooksInvoice } from 'src/models/quickBooks/quickbooks-invoice';
import { QuickBooksPayment } from 'src/models/quickBooks/quickbooks-payment';
import { QuickBooksPaymentResponse } from 'src/models/quickBooks/quickbooks-paymentResponse';
import { QuickBooksCustomerResponse } from 'src/models/quickBooks/quickbooks-customerResponse';
import { QuickBooksInvoiceResponse } from 'src/models/quickBooks/quickbooks-invoiceResponse';

@Injectable({
  providedIn: 'root'
})
export class QuickBooksService {

  constructor(private apiService: ApiService) { }

  getAuthorizationUrl(): Observable<string> {
    return this.apiService.getText('quickbooks/authorize-url');
  }

  getInvoices(realmId: string, accessToken: string): Observable<QuickBooksInvoice[]> {
    return this.apiService.get<QuickBooksInvoice[]>(`quickbooks/invoices?realmId=${realmId}&accessToken=${accessToken}`);
  }

  getCustomers(realmId: string, accessToken: string): Observable<QuickBooksCustomer[]> {
    return this.apiService.get<QuickBooksCustomer[]>(`quickbooks/customers?realmId=${realmId}&accessToken=${accessToken}`);
  }

  getPayments(realmId: string, accessToken: string): Observable<QuickBooksPayment[]> {
    return this.apiService.get<QuickBooksPayment[]>(`quickbooks/payments?realmId=${realmId}&accessToken=${accessToken}`);
  }
  // getInvoices(realmId: string, accessToken: string): Observable<QuickBooksInvoice[]> {
  //   return this.apiService.get<QuickBooksInvoiceResponse>(`quickbooks/invoices?realmId=${realmId}&accessToken=${accessToken}`)
  //     .pipe(map(response => response?.QueryResponse?.Invoice || []));
  // }

  // getCustomers(realmId: string, accessToken: string): Observable<QuickBooksCustomer[]> {
  //   return this.apiService.get<QuickBooksCustomerResponse>(`quickbooks/customers?realmId=${realmId}&accessToken=${accessToken}`)
  //     .pipe(map(response => response?.QueryResponse?.Customer || []));
  // }

  // getPayments(realmId: string, accessToken: string): Observable<QuickBooksPayment[]> {
  //   return this.apiService.get<QuickBooksPaymentResponse>(`quickbooks/payments?realmId=${realmId}&accessToken=${accessToken}`)
  //     .pipe(
  //       map(response => {
  //         console.log('Raw response:', response); // Log raw response
  //         if (response && response.QueryResponse && response.QueryResponse.Payment) {
  //           return response.QueryResponse.Payment;
  //         }
  //         return [];
  //       }),
  //       catchError(error => {
  //         console.error('Error fetching payments:', error);
  //         return [];
  //       })
  //     );
  // }

  getInitialTokens(): Observable<{ realmId: string, accessToken: string, refreshToken: string }> {
    return this.apiService.get<{ realmId: string, accessToken: string, refreshToken: string }>(`quickbooks/initial-tokens`);
  }

  getTokens(code: string): Observable<{ accessToken: string, refreshToken: string }> {
    return this.apiService.get<{ accessToken: string, refreshToken: string }>(`quickbooks/callback?code=${code}&realmId=${localStorage.getItem('quickBooksRealmId')}`);
  }

  //TBD
  getBankFeeds(realmId: string, accessToken: string): Observable<any[]> {
    return this.apiService.get<any[]>(`quickbooks/bankfeeds?realmId=${realmId}&accessToken=${accessToken}`);
  }
}
