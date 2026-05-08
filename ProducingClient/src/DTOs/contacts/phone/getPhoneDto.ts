export interface GetPhoneDto {
  phoneId: number;
  number: string;
  extension?: string;
  type?: string;
  isPrimary: boolean;
  deleted?: boolean;

  countryId: number | null;
  countryName?: string | null;

  contactInfoId: number | null;
  customerId: number | null;
  carrierId: number | null;

  createdDate?: Date;

  //CI Management Only
  isNew?: boolean;     // ✅ Track if this is newly added
  isEdited?: boolean;  // ✅ Track if this is edited
  isDeleted?: boolean; // ✅ Track if this is marked for deletion
}
