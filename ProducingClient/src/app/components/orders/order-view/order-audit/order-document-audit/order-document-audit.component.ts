import { Component, Input, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { GetOrderAuditLogDto } from 'src/DTOs/orders/orderAuditLog/getOrderAuditLogDto';
import { OrderAuditLogService } from 'src/services/components/orders/order-audit-log.service';

@Component({
  selector: 'app-order-document-audit',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './order-document-audit.component.html',
  styleUrl: './order-document-audit.component.css'
})
export class OrderDocumentAuditComponent implements OnInit {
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
        this.logs = all.filter(l =>
          l.eventType === 'DocumentGenerated' || l.eventType === 'DocumentEmailed'
        );
        this.loading = false;
      },
      error: () => { this.loading = false; }
    });
  }
}
