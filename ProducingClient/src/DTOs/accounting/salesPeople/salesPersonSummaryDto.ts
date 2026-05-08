import { SalesPersonPeriodRowDto } from './salesPersonPeriodRowDto';
import { SalesPersonCustomerRowDto } from './salesPersonCustomerRowDto';

export interface SalesPersonSummaryDto {
  revenue: number;
  cogs: number;
  grossProfit: number;
  grossMarginPct: number;
  commissionEarned: number;
  postedOrderCount: number;
  totalOrderCount: number;
  sharedOrderCount: number;
  periodBreakdown: SalesPersonPeriodRowDto[];
  topCustomers: SalesPersonCustomerRowDto[];
}
