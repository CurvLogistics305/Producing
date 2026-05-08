import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateEquipmentAttributeDto } from 'src/DTOs/asset/equipment/equipmentAttribute/createEquipmentAttributeDto';
import { GetEquipmentAttributeDto } from 'src/DTOs/asset/equipment/equipmentAttribute/getEquipmentAttributeDto';
import { UpdateEquipmentAttributeDto } from 'src/DTOs/asset/equipment/equipmentAttribute/updateEquipmentAttributeDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class EquipmentAttributeService {
  private readonly path = 'EquipmentAttributes';

  constructor(private apiService: ApiService) { }

  getAllEquipmentAttributes(): Observable<GetEquipmentAttributeDto[]> {
    return this.apiService.get<GetEquipmentAttributeDto[]>(this.path);
  }

  getEquipmentAttributeById(attributeId: number): Observable<GetEquipmentAttributeDto> {
    return this.apiService.get<GetEquipmentAttributeDto>(`${this.path}/${attributeId}`);
  }

  createEquipmentAttribute(attribute: CreateEquipmentAttributeDto): Observable<GetEquipmentAttributeDto> {
    return this.apiService.post<GetEquipmentAttributeDto, CreateEquipmentAttributeDto>(this.path, attribute);
  }

  updateEquipmentAttribute(attributeId: number, attribute: UpdateEquipmentAttributeDto): Observable<void> {
    return this.apiService.put<void, UpdateEquipmentAttributeDto>(`${this.path}/${attributeId}`, attribute);
  }

  deleteEquipmentAttribute(attributeId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${attributeId}`);
  }
}
