import { Component } from '@angular/core';
import { AccountingDashboardComponent } from './pages/accounting-dashboard/accounting-dashboard.component';

@Component({
  selector: 'app-accounting',
  imports: [
    AccountingDashboardComponent
  ],
  templateUrl: './accounting.component.html',
  styleUrl: './accounting.component.css',
  standalone: true
})
export class AccountingComponent {

}
