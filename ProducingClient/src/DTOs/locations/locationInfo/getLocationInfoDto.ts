import { GetLocationDto } from "../getLocationDto";

export interface GetLocationInfoDto {
  locationInfoId: number;

  locationId: number;
  location?: GetLocationDto;

  appointmentId?: number;
}


//locationName: string;
//appointmentConfirmationNumber: string;