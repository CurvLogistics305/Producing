import { CommonModule, NgClass, NgFor, NgIf } from '@angular/common';
import { Component, Input, OnInit } from '@angular/core';
import { GetAddressDto } from 'src/DTOs/contacts/address/getAddressDto';
import { GetEmailDto } from 'src/DTOs/contacts/email/getEmailDto';
import { GetCustomerStatusDto } from 'src/DTOs/customers/customerStatus/getCustomerStatusDto';
import { GetCustomerDto } from 'src/DTOs/customers/getCustomerDto';

@Component({
  selector: 'app-customer-header',
  standalone: true,
  imports: [
    CommonModule,
    NgClass,
    NgFor,
    NgIf
  ],
  templateUrl: './customer-header.component.html',
  styleUrl: './customer-header.component.css',
})
export class CustomerHeaderComponent {
  @Input() customer: GetCustomerDto | null = null;
  @Input() customerStatus: GetCustomerStatusDto | null = null;
  @Input() customerEmail: GetEmailDto | null = null;
  @Input() addresses: GetAddressDto[] = [];

  get hasAvatar(): boolean {
    return !!this.customer?.imageUrl && this.customer.imageUrl.trim().length > 0;
  }

  get initials(): string {
    const name = (this.customer?.name ?? '').trim();
    if (!name) return '';
    const parts = name.split(/\s+/).filter(Boolean);
    const a = parts[0]?.[0] ?? '';
    const b = parts.length > 1 ? (parts[parts.length - 1]?.[0] ?? '') : (parts[0]?.[1] ?? '');
    return (a + b).toUpperCase();
  }

  /** Any status name works. Generates a stable class like: status-hash-3 */
  get statusClass(): string {
    const name = (this.customerStatus?.statusName ?? '').trim();
    if (!name) return 'status-default';
    const idx = this.hashToIndex(name, 8); // 8 styles in CSS
    return `status-hash-${idx}`;
  }

  get statusLabel(): string {
    return this.customerStatus?.statusName?.trim() || '—';
  }

  private hashToIndex(input: string, modulo: number): number {
    // deterministic small hash → [0..modulo-1]
    let hash = 0;
    for (let i = 0; i < input.length; i++) {
      hash = (hash * 31 + input.charCodeAt(i)) >>> 0;
    }
    return hash % modulo;
  }
}
