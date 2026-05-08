export interface GetRunningLateDto {
    runningLateId: number;
    lateType: string;
    lateDuration: number;
    lateDurationString: string;
    locationId: number; // a.k.a NextLocation
    nextLocationType: string;
    nextLocationEta: string;
    nextLocationTimeZone: string;
    nextLocationName: string;
    nextLocationEtaDate: string;
    nextLocationAppointmentDate: string;
    nextLocationAppointment: string;
    lateThresholdId: number; // Injected LateThreshold DTO
    isApproachingLate: boolean;
    statusKey: string;
    lastUpdatedOn: string;
}
