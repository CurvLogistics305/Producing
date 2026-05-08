import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateReportTemplateDto } from 'src/DTOs/reports/reportTemplate/createReportTemplateDto';
import { GetReportTemplateDto } from 'src/DTOs/reports/reportTemplate/getReportTemplateDto';
import { UpdateReportTemplateDto } from 'src/DTOs/reports/reportTemplate/updateReportTemplateDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ReportTemplateService {
  private readonly path = 'ReportTemplates';

  constructor(private apiService: ApiService) { }

  getById(id: number): Observable<GetReportTemplateDto> {
    return this.apiService.getById<GetReportTemplateDto>(this.path, id);
  }

  getByReportId(reportId: number): Observable<GetReportTemplateDto[]> {
    return this.apiService.get<GetReportTemplateDto[]>(`${this.path}/ByReport/${reportId}`);
  }

  createTemplate(dto: CreateReportTemplateDto): Observable<GetReportTemplateDto> {
    return this.apiService.post<GetReportTemplateDto, CreateReportTemplateDto>(this.path, dto);
  }

  updateTemplate(id: number, dto: UpdateReportTemplateDto): Observable<void> {
    return this.apiService.put<void, UpdateReportTemplateDto>(`${this.path}/${id}`, dto);
  }

  deleteTemplate(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`);
  }
}