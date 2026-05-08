export interface CreateCostDto {
  type: string;
  notes?: string;
  subTotal?: number;
  // totalTax?: number;
  amount: number;
  totalAmount?: number;
  billable: boolean;
  description: string;
  costLineItemIds?: number[];
}
