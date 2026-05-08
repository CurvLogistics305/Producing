import { Component, OnInit } from '@angular/core';
import { AccountingSummaryWidgetComponent } from '../../components/accounting-summary-widget/accounting-summary-widget.component';
import { AccountingDashboardDto } from 'src/DTOs/accounting/accountingDashboardDto';
import { AccountingService } from '../../services/accounting.service';
import { CommonModule, NgIf } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RecentPostedOrdersComponent } from '../recent-posted-orders/recent-posted-orders.component';
import { Router } from '@angular/router';

@Component({
  selector: 'app-accounting-dashboard',
  imports: [
    CommonModule,
    FormsModule,
    NgIf,
    AccountingSummaryWidgetComponent,
    RecentPostedOrdersComponent
  ],
  templateUrl: './accounting-dashboard.component.html',
  styleUrl: './accounting-dashboard.component.css',
  standalone: true
})
export class AccountingDashboardComponent implements OnInit {

  dashboard: AccountingDashboardDto | null = null;

  constructor(private accountingService: AccountingService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.accountingService.getDashboard()
      .subscribe(data => {
        this.dashboard = data;
      });
  }

  refresh() {
    this.accountingService.refreshDashboard().subscribe(data => {
      this.dashboard = data;
    });
  }

  goToArAging() {
    this.router.navigate(['/accounting/ar-aging']);
  }

  goToApAging() {
    this.router.navigate(['/accounting/ap-aging']);
  }

  goToPostedOrders() {
    this.router.navigate(['/orders'], {
      queryParams: { orderStatusId: 6 }
    });
  }

  goToPaidOrders() {
    this.router.navigate(['/orders'], {
      queryParams: { isReceived: true }
    });
  }
}