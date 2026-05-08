import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateFlexAttributeDto } from 'src/DTOs/orders/flexAttribue/createFlexAttributeDto';
import { GetFlexAttributeDto } from 'src/DTOs/orders/flexAttribue/getFlexAttributeDto';
import { UpdateFlexAttributeDto } from 'src/DTOs/orders/flexAttribue/updateFlexAttributeDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class FlexAttributeService {
  private readonly path = 'FlexAttributes';

  constructor(private apiService: ApiService) { }

  getFlexAttributeById(flexAttributeId: number): Observable<GetFlexAttributeDto> {
    return this.apiService.getById<GetFlexAttributeDto>(this.path, flexAttributeId);
  }

  getAllFlexAttributes(): Observable<GetFlexAttributeDto[]> {
    return this.apiService.get<GetFlexAttributeDto[]>(this.path);
  }

  createFlexAttribute(flexAttribute: CreateFlexAttributeDto): Observable<void> {
    return this.apiService.post<void, CreateFlexAttributeDto>(this.path, flexAttribute);
  }

  updateFlexAttribute(flexAttributeId: number, flexAttribute: UpdateFlexAttributeDto): Observable<void> {
    return this.apiService.put<void, UpdateFlexAttributeDto>(`${this.path}/${flexAttributeId}`, flexAttribute);
  }

  deleteFlexAttribute(flexAttributeId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${flexAttributeId}`);
  }
}