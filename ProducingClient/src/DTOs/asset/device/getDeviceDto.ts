export interface GetDeviceDto {
    deviceId: string;
    customId: string;
    createdOn: Date;
    lastUpdatedOn: Date;
    deleted: boolean;
}