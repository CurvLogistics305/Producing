import { Injectable } from '@angular/core';
import { Observable, of, tap, shareReplay } from 'rxjs';
import { CreateReportDto } from 'src/DTOs/reports/createReportDto';
import { GetReportDto } from 'src/DTOs/reports/getReportDto';
import { ReportQueryParameters } from 'src/DTOs/reports/queryParameters/reportQueryParameters';
import { ReportParameter } from 'src/DTOs/reports/reportContracts/reportParameter';
import { ReportResultDto } from 'src/DTOs/reports/reportContracts/report-definition.model';
import { UpdateReportDto } from 'src/DTOs/reports/updateReportDto';
import { PaginatedResult } from 'src/models/global/responses/paginatedResult';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ReportService {
  private readonly path = 'Reports';
  private readonly pagedCache = new Map<string, PaginatedResult<GetReportDto>>();

  constructor(private apiService: ApiService) { }

  getReportById(reportId: number): Observable<GetReportDto> {
    return this.apiService.getById<GetReportDto>(this.path, reportId);
  }

  getPagedReports(params: ReportQueryParameters): Observable<PaginatedResult<GetReportDto>> {
    const key = JSON.stringify(params);
    if (this.pagedCache.has(key)) return of(this.pagedCache.get(key)!);

    return this.apiService
      .get<PaginatedResult<GetReportDto>>(`${this.path}`, {
        params: this.apiService.convertToHttpParams(params),
      })
      .pipe(
        tap(res => this.pagedCache.set(key, res)),
        shareReplay(1)
      );
  }

  createReport(dto: CreateReportDto): Observable<GetReportDto> {
    return this.apiService.post<GetReportDto, CreateReportDto>(this.path, dto);
  }

  updateReport(reportId: number, dto: UpdateReportDto): Observable<void> {
    return this.apiService.put<void, UpdateReportDto>(`${this.path}/${reportId}`, dto);
  }

  deleteReport(reportId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${reportId}`);
  }

  /**
   * Executes a report and returns the resulting dataset.
   * @param reportId The ID of the report to execute.
   * @param params Optional runtime filters (date range, etc.)
   */
  // execute(reportId: number, userId: string, params: Record<string, any> = {}): Observable<ReportResultDto> {
  //   // return this.apiService.post<ReportResultDto>(`${this.path}/${reportId}/execute`, params);
  //   return this.apiService.post<ReportResultDto, Record<string, any>>(
  //     `${this.path}/${reportId}/execute`,
  //     params
  //   );
  // }
  // report.service.ts
  execute(reportId: number, runtimeParams: Record<string, any>, userId?: string) {
    const q = userId ? `?userId=${encodeURIComponent(userId)}` : '';
    return this.apiService.post<ReportResultDto, Record<string, any>>(`${this.path}/${reportId}/execute${q}`, runtimeParams);
  }

  getParameters(id: number) {
    return this.apiService.get<ReportParameter[]>(`${this.path}/${id}/parameters`);
  }
}