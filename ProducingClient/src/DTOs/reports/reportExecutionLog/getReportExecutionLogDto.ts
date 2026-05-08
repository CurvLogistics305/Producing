import { BaseEntityDto } from "src/models/baseDTO/baseEntityDto";

export interface GetReportExecutionLogDto extends BaseEntityDto {
    reportExecutionLogId: number;
    reportId: number;
    executedById: string;
    executedAt: Date;
    parametersJson: string;
    durationMs: number;
    rowCount: number;
    success: boolean;
    errorMessage: string;
}