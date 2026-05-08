export interface UpdateVinDto {
    vinNumber: string;
    make: string;
    model: string;
    year: number;

    // Related entities by their IDs
    monetaryValueId: number;
}