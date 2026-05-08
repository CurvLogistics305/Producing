import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateReportFilterDto } from 'src/DTOs/reports/reportFilter/createReportFilterDto';
import { GetReportFilterDto } from 'src/DTOs/reports/reportFilter/getReportFilterDto';
import { UpdateReportFilterDto } from 'src/DTOs/reports/reportFilter/updateReportFilterDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ReportFilterService {
  private readonly path = 'ReportFilters';

  constructor(private apiService: ApiService) { }

  getById(id: number): Observable<GetReportFilterDto> {
    return this.apiService.getById<GetReportFilterDto>(this.path, id);
  }

  getByReportId(reportId: number): Observable<GetReportFilterDto[]> {
    return this.apiService.get<GetReportFilterDto[]>(`${this.path}/ByReport/${reportId}`);
  }

  createFilter(dto: CreateReportFilterDto): Observable<GetReportFilterDto> {
    return this.apiService.post<GetReportFilterDto, CreateReportFilterDto>(this.path, dto);
  }

  updateFilter(id: number, dto: UpdateReportFilterDto): Observable<void> {
    return this.apiService.put<void, UpdateReportFilterDto>(`${this.path}/${id}`, dto);
  }

  deleteFilter(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`);
  }
}