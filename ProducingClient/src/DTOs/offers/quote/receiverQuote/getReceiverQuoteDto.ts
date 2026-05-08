export interface GetReceiverQuoteDto {
    receiverQuoteId: number;
    amount: number;
    lastUpdatedOn: Date;
    costLineItemIds: number[];
}