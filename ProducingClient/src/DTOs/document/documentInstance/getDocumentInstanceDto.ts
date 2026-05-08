import { BaseEntityDto } from "src/models/baseDTO/baseEntityDto";

export interface GetDocumentInstanceDto extends BaseEntityDto {
    documentInstanceId: number;
    documentTemplateId?: number;
    title: string;
    dataJson: string;
    renderedHtml?: string | null;
    fileId?: string | null;
    filePath?: string | null;
    status: 'Draft' | 'Final' | 'Canceled' | string;
    orderId?: number | null;
    shipmentId?: number | null;
    customerId?: number | null;

    customerCreditApplicationId?: number | null;

    userId?: string | null;

    mode?: string;
    lastAccessedAt?: Date | null;
}