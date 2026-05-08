export interface SendShipperConfirmationEmailDto {
  orderId: number;
  vendorCustomerId: number;
  vendorName: string;
  toEmails: string[];
  ccEmails: string[];
  message: string;
  documentInstanceId: number | null;
  replyToEmail: string | null;
}
