export interface UpdateOfferDto {
    customId: string;
    offerType: string;
    lastUpdatedOn: Date;
    respondedDate: Date;
    numberOfVisits: number;
    uncounterable: boolean;
    hod: boolean;
    accountDetailId: number;
    originId: number;
    destinationId: number;
    pickUpDateId: number;
    deliveryDateId: number;
    transportationId: number;
    currencyId: number;
    expiryDate: Date;
    withdrawalId: number;
    rejectionId: number;
    commentId: number;
}