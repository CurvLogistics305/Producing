export interface UpdatePayableRowDto {
  isPaid: boolean;
  checkNumber: string | null;
  paidDate: string | null;
  discount: number | null;
  amountPaid: number | null;
}
