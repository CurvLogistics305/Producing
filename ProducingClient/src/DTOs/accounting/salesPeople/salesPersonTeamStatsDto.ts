export interface SalesPersonTeamStatsDto {
  salesPersonId: string;
  salesPersonName: string;
  totalOrderCount: number;
  activeOrderCount: number;
  voidedCount: number;
  cancelledCount: number;
  lossRatePct: number;
  aloneOrderCount: number;
  participatingOrderCount: number;
}
