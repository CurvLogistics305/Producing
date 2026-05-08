import { GetCostLineItemDto } from "./costLineItem/getCostLineItemDto";

export interface GetCostDto {
  costId: number;
  type: string;
  notes: string;
  subTotal: number;
  // totalTax: number;
  amount: number;
  totalAmount: number;
  billable: boolean;
  description: string;
  costLineItems: GetCostLineItemDto[];
}
