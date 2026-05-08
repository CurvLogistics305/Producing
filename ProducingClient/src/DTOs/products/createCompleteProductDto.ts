import { CreateContactInfoDto } from "../contacts/contactInfo/createContactInfoDto";
import { CreateValueDto } from "../payments/value/createValueDto";
import { CreateDimensionDto } from "./metrics/dimension/createDimensionDto";

export interface CreateCompleteProductDto {
    customId: string;
    name: string;
    description?: string;
    note?: string;
    imageUrl: string;

    categoryId?: number;
    productStatusId: number;
    countryId: number;

    weightId: number;

    catchWeightType: string;

    isOrganicCertified: boolean;
    organicCertificationVerified: boolean;
    conventional: boolean;

    createdById: string;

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

    // quantityId?: number;
    // qtyUnitId?: number;
    // handlingQuantityId?: number;
    // handlingQtyUnitId?: number;
    // unit: string;
    // handlingUnit: string;

    // price: number;

    // value: CreateValueDto;
    // totalValue: number;

    // temperatureId?: number;
    // freightClassId?: number;
    // volumeId?: number;

    // dimensions: CreateDimensionDto;

    // customerId: number | null;

    // contactInfoId?: number | null;
    //contactInfo?: CreateContactInfoDto;

    // locationId?: number;
    // shelfLifeId?: number;
    // traceabilityId?: number;
    // specialConditionId?: number;