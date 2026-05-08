export interface UpdateAddressDto {
    line1: string;
    line2: string;
    city: string;
    state: string;
    zip: string;
    lon?: number;
    lat?: number;
    type: string;
    isPrimary: boolean;

    countryId: number | null;

    // contactInfoId: number | null;
    // customerId: number | null;
    // carrierId: number | null;
}