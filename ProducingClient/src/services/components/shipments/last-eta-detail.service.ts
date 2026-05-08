import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateLastEtaDetailDto } from 'src/DTOs/shipments/lastEtaDetail/createLastEtaDetailDto';
import { GetLastEtaDetailDto } from 'src/DTOs/shipments/lastEtaDetail/getLastEtaDetailDto';
import { UpdateLastEtaDetailDto } from 'src/DTOs/shipments/lastEtaDetail/updateLastEtaDetailDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class LastEtaDetailService {
  private readonly path = 'LastEtaDetails';

  constructor(private apiService: ApiService) { }

  getLastEtaDetailById(lastEtaDetailId: number): Observable<GetLastEtaDetailDto> {
    return this.apiService.getById<GetLastEtaDetailDto>(this.path, lastEtaDetailId);
  }

  getAllLastEtaDetails(): Observable<GetLastEtaDetailDto[]> {
    return this.apiService.get<GetLastEtaDetailDto[]>(this.path);
  }

  createLastEtaDetail(lastEtaDetail: CreateLastEtaDetailDto): Observable<void> {
    return this.apiService.post<void, CreateLastEtaDetailDto>(this.path, lastEtaDetail);
  }

  updateLastEtaDetail(lastEtaDetailId: number, lastEtaDetail: UpdateLastEtaDetailDto): Observable<void> {
    return this.apiService.put<void, UpdateLastEtaDetailDto>(`${this.path}/${lastEtaDetailId}`, lastEtaDetail);
  }

  deleteLastEtaDetail(lastEtaDetailId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${lastEtaDetailId}`);
  }
}
