import { NgIf, NgFor } from "@angular/common";
import { Component, Output, EventEmitter, Input } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { CreateCurrencyDto } from "src/DTOs/payments/currency/createCurrencyDto";
import { GetCurrencyDto } from "src/DTOs/payments/currency/getCurrencyDto";

@Component({
  selector: 'app-currency-selector',
  standalone: true,
  imports: [FormsModule, NgIf, NgFor],
  templateUrl: './currency-selector.component.html',
  styleUrl: './currency-selector.component.css'
})
export class CurrencySelectorComponent {
  @Input() currencies: GetCurrencyDto[] = [];
  @Output() currencySelected = new EventEmitter<GetCurrencyDto>();
  @Output() currencyCreated = new EventEmitter<GetCurrencyDto>();

  selectedCurrency: GetCurrencyDto | null = null;
  newCurrency: CreateCurrencyDto = { key: '', value: '' };
  isCreatingNew = false;

  onCurrencyChange() {
    if (this.selectedCurrency) {
      this.currencySelected.emit(this.selectedCurrency);
    }
  }

  createNewCurrency() {
    if (!this.newCurrency.key || !this.newCurrency.value) {
      return;
    }

    this.currencyCreated.emit({
      currencyId: -1, // Temporary ID
      key: this.newCurrency.key,
      value: this.newCurrency.value
    });

    // Reset form
    this.newCurrency = { key: '', value: '' };
    this.isCreatingNew = false;
  }
}