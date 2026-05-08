export interface CreateAppointmentDto {
    confirmationNumber: string;
    startDate?: Date | null;
    endDate?: Date | null;
    timeZone: string;
    hasTime: boolean;
    //appointmentAttributeId?: number | null;
}
