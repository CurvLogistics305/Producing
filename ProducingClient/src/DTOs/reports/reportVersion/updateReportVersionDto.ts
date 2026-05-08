import { BaseEntityDto } from "src/models/baseDTO/baseEntityDto";

export interface UpdateReportVersionDto extends BaseEntityDto {
    reportVersionId: number;
    reportId: number;
    versionNumber: number;
    definitionSnapshotJson: string;
}