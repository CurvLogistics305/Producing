export interface UpdateOrderStatusHistoryDto {
    orderId: number;
    orderStatusId: number;
    //updatedOn: Date;
    updatedByUserId: string;

    comment?: string;
}