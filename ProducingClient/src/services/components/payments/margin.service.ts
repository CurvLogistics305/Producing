import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateMarginDto } from 'src/DTOs/payments/margin/createMarginDto';
import { GetMarginDto } from 'src/DTOs/payments/margin/getMarginDto';
import { UpdateMarginDto } from 'src/DTOs/payments/margin/updateMarginDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class MarginService {
  private readonly path = 'Margins';

  constructor(private apiService: ApiService) { }

  getMarginById(marginId: number): Observable<GetMarginDto> {
    return this.apiService.getById<GetMarginDto>(this.path, marginId);
  }

  getAllMargins(): Observable<GetMarginDto[]> {
    return this.apiService.get<GetMarginDto[]>(this.path);
  }

  createMargin(margin: CreateMarginDto): Observable<void> {
    return this.apiService.post<void, CreateMarginDto>(this.path, margin);
  }

  updateMargin(marginId: number, margin: UpdateMarginDto): Observable<void> {
    return this.apiService.put<void, UpdateMarginDto>(`${this.path}/${marginId}`, margin);
  }

  deleteMargin(marginId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${marginId}`);
  }
}