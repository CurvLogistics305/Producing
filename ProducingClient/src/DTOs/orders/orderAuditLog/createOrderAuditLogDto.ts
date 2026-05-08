import { OrderAuditEventType } from './getOrderAuditLogDto';

export interface CreateOrderAuditLogDto {
  orderId: number;
  userId: string;
  eventType: OrderAuditEventType;
  entityLabel?: string | null;
  entityId?: number | null;
  fieldName?: string | null;
  oldValue?: string | null;
  newValue?: string | null;
  description?: string | null;
}
