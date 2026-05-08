import { Component, Input, ViewChild } from '@angular/core';
import { MatTabsModule } from '@angular/material/tabs';
import { OrderDocumentAuditComponent } from './order-document-audit/order-document-audit.component';
import { OrderHeaderAuditComponent } from './order-header-audit/order-header-audit.component';
import { OrderLineAuditComponent } from './order-line-audit/order-line-audit.component';
import { OrderPhytoCustomsComponent } from './order-phyto-customs/order-phyto-customs.component';

@Component({
  selector: 'app-order-audit',
  standalone: true,
  imports: [
    MatTabsModule,
    OrderDocumentAuditComponent,
    OrderHeaderAuditComponent,
    OrderLineAuditComponent,
    OrderPhytoCustomsComponent
  ],
  templateUrl: './order-audit.component.html',
  styleUrl: './order-audit.component.css'
})
export class OrderAuditComponent {
  @Input() orderId!: number;

  @ViewChild(OrderDocumentAuditComponent) private docAudit!: OrderDocumentAuditComponent;
  @ViewChild(OrderHeaderAuditComponent) private headerAudit!: OrderHeaderAuditComponent;
  @ViewChild(OrderLineAuditComponent) private lineAudit!: OrderLineAuditComponent;

  refresh(): void {
    this.docAudit?.refresh();
    this.headerAudit?.refresh();
    this.lineAudit?.refresh();
  }
}
