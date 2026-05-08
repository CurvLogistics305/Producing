import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateModeDto } from 'src/DTOs/carriers/mode/createModeDto';
import { GetModeDto } from 'src/DTOs/carriers/mode/getModeDto';
import { UpdateModeDto } from 'src/DTOs/carriers/mode/updateModeDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ModeService {
  private readonly path = 'Modes';

  constructor(private apiService: ApiService) { }

  createMode(mode: CreateModeDto): Observable<number> {
    return this.apiService.post<number, CreateModeDto>(this.path, mode);
  }

  getModeById(modeId: number): Observable<GetModeDto> {
    return this.apiService.get<GetModeDto>(`${this.path}/${modeId}`);
  }

  getAllModes(): Observable<GetModeDto[]> {
    return this.apiService.get<GetModeDto[]>(this.path);
  }

  updateMode(modeId: number, mode: UpdateModeDto): Observable<void> {
    return this.apiService.put<void, UpdateModeDto>(`${this.path}/${modeId}`, mode);
  }

  deleteMode(modeId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${modeId}`);
  }
}
