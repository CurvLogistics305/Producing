export interface GetIncidentDocumentDto {
    incidentDocumentId: number;
    desc: string;
    incident: string;
    reasonId: number;
    responsibleParty: string;
    severity: string;
    incidentType: string;
    incidentPhase: string;
    taskId: number;
    reportedDate: Date;
    affectedEntity: string;
    isLockoutIncident?: boolean;
}