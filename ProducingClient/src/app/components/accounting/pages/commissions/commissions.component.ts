import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatAccordion, MatExpansionModule } from '@angular/material/expansion';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatTooltipModule } from '@angular/material/tooltip';
import { RouterModule } from '@angular/router';
import { CommissionGroupDto } from 'src/DTOs/accounting/commissions/commissionGroupDto';
import { CommissionRowDto } from 'src/DTOs/accounting/commissions/commissionRowDto';
import { AccountingService } from '../../services/accounting.service';

@Component({
  selector: 'app-commissions',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterModule,
    MatAccordion,
    MatExpansionModule,
    MatIconModule,
    MatFormFieldModule,
    MatSelectModule,
    MatTableModule,
    MatCheckboxModule,
    MatButtonModule,
    MatDatepickerModule,
    MatInputModule,
    MatNativeDateModule,
    MatTooltipModule
  ],
  templateUrl: './commissions.component.html',
  styleUrl: './commissions.component.css'
})
export class CommissionsComponent implements OnInit {
  displayedColumns: string[] = [
    'documentNumber',
    'shipDate',
    'salesPerson',

    'totalSale',
    'totalCost',
    'commissionRate',
    'commissionAmount',


    'runningTotal',

    'customerName',

    'actions'
  ];
  // 'amountReceived',
  // 'isPaid',
  // 'paidDate',
  // 'grossProfit',
  // 'comment',
  allRows: CommissionRowDto[] = [];
  groupedCommissions: CommissionGroupDto[] = [];
  salesPeople: { id: string; name: string }[] = [];

  selectedSalesPersonId: string | null = null;
  // paidFilter: 'all' | 'paid' | 'unpaid' = 'all';
  fromDate: Date | null = null;
  toDate: Date | null = null;

  totalCommission = 0;
  paidCommission = 0;
  pendingCommission = 0;

  constructor(private accountingService: AccountingService) { }

  // ngOnInit(): void {
  //   //this.seedDummyData();
  //   this.extractSalesPeople();
  //   this.applyFilters();
  // }

  ngOnInit(): void {
    this.loadCommissions();
  }

  private loadCommissions(): void {
    this.accountingService.getCommissions().subscribe({
      next: (res) => {
        this.groupedCommissions = res;

        // flatten ONLY for filters + summary
        this.allRows = res.flatMap(g => g.rows);

        this.extractSalesPeople();
        this.applyFilters();
      },
      error: (err) => {
        console.error('Failed to load commissions', err);
      }
    });
  }

  private extractSalesPeople(): void {
    const map = new Map<string, string>();

    this.allRows.forEach(row => {
      if (!map.has(row.salesPersonId)) {
        map.set(row.salesPersonId, row.salesPersonName);
      }
    });

    this.salesPeople = Array.from(map.entries())
      .map(([id, name]) => ({ id, name }))
      .sort((a, b) => a.name.localeCompare(b.name));
  }

  private regroup(rows: CommissionRowDto[]): CommissionGroupDto[] {
    const map = new Map<string, CommissionGroupDto>();

    rows.forEach(row => {
      if (!map.has(row.salesPersonId)) {
        map.set(row.salesPersonId, {
          salesPersonId: row.salesPersonId,
          salesPersonName: row.salesPersonName,
          rows: [],
          totalCommission: 0
        });
      }

      const group = map.get(row.salesPersonId)!;
      group.rows.push(row);
      group.totalCommission += row.commissionAmount;
    });

    return Array.from(map.values()).sort((a, b) =>
      a.salesPersonName.localeCompare(b.salesPersonName)
    );
  }

  applyFilters(): void {
    let filtered = [...this.allRows];

    if (this.selectedSalesPersonId !== null) {
      filtered = filtered.filter(x => x.salesPersonId === this.selectedSalesPersonId);
    }

    if (this.fromDate) {
      const from = this.normalizeDate(this.fromDate);
      filtered = filtered.filter(x => this.normalizeDate(new Date(x.shipDate)) >= from);
    }

    if (this.toDate) {
      const to = this.normalizeDate(this.toDate);
      filtered = filtered.filter(x => this.normalizeDate(new Date(x.shipDate)) <= to);
    }

    // regroup AFTER filtering
    this.groupedCommissions = this.regroup(filtered);

    this.calculateSummary(filtered);
  }
  // applyFilters(): void {
  //   let filtered = [...this.allRows];

  //   if (this.selectedSalesPersonId !== null) {
  //     filtered = filtered.filter(x => x.salesPersonId === this.selectedSalesPersonId);
  //   }

