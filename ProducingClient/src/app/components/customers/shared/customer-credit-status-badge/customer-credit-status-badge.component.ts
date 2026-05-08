import { CommonModule } from '@angular/common';
import { Component, Input, OnChanges, SimpleChanges } from '@angular/core';
import { GetCustomerCreditStatusDto } from 'src/DTOs/customers/customerCredit/customerCreditStatus/getCustomerCreditStatusDto';

@Component({
  selector: 'app-customer-credit-status-badge',
  imports: [CommonModule],
  templateUrl: './customer-credit-status-badge.component.html',
  styleUrl: './customer-credit-status-badge.component.css'
})
export class CustomerCreditStatusBadgeComponent implements OnChanges {

  @Input() statusId!: number;
  @Input() statusList: GetCustomerCreditStatusDto[] = [];
  @Input() updatedOn?: string | Date | null;

  label = '';
  icon = '';
  cssClass = '';

  ngOnChanges(changes: SimpleChanges): void {
    this.mapStatus();
  }

  private mapStatus() {
    const status = this.statusList.find(s => s.customerCreditStatusId === this.statusId);
    this.label = status?.name ?? 'Unknown';

    switch (this.statusId) {
      case 1:
        this.cssClass = 'pending';
        this.icon = '⏳';
        break;
      case 2:
        this.cssClass = 'approved';
        this.icon = '✔️';
        break;
      case 3:
        this.cssClass = 'rejected';
        this.icon = '❌';
        break;
      default:
        this.cssClass = 'unknown';
        this.icon = '❔';
    }
  }

  get tooltip(): string {
    if (!this.updatedOn) return 'No recent updates';
    return `Last updated: ${new Date(this.updatedOn).toLocaleString()}`;
  }
  // @Input() statusId!: number | null;
  // @Input() statuses: GetCustomerCreditStatusDto[] = [];

  // get statusName(): string {
  //   if (!this.statusId) return '';
  //   const s = this.statuses.find(x => x.customerCreditStatusId === this.statusId);
  //   return s?.name ?? '';
  // }

  // get badgeClass(): string {
  //   switch (this.statusId) {
  //     case 1: return 'pending';
  //     case 2: return 'approved';
  //     case 3: return 'rejected';
  //     default: return 'pending';
  //   }
  // }
}
