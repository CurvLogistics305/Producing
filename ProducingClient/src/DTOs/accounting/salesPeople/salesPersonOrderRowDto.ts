export interface SalesPersonOrderRowDto {
  orderId: number;
  legacyPO: number | null;
  customerName: string;
  shipDate: string | null;
  statusName: string;
  statusId: number;
  revenue: number;
  cogs: number;
  grossProfit: number;
}
