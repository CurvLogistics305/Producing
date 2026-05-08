export interface CreateDeliveryDateDto {
    date: Date;
    timeZone: string;
    hasTime: boolean;
    deliveryId: number;
}