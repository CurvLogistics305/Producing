export interface GetAddressDto {
  addressId: number;
  line1: string;
  line2: string;
  city: string;
  state: string;
  zip: string;
  lon?: number;
  lat?: number;
  type: string;
  isPrimary: boolean;
  deleted?: boolean;

  // Country details
  countryId: number | null;
  countryName?: string | null;

  contactInfoId: number | null;
  customerId: number | null;
  carrierId: number | null;

  createdDate?: Date;

  billingIds?: number[];

  //CI Management Only
  isNew?: boolean;     // Track if this is newly added
  isEdited?: boolean;  // Track if this is edited
  isDeleted?: boolean; // Track if this is marked for deletion
}
