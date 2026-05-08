import { Component, OnInit, ViewChild } from '@angular/core';
import { MatTabsModule } from '@angular/material/tabs';
import { OrderDetailsComponent } from './order-details/order-details.component';
import { OrderDocumentsComponent } from './order-documents/order-documents.component';
import { OrderStatusHistoryComponent } from './order-status-history/order-status-history.component';
import { OrderAuditComponent } from './order-audit/order-audit.component';
import { ActivatedRoute } from '@angular/router';
import { GetOrderDto } from 'src/DTOs/orders/getOrderDto';
import { OrderService } from 'src/services/components/orders/order.service';
import { NgIf } from '@angular/common';

const AUDIT_TAB_INDEX = 3;

@Component({
  selector: 'app-order-view',
  standalone: true,
  imports: [
    NgIf,
    MatTabsModule,
    OrderDetailsComponent,
    OrderDocumentsComponent,
    OrderStatusHistoryComponent,
    OrderAuditComponent,
  ],
  templateUrl: './order-view.component.html',
  styleUrl: './order-view.component.css',
})
export class OrderViewComponent implements OnInit {
  orderId!: number;
  order: GetOrderDto | null = null;
  loading = true;
  selectedTabIndex = 0;

  @ViewChild('orderDocs') orderDocs!: OrderDocumentsComponent;
  @ViewChild('orderAudit') orderAudit!: OrderAuditComponent;

  constructor(
    private route: ActivatedRoute,
    private orderService: OrderService
  ) {
    this.orderId = Number(this.route.snapshot.paramMap.get('id'));
  }

  ngOnInit(): void {
    this.loadOrder();
  }

  onTabChanged(index: number): void {
    if (index === AUDIT_TAB_INDEX) {
      this.orderAudit?.refresh();
    }
  }

  onOrderStatusChanged() {
    this.loadOrder();
    this.orderDocs?.refreshDocuments();
    this.orderAudit?.refresh();
  }

  onDocumentCreated() {
    this.orderDocs?.refreshDocuments();
    this.orderAudit?.refresh();
  }

  loadOrder() {
    this.loading = true;
    this.orderService.getOrderById(this.orderId).subscribe({
      next: (res) => {
        this.order = res;
        this.loading = false;

        // if (this.orderDocs) {
        //   this.orderDocs.refreshDocuments();
        // }
      },
      error: () => {
        this.order = null;
        this.loading = false;
      }
    });
  }

  refreshDocuments() {
    this.orderDocs?.refreshDocuments();
  }
}

// TODO: call documentInstanceService.getByOrder(orderId)