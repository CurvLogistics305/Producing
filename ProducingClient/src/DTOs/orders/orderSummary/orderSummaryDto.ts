export interface OrderSummaryDto {
    orderId: number;

    legacyPO?: number | null;

    shipDate?: Date;

    //NOTE: MA VONE
    plannedShipDate?: string;
    actualShipDate?: string;

    plannedDeliveryDate?: string;
    actualDeliveryDate?: string;
    //

    poNumber?: number | null;
    customerPONumber?: string | null;
    shipperPONumber?: string | null;
    customId: string;

    // Status & phase
    orderStatusName: string;
    phase?: string | null;

    // Participants
    buyerName: string;
    shipperVendorName: string;
    growerName?: string | null;

    // Carrier
    carrierName: string;

    // Locations
    originName?: string | null;
    originCity?: string | null;
    destinationName?: string | null;
    destinationCity?: string | null;

    // UX helpers
    routeDisplay?: string;

    // Pickup / Delivery
    pickupPlannedDateTime?: string | null;
    deliveryPlannedDateTime?: string | null;
    pickupStatus?: string;
    deliveryStatus?: string;

    // Products
    productCount: number;
    products: OrderProductSummaryDto[];
    productsLabel?: string | null;

    // Financial summary
    totalPrice: number;
    totalCost: number;

    // Invoice & payment
    invoiceDate?: string | null;
    paymentDate?: string | null;
    hasInvoice?: boolean;
    hasPayment?: boolean;
}

export interface OrderProductSummaryDto {
    productId: number;
    productName: string;

    orderedQuantity: number;
    quantityUnit: string;

    price: number;
    cost: number;

    shipperVendorName?: string | null;
    pickupNumber?: string | null;
    label?: string | null;
}