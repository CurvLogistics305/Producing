import { ShipperConfirmationTemplateDataDto } from "./shipperConfirmationTemplateDataDto";

export interface CreateShipperConfirmationsRequestDto {
    orderId: number;
    userId: string;
    titlePrefix?: string | null;
    models: ShipperConfirmationTemplateDataDto[];
}