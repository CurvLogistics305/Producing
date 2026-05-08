import { GetCustomerDto } from "src/DTOs/customers/getCustomerDto";
import { GetProductDto } from "src/DTOs/products/getProductDto";

export interface GetOrderProductDto {
    id: number;

    orderId: number;

    productId: number;
    product?: GetProductDto | null;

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

    shipperVendorCustomerId?: number | null;
    shipperVendorCustomer: GetCustomerDto | null;

    pickupNumber?: string | null;
    label?: string | null;
}