export interface CreateEmailDto {
    emailAddress: string;
    type: string;
    isPrimary: boolean;

    contactInfoId: number | null;
    customerId: number | null;
    carrierId: number | null;
}