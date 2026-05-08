export interface GetScacDto {
    scacId: string;
    scacCode: string;
    deleted: boolean;
    active: boolean;
    createdOn: Date;
    lastUpdatedOn: Date;
}