export interface GetFactorDto {
    factorId: number;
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