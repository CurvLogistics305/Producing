import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateScacDto } from 'src/DTOs/carriers/scac/createScacDto';
import { GetScacDto } from 'src/DTOs/carriers/scac/getScacDto';
import { UpdateScacDto } from 'src/DTOs/carriers/scac/updateScacDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ScacService {
  private readonly path = 'SCACs';

  constructor(private apiService: ApiService) { }

  createScac(scac: CreateScacDto): Observable<void> {
    return this.apiService.post<void, CreateScacDto>(this.path, scac);
  }

  getScacById(scacId: string): Observable<GetScacDto> {
    return this.apiService.get<GetScacDto>(`${this.path}/${scacId}`);
  }

  getAllScacs(): Observable<GetScacDto[]> {
    return this.apiService.get<GetScacDto[]>(this.path);
  }

  updateScac(scacId: string, scac: UpdateScacDto): Observable<void> {
    return this.apiService.put<void, UpdateScacDto>(`${this.path}/${scacId}`, scac);
  }

  deleteScac(scacId: string): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${scacId}`);
  }
}
