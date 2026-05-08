export interface UpdateAppointmentAttributeDto {
    appointmentAttributeId: number;  // Required for identifying which attribute to update
    equipmentId: number;
    carrierId: number;
    directionId: number;
    typeInfo: string;
    serviceType: string;
    trailerType: string;

    noteIds: number[];  // Array of related Note IDs
    appointmentServiceIds: number[];  // Array of related Appointment Service IDs
    userIds: string[];  // Array of User IDs
    orderIds: number[];  // Array of related Order IDs
}
