import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateModeInfoDto } from 'src/DTOs/shipments/modeInfo/createModeInfoDto';
import { GetModeInfoDto } from 'src/DTOs/shipments/modeInfo/getModeInfoDto';
import { UpdateModeInfoDto } from 'src/DTOs/shipments/modeInfo/updateModeInfoDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ModeInfoService {
  private readonly path = 'ModeInfos';

  constructor(private apiService: ApiService) { }

  getModeInfoById(modeInfoId: number): Observable<GetModeInfoDto> {
    return this.apiService.getById<GetModeInfoDto>(this.path, modeInfoId);
  }

  getAllModeInfos(): Observable<GetModeInfoDto[]> {
    return this.apiService.get<GetModeInfoDto[]>(this.path);
  }

  createModeInfo(modeInfo: CreateModeInfoDto): Observable<void> {
    return this.apiService.post<void, CreateModeInfoDto>(this.path, modeInfo);
  }

  updateModeInfo(modeInfoId: number, modeInfo: UpdateModeInfoDto): Observable<void> {
    return this.apiService.put<void, UpdateModeInfoDto>(`${this.path}/${modeInfoId}`, modeInfo);
  }

  deleteModeInfo(modeInfoId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${modeInfoId}`);
  }
}
