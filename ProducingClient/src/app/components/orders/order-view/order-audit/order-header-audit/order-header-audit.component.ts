import { Component, Input, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { GetOrderAuditLogDto } from 'src/DTOs/orders/orderAuditLog/getOrderAuditLogDto';
import { OrderAuditLogService } from 'src/services/components/orders/order-audit-log.service';

@Component({
  selector: 'app-order-header-audit',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './order-header-audit.component.html',
  styleUrl: './order-header-audit.component.css'
})
export class OrderHeaderAuditComponent implements OnInit {
  @Input() orderId!: number;

  logs: GetOrderAuditLogDto[] = [];
  loading = true;

  constructor(private auditLogService: OrderAuditLogService) {}

  ngOnInit(): void {
    this.load();
  }

  refresh(): void {
    this.load();
  }

  private load(): void {
    this.loading = true;
    this.auditLogService.getByOrderId(this.orderId).subscribe({
      next: (all) => {
        this.logs = all.filter(l => l.eventType === 'HeaderChanged' && l.entityLabel !== 'Phyto/Customs');
        this.loading = false;
      },
      error: () => { this.loading = false; }
    });
  }
}
