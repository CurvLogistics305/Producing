export interface UpdateReceivableRowDto {
  isReceived: boolean;
  receivedCheckNumber: string | null;
  receivedDate: string | null;
  receivedDiscount: number | null;
}
