export interface CreateOfferDto {
    customId: string;
    offerType: string;
    createdOn: Date;
    lastUpdatedOn: Date;
    respondedDate: Date;
    numberOfVisits: number;
    uncounterable: boolean;
    hod: boolean;
    createdBy: string;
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
    requestSourceType: string;
    sourceRoutingGuideId: string;
    routingGuideCustomId: string;
    routingGuideName: string;
}