import { NgIf } from '@angular/common';
import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { GetCurrencyDto } from 'src/DTOs/payments/currency/getCurrencyDto';
import { CreateValueDto } from 'src/DTOs/payments/value/createValueDto';
import { CurrencySelectorComponent } from './currency-selector/currency-selector.component';
import { CurrencyService } from 'src/services/components/payments/currency.service';

@Component({
  selector: 'app-value-selector',
  standalone: true,
  imports: [FormsModule, NgIf, CurrencySelectorComponent],
  templateUrl: './value-selector.component.html',
  styleUrl: './value-selector.component.css'
})
export class ValueSelectorComponent implements OnInit {
  @Output() valueSelected = new EventEmitter<CreateValueDto>();

  amount: number = 0;
  currencies: GetCurrencyDto[] = [];
  selectedCurrency: GetCurrencyDto | null = null;
  showCurrencySelector = true;

  constructor(
    private currencyService: CurrencyService,
    private toastr: ToastrService
  ) { }

  ngOnInit() {
    this.loadCurrencies();
  }

  loadCurrencies() {
    this.currencyService.getAllCurrencies().subscribe({
      next: (currencies) => {
        this.currencies = currencies;
      },
      error: () => this.toastr.error('Failed to load currencies')
    });
  }

  onCurrencySelected(currency: GetCurrencyDto) {
    this.selectedCurrency = currency;
    this.showCurrencySelector = false;
  }

  onCurrencyCreated(newCurrency: GetCurrencyDto) {
    this.currencies = [...this.currencies, newCurrency];
    this.selectedCurrency = newCurrency;
    this.showCurrencySelector = false;
  }

  // emitValue() {
  //   if (!this.isValid()) {
  //     this.toastr.error('Please enter a valid amount and select a currency');
  //     return;
  //   }

  //   this.valueSelected.emit({
  //     amount: this.amount,
  //     currencyId: this.selectedCurrency!.currencyId
  //   });
  // }
  emitValue() {
    if (!this.isValid()) {
      this.toastr.error('Please enter a valid amount and select a currency');
      return;
    }

    // Check if it's a newly created one (without ID)
    const isNew = !this.selectedCurrency!.currencyId || this.selectedCurrency!.currencyId <= 0;

    const dto: CreateValueDto = {
      amount: this.amount,
      ...(isNew
        ? { currency: { key: this.selectedCurrency!.key, value: this.selectedCurrency!.value } }
        : { currencyId: this.selectedCurrency!.currencyId })
    };

    this.valueSelected.emit(dto);
  }

  isValid(): boolean {
    return this.amount > 0 && !!this.selectedCurrency;
  }

  resetCurrencySelection() {
    this.selectedCurrency = null;
    this.showCurrencySelector = true;
  }
}