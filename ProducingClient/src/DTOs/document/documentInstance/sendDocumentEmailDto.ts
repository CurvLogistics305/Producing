export interface SendDocumentEmailDto {
  toEmails: string[];
  ccEmails: string[];
  message: string;
  replyToEmail: string | null;
}