  //   if (this.paidFilter === 'paid') {
  //     filtered = filtered.filter(x => x.isPaid);
  //   } else if (this.paidFilter === 'unpaid') {
  //     filtered = filtered.filter(x => !x.isPaid);
  //   }

  //   if (this.fromDate) {
  //     const from = this.normalizeDate(this.fromDate);
  //     filtered = filtered.filter(x => this.normalizeDate(new Date(x.shipDate)) >= from);
  //   }

  //   if (this.toDate) {
  //     const to = this.normalizeDate(this.toDate);
  //     filtered = filtered.filter(x => this.normalizeDate(new Date(x.shipDate)) <= to);
  //   }

  //   this.groupedCommissions = this.groupRows(filtered);
  //   this.calculateSummary(filtered);
  // }

  clearFilters(): void {
    this.selectedSalesPersonId = null;
    // this.paidFilter = 'all';
    this.fromDate = null;
    this.toDate = null;
    this.applyFilters();
  }

  // private groupRows(rows: CommissionRowDto[]): CommissionGroupDto[] {
  //   const groupsMap = new Map<string, CommissionRowDto[]>();

  //   const sortedRows = [...rows].sort((a, b) => {
  //     if (a.salesPersonName !== b.salesPersonName) {
  //       return a.salesPersonName.localeCompare(b.salesPersonName);
  //     }

  //     return new Date(a.shipDate).getTime() - new Date(b.shipDate).getTime();
  //   });

  //   sortedRows.forEach(row => {
  //     if (!groupsMap.has(row.salesPersonId)) {
  //       groupsMap.set(row.salesPersonId, []);
  //     }

  //     groupsMap.get(row.salesPersonId)!.push({ ...row });
  //   });

  //   const groups: CommissionGroupDto[] = [];

  //   groupsMap.forEach((groupRows, salesPersonId) => {
  //     let runningTotal = 0;

  //     const rowsWithRunningTotals = groupRows.map(row => {
  //       runningTotal += row.commissionAmount;

  //       return {
  //         ...row,
  //         runningTotal
  //       };
  //     });

  //     groups.push({
  //       salesPersonId,
  //       salesPersonName: rowsWithRunningTotals[0]?.salesPersonName ?? '',
  //       rows: rowsWithRunningTotals,
  //       totalCommission: rowsWithRunningTotals.reduce((sum, row) => sum + row.commissionAmount, 0)
  //     });
  //   });

  //   return groups.sort((a, b) => a.salesPersonName.localeCompare(b.salesPersonName));
  // }

  // private calculateSummary(rows: CommissionRowDto[]): void {
  //   this.totalCommission = rows.reduce((sum, row) => sum + row.commissionAmount, 0);
  //   this.paidCommission = rows
  //     .filter(row => row.isPaid)
  //     .reduce((sum, row) => sum + row.commissionAmount, 0);
  //   this.pendingCommission = rows
  //     .filter(row => !row.isPaid)
  //     .reduce((sum, row) => sum + row.commissionAmount, 0);
  // }
  private calculateSummary(rows: CommissionRowDto[]): void {
    this.totalCommission = rows.reduce((sum, row) => sum + row.commissionAmount, 0);

    this.paidCommission = 0;
    this.pendingCommission = this.totalCommission;
  }

  // private calculateGrossProfit(row: CommissionRowDto): number {
  //   return row.totalSale - row.totalCost;
  // }

  // private calculateCommission(row: CommissionRowDto): number {
  //   const grossProfit = this.calculateGrossProfit(row);
  //   return grossProfit * (row.commissionRate / 100);
  // }

  private normalizeDate(date: Date): number {
    return new Date(date.getFullYear(), date.getMonth(), date.getDate()).getTime();
  }

  getGroupOrderCountLabel(count: number): string {
    return count === 1 ? '1 order' : `${count} orders`;
  }

  onViewRow(row: CommissionRowDto): void {
    console.log('View commission row', row);
  }

  onEditRow(row: CommissionRowDto): void {
    console.log('Edit commission row', row);
  }
}

