export interface GetRoutingGuideDto {
    routingGuideId: number;
    customId: string;
    authorId: string;
    authorName: string; // Injected User data
    customerId: number;
    customerName: string; // Injected Customer data
    originId: number;
    destinationId: number;
    startDate: Date;
    endDate: Date;
    contractCount: number;
    name: string;
    equipmentId: number;
    equipmentType: string; // Injected Equipment data
    mode: string;
    serviceType: string;
    size: string;
    isHazmat: boolean;
    routingStatusId: number;
    routingStatus: string; // Injected RoutingStatus data
    rateRangeId: number;
    lowCostPrecedence: boolean;
    routingSequenceIds: number[]; // Injected RoutingSequence data
}
