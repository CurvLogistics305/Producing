import { ChangeDetectionStrategy, Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { SalesPersonSummaryDto } from 'src/DTOs/accounting/salesPeople/salesPersonSummaryDto';

@Component({
  selector: 'app-sp-summary',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, MatProgressSpinnerModule],
  templateUrl: './sp-summary.component.html',
  styleUrl: './sp-summary.component.css'
})
export class SpSummaryComponent {
  @Input() summary: SalesPersonSummaryDto | null = null;
  @Input() loading = false;

  marginClass(pct: number): string {
    if (pct >= 20) return 'badge-green';
    if (pct >= 10) return 'badge-amber';
    return 'badge-red';
  }
}
