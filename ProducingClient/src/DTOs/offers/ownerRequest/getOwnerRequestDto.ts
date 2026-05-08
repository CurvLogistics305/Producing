export interface GetOwnerRequestDto {
    ownerRequestId: number;
    amount: number;
    lastUpdatedOn: Date;
    costLineItemIds: number[];
}