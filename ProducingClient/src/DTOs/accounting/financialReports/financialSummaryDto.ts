import { PeriodPnlRowDto } from './periodPnlRowDto';

export interface FinancialSummaryDto {
  totalRevenue: number;
  totalCOGS: number;
  grossProfit: number;
  grossMarginPct: number;
  orderCount: number;
  totalReceivables: number;
  totalCollected: number;
  totalPayables: number;
  totalPaid: number;
  periodBreakdown: PeriodPnlRowDto[];
}
