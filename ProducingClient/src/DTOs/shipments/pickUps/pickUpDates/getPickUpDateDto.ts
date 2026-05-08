export interface GetPickUpDateDto {
    pickUpDateId: number;
    date: Date;
    timeZone: string;
    hasTime: boolean;
    pickUpId: number;
}