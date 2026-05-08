import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateValueDto } from 'src/DTOs/payments/value/createValueDto';
import { GetValueDto } from 'src/DTOs/payments/value/getValueDto';
import { UpdateValueDto } from 'src/DTOs/payments/value/updateValueDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ValueService {
  private readonly path = 'Values';

  constructor(private apiService: ApiService) { }

  getValueById(valueId: number): Observable<GetValueDto> {
    return this.apiService.getById<GetValueDto>(this.path, valueId);
  }

  getAllValues(): Observable<GetValueDto[]> {
    return this.apiService.get<GetValueDto[]>(this.path);
  }

  createValue(value: CreateValueDto): Observable<number> {
    return this.apiService.post<number, CreateValueDto>(this.path, value);
  }

  updateValue(valueId: number, value: UpdateValueDto): Observable<void> {
    return this.apiService.put<void, UpdateValueDto>(`${this.path}/${valueId}`, value);
  }

  deleteValue(valueId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${valueId}`);
  }
}
