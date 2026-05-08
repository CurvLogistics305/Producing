export interface CreateOrSelectAuthorityDto {
    authorityId?: number; // For selecting existing
    commonAuthority?: string;
    contractAuthority?: string;
}
