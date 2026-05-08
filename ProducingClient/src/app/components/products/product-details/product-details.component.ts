import { CommonModule, DatePipe } from '@angular/common';
import { Component, Input } from '@angular/core';
import { GetProductDto } from 'src/DTOs/products/getProductDto';

@Component({
  standalone: true,
  imports: [CommonModule],
  providers: [DatePipe],
  selector: 'app-product-details',
  templateUrl: './product-details.component.html',
  styleUrl: './product-details.component.css',
})
export class ProductDetailsComponent {
  @Input() product!: GetProductDto;
  sections = {
    overview: true,
    description: true,
    certifications: true,
    audit: true
  };

  constructor(private readonly datePipe: DatePipe) { }

  toggleSection(section: keyof typeof this.sections): void {
    this.sections[section] = !this.sections[section];
  }

  getDisplayValue(value: unknown, fallback = 'N/A'): string {
    if (value === null || value === undefined) {
      return fallback;
    }

    if (typeof value === 'string') {
      const trimmed = value.trim();
      return trimmed.length > 0 ? trimmed : fallback;
    }

    if (typeof value === 'boolean') {
      return value ? 'Yes' : 'No';
    }

    if (typeof value === 'number') {
      return Number.isFinite(value) ? `${value}` : fallback;
    }

    return `${value}`;
  }

  formatDate(value?: string | Date | null, fallback = 'N/A'): string {
    if (!value) {
      return fallback;
    }

    const date = value instanceof Date ? value : new Date(value);
    if (Number.isNaN(date.getTime()) || date.getFullYear() <= 1) {
      return fallback;
    }

    return this.datePipe.transform(date, 'medium') ?? fallback;
  }

  fullUserName(user?: { firstName?: string; lastName?: string; email?: string } | null, fallback?: string | null): string {
    if (user) {
      const name = [user.firstName, user.lastName].filter(Boolean).join(' ').trim();
      if (name) {
        return name;
      }

      if (user.email) {
        return user.email;
      }
    }

    return fallback && fallback.trim().length > 0 ? fallback : 'N/A';
  }

  getWeightLabel(): string {
    if (!this.product?.weight) {
      return 'N/A';
    }

    const weight = this.product.weight;
    const parts = [
      weight.weightType,
      weight.net != null ? `Net: ${weight.net} ${weight.unit}` : null,
      weight.gross != null ? `Gross: ${weight.gross} ${weight.unit}` : null,
      weight.amount != null ? `Amount: ${weight.amount}` : null
    ].filter(Boolean);

    return parts.join(' | ');
  }
}