// private seedDummyData(): void {
//   this.allRows = [
//     {
//       orderId: 101,
//       documentNumber: 'W02947',
//       shipDate: '2026-03-10',
//       salesPersonId: '1',
//       salesPersonName: 'CSAM',
//       amountReceived: 0,
//       totalSale: 22907.50,
//       totalCost: 20525.00,
//       commissionRate: 50,
//       commissionAmount: 1191.25,
//       isPaid: false,
//       paidDate: null,
//       grossProfit: 2382.50,
//       customerId: 1001,
//       customerName: 'GARFREFOO',
//       comment: 'WO Posting'
//     },
//     {
//       orderId: 102,
//       documentNumber: 'W02853',
//       shipDate: '2026-02-12',
//       salesPersonId: '2',
//       salesPersonName: 'CSJR',
//       amountReceived: 65102.00,
//       totalSale: 65102.00,
//       totalCost: 50990.00,
//       commissionRate: 30,
//       commissionAmount: 4233.60,
//       isPaid: true,
//       paidDate: '2026-02-20',
//       grossProfit: 14112.00,
//       customerId: 1002,
//       customerName: 'SOUSPE',
//       comment: 'WO Posting'
//     },
//     {
//       orderId: 103,
//       documentNumber: 'W02918',
//       shipDate: '2026-02-27',
//       salesPersonId: '2',
//       salesPersonName: 'CSJR',
//       amountReceived: 96806.00,
//       totalSale: 96806.00,
//       totalCost: 75294.00,
//       commissionRate: 30,
//       commissionAmount: 6453.60,
//       isPaid: false,
//       paidDate: null,
//       grossProfit: 21512.00,
//       customerId: 1003,
//       customerName: 'FRELIN',
//       comment: 'WO Posting'
//     },
//     {
//       orderId: 104,
//       documentNumber: 'W02930',
//       shipDate: '2026-03-03',
//       salesPersonId: '2',
//       salesPersonName: 'CSJR',
//       amountReceived: 114733.30,
//       totalSale: 114733.30,
//       totalCost: 97636.00,
//       commissionRate: 30,
//       commissionAmount: 5129.19,
//       isPaid: false,
//       paidDate: null,
//       grossProfit: 17097.30,
//       customerId: 1003,
//       customerName: 'FRELIN',
//       comment: 'WO Posting'
//     },
//     {
//       orderId: 105,
//       documentNumber: 'W02837',
//       shipDate: '2026-02-05',
//       salesPersonId: '3',
//       salesPersonName: 'CSML',
//       amountReceived: 16768.50,
//       totalSale: 16768.50,
//       totalCost: 15180.00,
//       commissionRate: 50,
//       commissionAmount: 794.25,
//       isPaid: true,
//       paidDate: '2026-02-09',
//       grossProfit: 1588.50,
//       customerId: 1001,
//       customerName: 'GARFREFOO',
//       comment: 'WO Posting'
//     },
//     {
//       orderId: 106,
//       documentNumber: 'W02843',
//       shipDate: '2026-02-09',
//       salesPersonId: '3',
//       salesPersonName: 'CSML',
//       amountReceived: 6912.00,
//       totalSale: 6912.00,
//       totalCost: 6528.00,
//       commissionRate: 50,
//       commissionAmount: 192.00,
//       isPaid: false,
//       paidDate: null,
//       grossProfit: 384.00,
//       customerId: 1004,
//       customerName: 'PRESPRO',
//       comment: 'WO Posting'
//     },
//     {
//       orderId: 107,
//       documentNumber: 'W02937',
//       shipDate: '2026-03-03',
//       salesPersonId: '3',
//       salesPersonName: 'CSML',
//       amountReceived: 101892.20,
//       totalSale: 101892.20,
//       totalCost: 69153.00,
//       commissionRate: 50,
//       commissionAmount: 16369.60,
//       isPaid: false,
//       paidDate: null,
//       grossProfit: 32739.20,
//       customerId: 1002,
//       customerName: 'SOUSPE',
//       comment: 'WO Posting'
//     },
//     {
//       orderId: 108,
//       documentNumber: 'W02842',
//       shipDate: '2026-02-06',
//       salesPersonId: '4',
//       salesPersonName: 'JOSEPH',
//       amountReceived: 5535.60,
//       totalSale: 5535.60,
//       totalCost: 4704.00,
//       commissionRate: 30,
//       commissionAmount: 249.48,
//       isPaid: true,
//       paidDate: '2026-02-10',
//       grossProfit: 831.60,
//       customerId: 1005,
//       customerName: 'WESSKY',
//       comment: 'WO Posting'
//     },
//     {
//       orderId: 109,
//       documentNumber: 'W02903',
//       shipDate: '2026-02-21',
//       salesPersonId: '4',
//       salesPersonName: 'JOSEPH',
//       amountReceived: 100815.20,
//       totalSale: 100815.20,
//       totalCost: 79226.00,
//       commissionRate: 30,
//       commissionAmount: 6476.76,
//       isPaid: false,
//       paidDate: null,
//       grossProfit: 21589.20,
//       customerId: 1006,
//       customerName: 'F&S',
//       comment: 'WO Posting'
//     }
//   ];

//   this.allRows = this.allRows.map(row => ({
//     ...row,
//     grossProfit: row.grossProfit ?? this.calculateGrossProfit(row),
//     commissionAmount: row.commissionAmount ?? this.calculateCommission(row)
//   }));
// }