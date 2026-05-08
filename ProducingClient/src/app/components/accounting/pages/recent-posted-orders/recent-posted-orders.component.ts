import { Component, OnInit } from '@angular/core';
import { RecentPostedOrderDto } from 'src/DTOs/accounting/recentPostedOrderDto';
import { AccountingService } from '../../services/accounting.service';
import { CommonModule, DecimalPipe, NgFor } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-recent-posted-orders',
  imports: [
    CommonModule,
    FormsModule,
    NgFor,
    DecimalPipe
  ],
  templateUrl: './recent-posted-orders.component.html',
  styleUrl: './recent-posted-orders.component.css',
  standalone: true
})
export class RecentPostedOrdersComponent implements OnInit {

  orders: RecentPostedOrderDto[] = [];

  constructor(private accountingService: AccountingService) { }

  ngOnInit(): void {
    this.accountingService.getRecentPostedOrders()
      .subscribe(data => this.orders = data);
  }

}