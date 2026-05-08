import { CommonModule, CurrencyPipe, NgIf } from '@angular/common';
import { Component, EventEmitter, Input, OnChanges, Output, SimpleChanges } from '@angular/core';
import { BalanceValidationResult } from 'src/DTOs/customers/customerCredit/creditBalance/balanceValidationResult';
import { GetCustomerBalanceDto } from 'src/DTOs/customers/customerCredit/creditBalance/getCustomerBalanceDto';
import { CustomerService } from 'src/services/components/customers/customer.service';

@Component({
  standalone: true,
  selector: 'app-buyer-balance-summary',
  imports: [
    NgIf,
    CurrencyPipe,
    CommonModule
  ],
  templateUrl: './buyer-balance-summary.component.html',
  styleUrl: './buyer-balance-summary.component.css'
})
export class BuyerBalanceSummaryComponent implements OnChanges {
  
  @Input() customerId!: number;
  @Input() orderTotal!: number;

  @Output()
  affordabilityChanged = new EventEmitter<BalanceValidationResult>();

  customerBalance?: GetCustomerBalanceDto;
  validation?: BalanceValidationResult;

  loading = false;
  error?: string;

  constructor(private customerService: CustomerService) { }

  //V1
  // ngOnChanges(): void {
  //   if (!this.customerId) {
  //     this.clearState();
  //     return;
  //   }

  //   this.loadBalanceOnly();

  //   if (this.orderTotal <= 0) {
  //     this.validation = undefined;

  //     // Optional: emit a neutral affordability
  //     this.affordabilityChanged.emit({
  //       canAfford: true,
  //       currentBalance: this.customerBalance?.balance ?? 0,
  //       requiredAmount: 0,
  //       remainingBalance: this.customerBalance?.balance ?? 0,
  //       message: undefined
  //     });

  //     return;
  //   }
  // }

  ngOnChanges(changes: SimpleChanges): void {

    // If customer changes → reload balance
    if (changes['customerId']) {

      if (!this.customerId) {
        this.clearState();
        return;
      }

      this.loadBalanceOnly();
    }

    // If order total changes → revalidate affordability
    if (changes['orderTotal'] && this.customerBalance) {

      if (this.orderTotal <= 0) {

        this.validation = undefined;

        this.affordabilityChanged.emit({
          canAfford: true,
          currentBalance: this.customerBalance.balance,
          requiredAmount: 0,
          remainingBalance: this.customerBalance.balance,
          message: undefined
        });

        return;
      }

      this.validateAffordability();
    }
  }

  private loadBalanceOnly(): void {
    this.loading = true;
    this.customerService.getBalance(this.customerId).subscribe({
      next: balance => {
        this.customerBalance = balance;
        this.loading = false;

        if (this.orderTotal > 0) {
          this.validateAffordability();
        }
      },
      error: () => {
        this.loading = false;
        this.error = 'Unable to load customer balance.';
      }
    });
  }

  private validateAffordability(): void {
    if (!this.customerBalance || this.orderTotal <= 0) return;

    this.customerService
      .canAfford(this.customerId, this.orderTotal)
      .subscribe(result => {
        this.validation = result;

        this.affordabilityChanged.emit(result);
      });
  }

  private clearState(): void {
    this.customerBalance = undefined;
    this.validation = undefined;
    this.error = undefined;
  }

  get remainingBalance(): number | null {
    if (!this.customerBalance) return null;
    return this.customerBalance.balance - this.orderTotal;
  }
}