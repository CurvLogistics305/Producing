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
  selector: 'app-products-list-card',
  standalone: true,
  imports: [
    MatCardModule,
    NgFor,
    MatButtonModule,
    MatTooltipModule,
    NgIf,
    CommonModule
  ],
  templateUrl: './products-list-card.component.html',
  styleUrl: './products-list-card.component.css'
})
export class ProductsListCardComponent {
  @Input() products: Array<
    GetProductDto & {
      address?: GetAddressDto & { country?: GetCountryDto };
      status?: GetProductStatusDto;
      email?: GetEmailDto;
      orders?: GetOrderDto[];
    }
  > = [];

  constructor(private router: Router) { }

  // Navigate to product details
  onProductClick(productId: number, name: string): void {
    this.router.navigate([
      '/products',

      this.formatNameForUrl(name),
      productId,
    ]);
  }

  formatNameForUrl(name: string): string {
    return name.toUpperCase().replace(/\s+/g, '-');
  }
}
