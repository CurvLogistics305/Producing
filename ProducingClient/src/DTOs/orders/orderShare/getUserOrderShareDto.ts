export interface GetUserOrderShareDto {
    orderId: number;
    userId: string;

    orderCustomId?: string | null;
    poNumber?: number | null;
}