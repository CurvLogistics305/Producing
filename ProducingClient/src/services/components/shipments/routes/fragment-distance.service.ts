import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateFragmentDistanceDto } from 'src/DTOs/shipments/routes/fragmentDistance/createFragmentDistanceDto';
import { GetFragmentDistanceDto } from 'src/DTOs/shipments/routes/fragmentDistance/getFragmentDistanceDto';
import { UpdateFragmentDistanceDto } from 'src/DTOs/shipments/routes/fragmentDistance/updateFragmentDistanceDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class FragmentDistanceService {
  private readonly path = 'FragmentDistances';

  constructor(private apiService: ApiService) { }

  getFragmentDistanceById(fragmentDistanceId: number): Observable<GetFragmentDistanceDto> {
    return this.apiService.getById<GetFragmentDistanceDto>(`${this.path}`, fragmentDistanceId);
  }

  getAllFragmentDistances(): Observable<GetFragmentDistanceDto[]> {
    return this.apiService.get<GetFragmentDistanceDto[]>(this.path);
  }

  createFragmentDistance(fragmentDistance: CreateFragmentDistanceDto): Observable<void> {
    return this.apiService.post<void, CreateFragmentDistanceDto>(this.path, fragmentDistance);
  }

  updateFragmentDistance(fragmentDistanceId: number, fragmentDistance: UpdateFragmentDistanceDto): Observable<void> {
    return this.apiService.put<void, UpdateFragmentDistanceDto>(`${this.path}/${fragmentDistanceId}`, fragmentDistance);
  }

  deleteFragmentDistance(fragmentDistanceId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${fragmentDistanceId}`);
  }
}

