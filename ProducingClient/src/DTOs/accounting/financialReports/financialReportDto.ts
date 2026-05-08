import { FinancialSummaryDto } from './financialSummaryDto';
import { SalesPerformanceRowDto } from './salesPerformanceRowDto';
import { CustomerPerformanceRowDto } from './customerPerformanceRowDto';
import { VendorSpendRowDto } from './vendorSpendRowDto';

export interface FinancialReportDto {
  summary: FinancialSummaryDto;
  salesPerformance: SalesPerformanceRowDto[];
  customerPerformance: CustomerPerformanceRowDto[];
  vendorSpend: VendorSpendRowDto[];
}
