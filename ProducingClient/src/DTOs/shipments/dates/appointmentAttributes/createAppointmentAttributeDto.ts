export interface CreateAppointmentAttributeDto {
    equipmentId: number;
    carrierId: number | null;
    directionId: number;

    typeInfo: string;
    serviceType: string;
    trailerType: string;

    noteIds: number[];  // Array of related Note IDs
    appointmentServiceIds: number[];  // Array of related Appointment Service IDs
    userIds: string[];  // Array of User IDs (assuming they are strings)
    orderIds: number[];  // Array of related Order IDs
}
