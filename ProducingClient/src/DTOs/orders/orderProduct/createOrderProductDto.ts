export interface CreateOrderProductDto {
    orderId: number;
    productId: number;

    uom?: string | null;
    pallets?: number | null;

    requiresOrganicCertification?: boolean | null;
    organicCertificationVerified?: boolean | null;
    conventional?: boolean | null;

    orderedQuantity: number;
    quantityUnit: string;

    temperature?: string | null;
    temperatureType?: string | null;

    // rebate: number; // Selling price
    price: number;
    cost: number;   // Buying price

    shipperVendorCustomerId: number | null;

    pickupNumber?: string | null;
    label?: string | null;
}
