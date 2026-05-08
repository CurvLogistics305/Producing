export interface SalesPersonCustomerRowDto {
  customerId: number | null;
  customerName: string;
  orderCount: number;
  revenue: number;
  grossProfit: number;
  grossMarginPct: number;
}
