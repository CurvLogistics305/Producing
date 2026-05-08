import { CurrencyPipe, DecimalPipe, NgIf } from '@angular/common';
import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-accounting-summary-widget',
  imports: [
    NgIf,
    DecimalPipe,
    CurrencyPipe
  ],
  templateUrl: './accounting-summary-widget.component.html',
  styleUrl: './accounting-summary-widget.component.css',
  standalone: true
})
export class AccountingSummaryWidgetComponent {
  @Input() variant: 'default' | 'success' | 'warning' | 'danger' = 'default';

  @Input() isMoney = false;

  @Input() title: string = '';
  @Input() value: string | number = '';
  @Input() icon?: string;

}