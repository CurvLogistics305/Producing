export interface GetDeliveryDateDto {
    deliveryDateId: number;
    date: Date;
    timeZone: string;
    hasTime: boolean;
    deliveryId: number;
}