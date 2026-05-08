import { GetUserDto } from '../../user/getUserDto';

export type OrderAuditEventType = 'HeaderChanged' | 'LineChanged' | 'DocumentGenerated' | 'DocumentEmailed';

export interface GetOrderAuditLogDto {
  orderAuditLogId: number;
  orderId: number;
  userId: string;
  user?: GetUserDto | null;
  eventType: OrderAuditEventType;
  entityLabel?: string | null;
  entityId?: number | null;
  fieldName?: string | null;
  oldValue?: string | null;
  newValue?: string | null;
  description?: string | null;
  createdAt: string;
}
