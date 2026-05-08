import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateEquipmentDto } from 'src/DTOs/asset/equipment/createEquipmentDto';
import { GetEquipmentDto } from 'src/DTOs/asset/equipment/getEquipmentDto';
import { UpdateEquipmentDto } from 'src/DTOs/asset/equipment/updateEquipmentDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class EquipmentService {
  private readonly path = 'Equipments';

  constructor(private apiService: ApiService) { }

  getAllEquipments(): Observable<GetEquipmentDto[]> {
    return this.apiService.get<GetEquipmentDto[]>(this.path);
  }

  getEquipmentById(equipmentId: number): Observable<GetEquipmentDto> {
    return this.apiService.get<GetEquipmentDto>(`${this.path}/${equipmentId}`);
  }

  createEquipment(equipment: CreateEquipmentDto): Observable<GetEquipmentDto> {
    return this.apiService.post<GetEquipmentDto, CreateEquipmentDto>(this.path, equipment);
  }

  updateEquipment(equipmentId: number, equipment: UpdateEquipmentDto): Observable<void> {
    return this.apiService.put<void, UpdateEquipmentDto>(`${this.path}/${equipmentId}`, equipment);
  }

  deleteEquipment(equipmentId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${equipmentId}`);
  }
}
