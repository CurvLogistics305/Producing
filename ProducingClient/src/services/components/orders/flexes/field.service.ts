import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateFieldDto } from 'src/DTOs/orders/flexAttribue/field/createFieldDto';
import { GetFieldDto } from 'src/DTOs/orders/flexAttribue/field/getFieldDto';
import { UpdateFieldDto } from 'src/DTOs/orders/flexAttribue/field/updateFieldDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class FieldService {
  private readonly path = 'Fields';

  constructor(private apiService: ApiService) { }

  getFieldById(fieldId: number): Observable<GetFieldDto> {
    return this.apiService.getById<GetFieldDto>(this.path, fieldId);
  }

  getAllFields(): Observable<GetFieldDto[]> {
    return this.apiService.get<GetFieldDto[]>(this.path);
  }

  createField(field: CreateFieldDto): Observable<void> {
    return this.apiService.post<void, CreateFieldDto>(this.path, field);
  }

  updateField(fieldId: number, field: UpdateFieldDto): Observable<void> {
    return this.apiService.put<void, UpdateFieldDto>(`${this.path}/${fieldId}`, field);
  }

  deleteField(fieldId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${fieldId}`);
  }
}