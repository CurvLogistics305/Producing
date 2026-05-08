export interface CreateOrSelectBusinessClaimDto {
    claimId?: number; // if present, use existing
    claimName?: string;
    description?: string;
    faxNumber?: string;
    contactInfoId: number;
}
