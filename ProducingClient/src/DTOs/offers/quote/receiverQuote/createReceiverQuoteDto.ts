export interface CreateReceiverQuoteDto {
    amount: number;
    lastUpdatedOn: Date;
    costLineItemIds: number[];
}