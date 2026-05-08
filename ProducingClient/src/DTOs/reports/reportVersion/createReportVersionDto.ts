export interface CreateReportVersionDto {
    reportId: number;
    versionNumber: number;
    definitionSnapshotJson: string;
    createdById?: string;
}