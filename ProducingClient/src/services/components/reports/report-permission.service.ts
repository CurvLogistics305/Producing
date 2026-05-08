import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateReportPermissionDto } from 'src/DTOs/reports/reportPermission/createReportPermissionDto';
import { GetReportPermissionDto } from 'src/DTOs/reports/reportPermission/getReportPermissionDto';
import { UpdateReportPermissionDto } from 'src/DTOs/reports/reportPermission/updateReportPermissionDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ReportPermissionService {
  private readonly path = 'ReportPermissions';

  constructor(private apiService: ApiService) { }

  getById(id: number): Observable<GetReportPermissionDto> {
    return this.apiService.getById<GetReportPermissionDto>(this.path, id);
  }

  getByReportId(reportId: number): Observable<GetReportPermissionDto[]> {
    return this.apiService.get<GetReportPermissionDto[]>(`${this.path}/ByReport/${reportId}`);
  }

  createPermission(dto: CreateReportPermissionDto): Observable<GetReportPermissionDto> {
    return this.apiService.post<GetReportPermissionDto, CreateReportPermissionDto>(this.path, dto);
  }

  updatePermission(id: number, dto: UpdateReportPermissionDto): Observable<void> {
    return this.apiService.put<void, UpdateReportPermissionDto>(`${this.path}/${id}`, dto);
  }

  deletePermission(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${id}`);
  }
}