export interface UpdatePhoneDto {
    number: string;
    extension?: string;
    type?: string;
    isPrimary: boolean;

    countryId: number | null;

    // contactInfoId: number | null;
    // customerId: number | null;
    // carrierId: number | null;
}
