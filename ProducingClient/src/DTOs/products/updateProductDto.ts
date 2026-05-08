import { BaseEntityDto } from "src/models/baseDTO/baseEntityDto";

export interface UpdateProductDto extends BaseEntityDto {
    customId: string;
    name: string;
    description?: string;
    note?: string;
    countryId: number;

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

    categoryId?: number;
    productStatusId: number;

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
    //temperatureId?: number;
    // freightClassId?: number;
    // volumeId?: number;
    // dimensionsId?: number;
    weightId?: number;
    catchWeightType: string;
    // customerId?: number;
    // contactInfoId?: number;
    // locationId?: number;
    // shelfLifeId?: number;
    // traceabilityId?: number;
    // specialConditionId?: number;

    isOrganicCertified: boolean;
    organicCertificationVerified: boolean;
    conventional: boolean;
    imageUrl: string;
    productDetailIds: number[];

    // documentId?: number;
    // documentIds?: number[];
}
