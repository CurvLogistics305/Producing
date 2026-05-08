export interface UpdateOrderStatusRequestDto {
    newStatusId: number;
    updatedByUserId: string;
    comment?: string;
}