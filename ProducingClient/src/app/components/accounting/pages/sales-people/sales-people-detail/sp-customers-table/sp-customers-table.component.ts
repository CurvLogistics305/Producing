import { ChangeDetectionStrategy, Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { SalesPersonCustomerRowDto } from 'src/DTOs/accounting/salesPeople/salesPersonCustomerRowDto';

@Component({
  selector: 'app-sp-customers-table',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, MatTableModule],
  templateUrl: './sp-customers-table.component.html',
  styleUrl: './sp-customers-table.component.css'
})
export class SpCustomersTableComponent {
  @Input() rows: SalesPersonCustomerRowDto[] = [];
  @Input() loading = false;

  cols = ['rank', 'customer', 'orders', 'revenue', 'grossProfit', 'margin'];

  marginClass(pct: number): string {
    if (pct >= 20) return 'badge-green';
    if (pct >= 10) return 'badge-amber';
    return 'badge-red';
  }
}
