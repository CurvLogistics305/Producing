export interface GetCommissionDto {
  commissionId: number;
  commissionUserId: number;
  commissionValue: number; //Commission amount in percentage. For example, if commission is 10%, then set commission to 10
  customerId: number;
  deleted: boolean;
}
