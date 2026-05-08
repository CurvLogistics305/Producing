export interface UpdateIntegrationMetadataDto {
    type: string;
    currentLocation: string;
    status?: string;
    yardLocation?: string;
    containerTerminal?: string;
    destinationId: number;
    shipmentDateIds: number[];
}