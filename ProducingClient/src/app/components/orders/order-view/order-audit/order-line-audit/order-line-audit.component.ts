import { Component, Input, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { GetOrderAuditLogDto } from 'src/DTOs/orders/orderAuditLog/getOrderAuditLogDto';
import { OrderAuditLogService } from 'src/services/components/orders/order-audit-log.service';

interface LineGroup {
  label: string;
  entries: GetOrderAuditLogDto[];
}

@Component({
  selector: 'app-order-line-audit',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './order-line-audit.component.html',
  styleUrl: './order-line-audit.component.css'
})
export class OrderLineAuditComponent implements OnInit {
  @Input() orderId!: number;

  groups: LineGroup[] = [];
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
        const lineEntries = all.filter(l => l.eventType === 'LineChanged');
        this.groups = this.groupByLabel(lineEntries);
        this.loading = false;
      },
      error: () => { this.loading = false; }
    });
  }

  private groupByLabel(entries: GetOrderAuditLogDto[]): LineGroup[] {
    const map = new Map<string, GetOrderAuditLogDto[]>();

    for (const entry of entries) {
      const label = entry.entityLabel ?? 'Unknown';
      if (!map.has(label)) map.set(label, []);
      map.get(label)!.push(entry);
    }

    return Array.from(map.entries()).map(([label, ents]) => ({ label, entries: ents }));
  }
}
