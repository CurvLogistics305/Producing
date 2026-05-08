export interface UpdateDeliveryDateDto {
    date: Date;
    timeZone: string;
    hasTime: boolean;
    deliveryId: number;
}