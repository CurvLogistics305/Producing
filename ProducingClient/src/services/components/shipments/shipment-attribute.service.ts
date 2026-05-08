import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateShipmentAttributeDto } from 'src/DTOs/shipments/shipmentAttribute/createShipmentAttributeDto';
import { GetShipmentAttributeDto } from 'src/DTOs/shipments/shipmentAttribute/getShipmentAttributeDto';
import { UpdateShipmentAttributeDto } from 'src/DTOs/shipments/shipmentAttribute/updateShipmentAttributeDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ShipmentAttributeService {
  private readonly path = 'ShipmentAttributes';

  constructor(private apiService: ApiService) { }

  getShipmentAttributeById(shipmentAttributeId: number): Observable<GetShipmentAttributeDto> {
    return this.apiService.getById<GetShipmentAttributeDto>(this.path, shipmentAttributeId);
  }

  getAllShipmentAttributes(): Observable<GetShipmentAttributeDto[]> {
    return this.apiService.get<GetShipmentAttributeDto[]>(this.path);
  }

  createShipmentAttribute(shipmentAttribute: CreateShipmentAttributeDto): Observable<void> {
    return this.apiService.post<void, CreateShipmentAttributeDto>(this.path, shipmentAttribute);
  }

  updateShipmentAttribute(shipmentAttributeId: number, shipmentAttribute: UpdateShipmentAttributeDto): Observable<void> {
    return this.apiService.put<void, UpdateShipmentAttributeDto>(`${this.path}/${shipmentAttributeId}`, shipmentAttribute);
  }

  deleteShipmentAttribute(shipmentAttributeId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${shipmentAttributeId}`);
  }
}
