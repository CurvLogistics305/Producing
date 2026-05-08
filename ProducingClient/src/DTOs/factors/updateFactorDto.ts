export interface UpdateFactorDto {
    name: string;
    factorStatusId: number;
    contactId: number;
    parentAccountId: number;
    contactOwnerId: number;

    paymentMethodIds: number[];
    addressIds: number[];
    emailIds: number[];
    phoneIds: number[];
}