export interface CreateBusinessClaimDto {
    claimName: string;
    description: string;
    faxNumber: string;
    contactInfoId: number; //BillingContact -> getById() te ContactInfo services/api
}