export interface UpdateAppointmentDto {
    confirmationNumber: string;
    startDate: Date;
    endDate: Date;
    timeZone: string;
    hasTime: boolean;
    //appointmentAttributeId?: number | null;
}