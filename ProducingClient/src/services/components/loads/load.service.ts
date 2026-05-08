import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateLoadDto } from 'src/DTOs/load/createLoadDto';
import { GetLoadDto } from 'src/DTOs/load/getLoadDto';
import { UpdateLoadDto } from 'src/DTOs/load/updateLoadDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class LoadService {
  private readonly path = 'Loads';

  constructor(private apiService: ApiService) { }

  getLoadById(loadId: string): Observable<GetLoadDto> {
    return this.apiService.getById<GetLoadDto>(this.path, loadId);
  }

  getAllLoads(): Observable<GetLoadDto[]> {
    return this.apiService.get<GetLoadDto[]>(this.path);
  }

  createLoad(load: CreateLoadDto): Observable<void> {
    return this.apiService.post<void, CreateLoadDto>(this.path, load);
  }

  updateLoad(loadId: string, load: UpdateLoadDto): Observable<void> {
    return this.apiService.put<void, UpdateLoadDto>(`${this.path}/${loadId}`, load);
  }

  deleteLoad(loadId: string): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${loadId}`);
  }
}