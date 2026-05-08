export interface CreateDocumentInstanceDto {
    documentTemplateId?: number;
    title: string;
    dataJson?: string;
    orderId?: number;
    shipmentId?: number;
    customerId?: number;

    customerCreditApplicationId?: number;

    userId?: string;

    mode?: string;
}