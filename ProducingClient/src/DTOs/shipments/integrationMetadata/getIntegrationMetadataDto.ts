import { GetIntegrationMetadataShipmentDateDto } from "./integrationMetadataShipmentDate/getIntegrationMetadataShipmentDateDto";

export interface GetIntegrationMetadataDto {
    integrationMetadataId: number;
    type: string;
    currentLocation: string;
    status: string;
    yardLocation: string;
    containerTerminal: string;
    destinationId: number;
    integrationMetadataShipmentDates: GetIntegrationMetadataShipmentDateDto[];
}