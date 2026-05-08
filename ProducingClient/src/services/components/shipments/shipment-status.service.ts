import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateShipmentStatusDto } from 'src/DTOs/shipments/shipmentStatus/createShipmentStatusDto';
import { GetShipmentStatusDto } from 'src/DTOs/shipments/shipmentStatus/getShipmentStatusDto';
import { UpdateShipmentStatusDto } from 'src/DTOs/shipments/shipmentStatus/updateShipmentStatusDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ShipmentStatusService {

  private readonly path = 'ShipmentStatuses';

  constructor(private apiService: ApiService) { }

  getShipmentStatusById(shipmentStatusId: number): Observable<GetShipmentStatusDto> {
    return this.apiService.getById<GetShipmentStatusDto>(this.path, shipmentStatusId);
  }

  getAllShipmentStatuses(): Observable<GetShipmentStatusDto[]> {
    return this.apiService.get<GetShipmentStatusDto[]>(this.path);
  }

  createShipmentStatus(shipmentStatus: CreateShipmentStatusDto): Observable<void> {
    return this.apiService.post<void, CreateShipmentStatusDto>(this.path, shipmentStatus);
  }

  updateShipmentStatus(shipmentStatusId: number, shipmentStatus: UpdateShipmentStatusDto): Observable<void> {
    return this.apiService.put<void, UpdateShipmentStatusDto>(`${this.path}/${shipmentStatusId}`, shipmentStatus);
  }

  deleteShipmentStatus(shipmentStatusId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${shipmentStatusId}`);
  }
}
