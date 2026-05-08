import { BaseEntityDto } from 'src/models/baseDTO/baseEntityDto';
import { GetCountryDto } from '../contacts/country/getCountryDto';
import { GetCategoryDto } from '../category/getCategoryDto';
import { GetProductStatusDto } from './productStatus/getProductStatusDto';
import { GetQuantityDto } from './metrics/quantity/getQuantityDto';
import { GetQtyUnitDto } from './metrics/qtyUnit/getQtyUnitDto';
import { GetValueDto } from '../payments/value/getValueDto';
import { GetTemperatureDto } from '../temperatures/getTemperatureDto';
import { GetFreightClassDto } from './freightClass/getFreightClassDto';
import { GetVolumeDto } from './metrics/volume/getVolumeDto';
import { GetDimensionDto } from './metrics/dimension/getDimensionDto';
import { GetWeightDto } from './metrics/weight/getWeightDto';
import { GetCustomerDto } from '../customers/getCustomerDto';
import { GetContactInfoDto } from '../contacts/contactInfo/getContactInfoDto';
import { GetLocationDto } from '../locations/getLocationDto';
import { GetShelfLifeDto } from './shelfLife/getShelfLifeDto';
import { GetTraceabilityDto } from './packages/traceability/getTraceabilityDto';
import { GetSpecialConditionDto } from './specialConditions/getSpecialConditionDto';

export interface GetProductDto extends BaseEntityDto {
  productId: number;
  customId: string;
  name: string;
  description?: string;
  note?: string;

  countryId: number;
  country: GetCountryDto | null;

  categoryId?: number;
  category: GetCategoryDto | null;

  productStatusId: number;
  productStatus: GetProductStatusDto | null;

  weightId: number;
  weight: GetWeightDto | null;

  catchWeightType: string;

  productDetailIds: number[];

  isOrganicCertified: boolean;
  organicCertificationVerified: boolean;
  conventional: boolean;

  imageUrl: string;

  // documentId?: number;
  // documentIds?: number[];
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
  // quantity: GetQuantityDto;

  // qtyUnitId: number;
  // qtyUnit: GetQtyUnitDto;

  // handlingQuantityId: number;
  // handlingQuantity: GetQuantityDto;

  // handlingQtyUnitId: number;
  // handlingQtyUnit: GetQtyUnitDto;

  // unit: string;
  // handlingUnit: string;
  // price: number;
  // currency: number;
  // totalValue: number;

  // valueId: number;
  // value: GetValueDto;

  // temperatureId?: number;
  // temperature: GetTemperatureDto;

  // freightClassId?: number;
  // freightClass: GetFreightClassDto;

  // volumeId?: number;
  // volume: GetVolumeDto;

  // dimensionsId?: number;
  // dimensions: GetDimensionDto;

  // customerId?: number;
  // customer: GetCustomerDto;

  // contactInfoId: number;
  // contactInfo: GetContactInfoDto;

  // locationId?: number;
  // location: GetLocationDto;

  // shelfLifeId?: number;
  // shelfLife: GetShelfLifeDto;

  // traceabilityId?: number;
  // traceability: GetTraceabilityDto;

  // specialConditionId?: number;
  // specialCondition: GetSpecialConditionDto;