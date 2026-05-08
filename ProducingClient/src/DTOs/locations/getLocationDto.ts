import { BaseEntityDto } from "src/models/baseDTO/baseEntityDto";

export interface GetLocationDto extends BaseEntityDto {
    locationId: number;
    contactInfoId?: number | null;

    name: string;
    locationType: string;

    hoursOfOperation: string;
    shippingHours: string;
    receivingHours: string;

    crossDock: boolean;
    coldStorage: boolean;
    warehouse: boolean;
    useApptAsDwellTime: boolean;

    loCode: string;
    specialInstructions: string;
    directions: string;
    schedulingInfo: string;
    ltlShipmentService: string;

    city: string;
    state: string;

    lon: number;
    lat: number;

    nextEta: string;
    nextEtaCalVal: string;
    nextArrivalTime: number;
    nextMiles: number;
}