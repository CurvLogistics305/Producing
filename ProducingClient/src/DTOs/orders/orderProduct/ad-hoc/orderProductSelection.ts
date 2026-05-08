export interface OrderProductSelection {
  orderProductId?: number;

  rowId?: string; // just for commodity handler

  productId: number;
  productName?: string;
  
  uom?: string | null;
  pallets?: number | null;

  requiresOrganicCertification?: boolean | null;
  organicCertificationVerified?: boolean | null;
  conventional?: boolean | null;

  orderedQuantity: number;
  quantityUnit: string;

  temperature?: string | null;
  temperatureType?: string | null;

  // rebate: number;
  price: number;
  cost: number;

  shipperVendorCustomerId: number | null;

  pickupNumber?: string | null;
  label?: string | null;
}
