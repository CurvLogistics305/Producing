export interface CreateHoldDto {
    sourceId: string;
    amountDue: number;
    type: string;
    category: string;
    currency: string;
    createdAtShipmentDateId: number;
    resolvedAtShipmentDateId: number;
}