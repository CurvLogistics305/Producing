export interface CreateReportExecutionLogDto {
    reportId: number;
    executedById: string;
    executedAt: Date;
    parametersJson: string;
    durationMs: number;
    rowCount: number;
    success: boolean;
    errorMessage: string;
}