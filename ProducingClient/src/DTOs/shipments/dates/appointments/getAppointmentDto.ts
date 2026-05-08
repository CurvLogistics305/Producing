export interface GetAppointmentDto {
    appointmentId: number;
    confirmationNumber: string;
    startDate: Date;
    endDate: Date;
    timeZone: string;
    hasTime: boolean;
    //appointmentAttributeId?: number | null;
}