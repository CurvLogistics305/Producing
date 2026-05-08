import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateReportExecutionLogDto } from 'src/DTOs/reports/reportExecutionLog/createReportExecutionLogDto';
import { GetReportExecutionLogDto } from 'src/DTOs/reports/reportExecutionLog/getReportExecutionLogDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ReportExecutionLogService {
  private readonly path = 'ReportExecutionLogs';

  constructor(private apiService: ApiService) { }

  getById(id: number): Observable<GetReportExecutionLogDto> {
    return this.apiService.getById<GetReportExecutionLogDto>(this.path, id);
  }

  getByReportId(reportId: number): Observable<GetReportExecutionLogDto[]> {
    return this.apiService.get<GetReportExecutionLogDto[]>(`${this.path}/ByReport/${reportId}`);
  }

  createExecutionLog(dto: CreateReportExecutionLogDto): Observable<GetReportExecutionLogDto> {
    return this.apiService.post<GetReportExecutionLogDto, CreateReportExecutionLogDto>(this.path, dto);
  }
}