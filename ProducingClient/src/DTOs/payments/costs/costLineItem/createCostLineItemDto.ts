export interface CreateCostLineItemDto {
  type: string;
  code?: string;
  rateQualifier?: string;
  amount: number;
  qty: number;
  price: number;
  billable: boolean;
  notes?: string;
  costId: number;
}
