import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { FilterDef, ReportQueryDefinition, ReportResultDto } from 'src/DTOs/reports/reportContracts/report-definition.model';
import { CreateReportVersionDto } from 'src/DTOs/reports/reportVersion/createReportVersionDto';
import { GetReportVersionDto } from 'src/DTOs/reports/reportVersion/getReportVersionDto';
import { UpdateReportVersionDto } from 'src/DTOs/reports/reportVersion/updateReportVersionDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ReportVersionService {
  private readonly path = 'ReportVersions';

  constructor(private apiService: ApiService) { }

  getById(id: number): Observable<GetReportVersionDto> {
    return this.apiService.getById<GetReportVersionDto>(this.path, id);
  }

  getByReportId(reportId: number): Observable<GetReportVersionDto[]> {
    return this.apiService.get<GetReportVersionDto[]>(`${this.path}/ByReport/${reportId}`);
  }

  createReportVersion(dto: CreateReportVersionDto): Observable<GetReportVersionDto> {
    return this.apiService.post<GetReportVersionDto, CreateReportVersionDto>(this.path, dto);
  }

  updateReportVersion(id: number, dto: UpdateReportVersionDto): Observable<void> {
    return this.apiService.put<void, UpdateReportVersionDto>(`${this.path}/${id}`, dto);
  }

  deleteReportVersion(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`);
  }

  // previewDefinition(reportId: number, definition: ReportQueryDefinition, userId: string) {
  //   return this.apiService.post<ReportResultDto, ReportQueryDefinition>(
  //     `${this.path}/${reportId}/execute?userId=${userId}`,
  //     definition
  //   );
  // }
  previewDefinition(reportId: number, definition: ReportQueryDefinition, userId: string) {
    return this.apiService.post<ReportResultDto, ReportQueryDefinition>(
      `${this.path}/${reportId}/preview-definition?userId=${userId}`,
      definition
    );
  }

  /** 🔹 Utility: create version directly from definition */
  createFromDefinition(reportId: number, definition: ReportQueryDefinition, userId?: string): Observable<GetReportVersionDto> {
    const dto: CreateReportVersionDto = {
      reportId,
      versionNumber: 1,
      definitionSnapshotJson: JSON.stringify(definition),
      createdById: userId
    };

    return this.createReportVersion(dto);
  }

  applyFilters(userId: string, datasetId: string, filters: FilterDef[]) {
    return this.apiService.post<ReportResultDto, FilterDef[]>(
      `ReportVersions/${datasetId}/apply-filters?userId=${userId}`,
      filters
    );
  }
}