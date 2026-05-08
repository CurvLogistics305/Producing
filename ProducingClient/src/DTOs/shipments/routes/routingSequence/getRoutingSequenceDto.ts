export interface GetRoutingSequenceDto {
    routingSequenceId: number;
    routingSequenceType: string;
    sequence: number;
    rate: number;
    duration: number;
    carrierIds: number[]; // Injected Carrier DTO
    emailIds: number[]; // Injected Email DTO
}
