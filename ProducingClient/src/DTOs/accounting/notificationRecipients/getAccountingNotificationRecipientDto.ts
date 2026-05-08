export interface GetAccountingNotificationRecipientDto {
  recipientId: number;
  email: string;
  displayName: string | null;
  userId: string | null;
  isActive: boolean;
  createdAt: string;
}
