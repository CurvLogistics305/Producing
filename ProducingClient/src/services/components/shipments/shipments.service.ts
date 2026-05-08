import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateShipmentDto } from 'src/DTOs/shipments/createShipmentDto';
import { GetShipmentDto } from 'src/DTOs/shipments/getShipmentDto';
import { UpdateShipmentDto } from 'src/DTOs/shipments/updateShipmentDto';
import { ApiService } from 'src/services/global/api.service';


@Injectable({
  providedIn: 'root'
})
export class ShipmentsService {
  private readonly path = 'Shipments';

  constructor(private apiService: ApiService) { }

  getShipmentById(shipmentId: number): Observable<GetShipmentDto> {
    return this.apiService.getById<GetShipmentDto>(this.path, shipmentId);
  }

  getAllShipments(): Observable<GetShipmentDto[]> {
    return this.apiService.get<GetShipmentDto[]>(this.path);
  }

  createShipment(shipment: CreateShipmentDto): Observable<void> {
    return this.apiService.post<void, CreateShipmentDto>(this.path, shipment);
  }

  updateShipment(shipmentId: number, shipment: UpdateShipmentDto): Observable<void> {
    return this.apiService.put<void, UpdateShipmentDto>(`${this.path}/${shipmentId}`, shipment);
  }

  deleteShipment(shipmentId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${shipmentId}`);
  }
}
