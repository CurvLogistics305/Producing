export interface CreateVinDto {
    vinNumber: string;
    make: string;
    model: string;
    year: number;

    // Related entities by their IDs
    monetaryValueId: number;
    measurementIds: number[];
}