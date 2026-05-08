export interface GetVinDto {
    vinId: number;
    vinNumber: string;
    make: string;
    model: string;
    year: number;

    // Related entities by their IDs
    monetaryValueId: number;
    measurementIds: number[];
}