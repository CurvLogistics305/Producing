export interface SalesPersonOrderQueryParameters {
  userId?: string;
  scope: 'created' | 'shared';
  statusId?: number | null;
  dateFrom?: string | null;
  dateTo?: string | null;
  pageNumber: number;
  pageSize: number;
  sortBy?: string;
  sortDirection?: string;
}
