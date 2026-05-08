import { Component, OnInit } from '@angular/core';
import { QuickBooksService } from 'src/services/quickbooks/quickbooks.service';
import { QuickBooksTokenService } from './../../../../../services/quickbooks/quickbooks-token.service';
import { QuickBooksCustomer } from 'src/models/quickBooks/quickbooks-customer';
import { QuickBooksInvoice } from 'src/models/quickBooks/quickbooks-invoice';
import { QuickBooksPayment } from 'src/models/quickBooks/quickbooks-payment';
import { NgFor } from '@angular/common';

@Component({
  selector: 'app-quickbooks',
  templateUrl: './quickbooks.component.html',
  styleUrls: ['./quickbooks.component.css'],
  standalone: true,
  imports: [
    NgFor
  ]
})
export class QuickbooksComponent implements OnInit {
  invoices!: QuickBooksInvoice[];
  customers!: QuickBooksCustomer[];
  payments: QuickBooksPayment[] = [];
  //TBD NOTE: This is a placeholder for bank feeds.
  bankFeeds: any[] = [];

  constructor(
    private quickBooksService: QuickBooksService,
    private quickBooksTokenService: QuickBooksTokenService
  ) { }

  ngOnInit(): void {
    this.initializeQuickBooksIntegration();
  }

  private initializeQuickBooksIntegration(): void {
    const realmId = this.quickBooksTokenService.getRealmId();
    const accessToken = this.quickBooksTokenService.getToken();

    if (realmId && accessToken) {
      this.checkAndRefreshTokenIfNeeded(realmId, accessToken);
    } else {
      this.authorizeQuickBooks();
    }
  }

  private checkAndRefreshTokenIfNeeded(realmId: string, accessToken: string): void {
    this.quickBooksTokenService.validateToken(accessToken).subscribe(
      (valid: boolean) => {
        if (valid) {
          this.fetchData(realmId, accessToken);
        } else {
          this.refreshTokenAndFetchData();
        }
      },
      (error) => {
        console.error('Error validating token', error);
        this.refreshTokenAndFetchData();
      }
    );
  }

  private fetchData(realmId: string, accessToken: string): void {
    this.fetchInvoices(realmId, accessToken);
    this.fetchCustomers(realmId, accessToken);
    this.fetchPayments(realmId, accessToken);
  }

  private fetchInvoices(realmId: string, accessToken: string): void {
    this.quickBooksService.getInvoices(realmId, accessToken).subscribe(
      (data: QuickBooksInvoice[]) => {
        console.log('Invoices:', data);
        this.invoices = data;
        //console.log('ALLO', this.invoices);
      },
      (error) => this.handleFetchError(error, 'invoices')
    );
  }

  private fetchCustomers(realmId: string, accessToken: string): void {
    this.quickBooksService.getCustomers(realmId, accessToken).subscribe(
      (data: QuickBooksCustomer[]) => {
        console.log('Customers:', data);
        this.customers = data;
      },
      (error) => this.handleFetchError(error, 'customers')
    );
  }

  private fetchPayments(realmId: string, accessToken: string): void {
    this.quickBooksService.getPayments(realmId, accessToken).subscribe(
      (data: QuickBooksPayment[]) => {
        console.log('Payments:', data);
        this.payments = data;
      },
      (error) => this.handleFetchError(error, 'payments')
    );
  }

  private authorizeQuickBooks(): void {
    this.quickBooksService.getAuthorizationUrl().subscribe(
      (authorizationUrl: string) => this.openAuthorizationPopup(authorizationUrl),
      (error) => console.error('Error initiating QuickBooks authorization', error)
    );
  }

  private openAuthorizationPopup(authorizationUrl: string): void {
    const width = 600;
    const height = 600;
    const left = (window.screen.width / 2) - (width / 2);
    const top = (window.screen.height / 2) - (height / 2);

    const authWindow = window.open(
      authorizationUrl,
      'QuickBooks Authorization',
      `width=${width},height=${height},top=${top},left=${left}`
    );

    const authCheckInterval = setInterval(() => {
      if (authWindow && authWindow.closed) {
        clearInterval(authCheckInterval);
        this.fetchInitialTokens();
      }
    }, 1000);
  }

  private fetchInitialTokens(): void {
    this.quickBooksService.getInitialTokens().subscribe(
      (data: { realmId: string, accessToken: string, refreshToken: string }) => {
        this.quickBooksTokenService.setRealmId(data.realmId);
        this.quickBooksTokenService.setToken(data.accessToken);
        this.quickBooksTokenService.setRefreshToken(data.refreshToken);
        this.fetchData(data.realmId, data.accessToken);
      },
      (error) => console.error('Error fetching initial tokens', error)
    );
  }

  private refreshTokenAndFetchData(): void {
    const refreshToken = this.quickBooksTokenService.getRefreshToken();
    if (refreshToken) {
      this.quickBooksTokenService.refreshToken(refreshToken).subscribe(
        (data: { accessToken: string }) => {
          this.quickBooksTokenService.setToken(data.accessToken);
          const realmId = this.quickBooksTokenService.getRealmId();
          if (realmId) {
            this.fetchData(realmId, data.accessToken);
          }
        },
        (error) => console.error('Error refreshing token', error)
      );
    } else {
      console.error('No refresh token available');
    }
  }

  private handleFetchError(error: any, type: string): void {
    console.error(`Error fetching ${type}`, error);
    if (error.status === 401) {
      this.refreshTokenAndFetchData();
    }
  }

  //TBD
  // Uncomment if you want to fetch bank feeds
  // fetchBankFeeds(realmId: string, accessToken: string): void {
  //   this.quickBooksService.getBankFeeds(realmId, accessToken).subscribe(
  //     (data: any[]) => {
  //       this.bankFeeds = data;
  //     },
  //     (error) => {
  //       console.error('Error fetching bank feeds', error);
  //       if (error.status === 401) {
  //         this.refreshTokenAndFetchData('bankFeeds');
  //       }
  //     }
  //   );
  // }
}
