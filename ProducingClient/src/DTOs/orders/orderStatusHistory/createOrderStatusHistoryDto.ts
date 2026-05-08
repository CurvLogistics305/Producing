export interface CreateOrderStatusHistoryDto {
    orderId: number;
    orderStatusId: number;
    //updatedOn: Date;
    updatedByUserId: string;

    comment?: string;
}