export interface CreateProductDto {
    customId: string;
    name: string;
    description?: string;
    note?: string;
    countryId: number;

    categoryId?: number;
    productStatusId: number;

    weightId: number;
    catchWeightType: string;
    isOrganicCertified: boolean;
    organicCertificationVerified: boolean;
    conventional: boolean;

    imageUrl: string;

    authorId: string;

    // documentId?: number;
    // documentIds: number[];
}

        // identification: string;
    // lotNumber: string;
    // shippingName: string;
    // lineItemNumber: string;
    // nmfc: string;
    // nmfcSub: string;
    // ref: string;
    // hazardClass: string;
    // hasExceptions: boolean;
    // packingGroup: string;
    // quantityId: number;
    // qtyUnitId: number;
    // handlingQuantityId: number;
    // handlingQtyUnitId: number;
    // unit: string;
    // handlingUnit: string;
    // price: number;
    // currency: number;
    // totalValue: number;
    // valueId: number;
    // temperatureId?: number;
    // freightClassId?: number;
    // volumeId?: number;
    // dimensionsId?: number;

    // customerId: number | null;

    // contactInfoId: number | null;

    // locationId?: number;
    // shelfLifeId?: number;
    // traceabilityId?: number;
    // specialConditionId?: number;
