import { NgFor, NgIf, CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTooltipModule } from '@angular/material/tooltip';
import { Router } from '@angular/router';
import { GetAddressDto } from 'src/DTOs/contacts/address/getAddressDto';
import { GetCountryDto } from 'src/DTOs/contacts/country/getCountryDto';
import { GetEmailDto } from 'src/DTOs/contacts/email/getEmailDto';
import { GetOrderDto } from 'src/DTOs/orders/getOrderDto';
import { GetProductDto } from 'src/DTOs/products/getProductDto';
import { GetProductStatusDto } from 'src/DTOs/products/productStatus/getProductStatusDto';

@Component({
  selector: 'app-products-list-table',
  standalone: true,
  imports: [
    MatCardModule,
    NgFor,
    MatButtonModule,
    MatTooltipModule,
    NgIf,
    CommonModule
  ],
  templateUrl: './products-list-table.component.html',
  styleUrl: './products-list-table.component.css'
})
export class ProductsListTableComponent {
  @Input() products: Array<
    GetProductDto & {
      address?: GetAddressDto & { country?: GetCountryDto };
      status?: GetProductStatusDto;
      email?: GetEmailDto;
      orders?: GetOrderDto[];
    }
  > = [];
  @Input() viewMode: 'card' | 'table' = 'card'; // Default to 'card'
  constructor(private router: Router) { }

  // Navigate to customer details
  onProductClick(productId: number, name: string): void {
    this.router.navigate([
      '/products',

      this.formatNameForUrl(name),
      productId
    ]);
  }

  formatNameForUrl(name: string): string {
    return name.toUpperCase().replace(/\s+/g, '-');
  }
}
