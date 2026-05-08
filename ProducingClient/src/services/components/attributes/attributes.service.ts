import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateAttributeDto } from 'src/DTOs/products/attribute/createAttributeDto';
import { GetAttributeDto } from 'src/DTOs/products/attribute/getAttributeDto';
import { UpdateAttributeDto } from 'src/DTOs/products/attribute/updateAttributeDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class AttributesService {

  private readonly path = 'Attributes';

  constructor(private apiService: ApiService) { }

  getAttributeById(attributeId: number): Observable<GetAttributeDto> {
    return this.apiService.getById<GetAttributeDto>(this.path, attributeId);
  }

  getAllAttributes(): Observable<GetAttributeDto[]> {
    return this.apiService.get<GetAttributeDto[]>(this.path);
  }

  createAttribute(attribute: CreateAttributeDto): Observable<void> {
    return this.apiService.post<void, CreateAttributeDto>(this.path, attribute);
  }

  updateAttribute(attributeId: number, attribute: UpdateAttributeDto): Observable<void> {
    return this.apiService.put<void, UpdateAttributeDto>(`${this.path}/${attributeId}`, attribute);
  }

  deleteAttribute(attributeId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${attributeId}`);
  }
}
