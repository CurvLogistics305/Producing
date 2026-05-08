import { Component, OnInit } from '@angular/core';
import { QuickBooksInvoice } from 'src/models/quickBooks/quickbooks-invoice';
import { QuickBooksService } from 'src/services/quickbooks/quickbooks.service';

@Component({
  selector: 'app-invoices',
  templateUrl: './invoices.component.html',
  styleUrls: ['./invoices.component.css']
})
export class InvoicesComponent implements OnInit {
  invoices?: QuickBooksInvoice[];

  constructor(private quickBooksService: QuickBooksService) { }

  ngOnInit(): void {
    const realmId = 'YOUR_REALM_ID';
    const accessToken = 'YOUR_ACCESS_TOKEN';

    this.quickBooksService.getInvoices(realmId, accessToken).subscribe(
      (data: QuickBooksInvoice[]) => {
        this.invoices = data;
      },
      (error) => {
        console.error('Error fetching invoices', error);
      }
    );
  }
}
