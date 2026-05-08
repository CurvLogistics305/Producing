import { BaseEntityDto } from "src/models/baseDTO/baseEntityDto";
import { GetAddressDto } from "../address/getAddressDto";
import { GetEmailDto } from "../email/getEmailDto";
import { GetPhoneDto } from "../phone/getPhoneDto";

export interface GetContactInfoDto extends BaseEntityDto {
  contactInfoId: number;
  name: string;
  title?: string;
  nickName?: string;
  dateOfBirth?: Date | null;

  addresses?: GetAddressDto[];
  emails?: GetEmailDto[];
  phones?: GetPhoneDto[];

  addressIds: number[];
  emailIds: number[];
  phoneIds: number[];

  //NOTE: POSSIBLE REMOVAL EXPECTED
  //CI Management Only
  isNew?: boolean;     // ✅ Track if this is newly added
  isEdited?: boolean;  // ✅ Track if this is edited
  isDeleted?: boolean; // ✅ Track if this is marked for deletion
}
