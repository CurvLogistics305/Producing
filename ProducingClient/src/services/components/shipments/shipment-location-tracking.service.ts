import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateShipmentLocationTrackingDto } from 'src/DTOs/shipments/shipmentLocationTracking/createShipmentLocationTrackingDto';
import { GetShipmentLocationTrackingDto } from 'src/DTOs/shipments/shipmentLocationTracking/getShipmentLocationTrackingDto';
import { UpdateShipmentLocationTrackingDto } from 'src/DTOs/shipments/shipmentLocationTracking/updateShipmentLocationTrackingDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ShipmentLocationTrackingService {
  private readonly path = 'ShipmentLocationTrackings';

  constructor(private apiService: ApiService) { }

  getShipmentLocationTrackingById(shipmentLocationTrackingId: number): Observable<GetShipmentLocationTrackingDto> {
    return this.apiService.getById<GetShipmentLocationTrackingDto>(`${this.path}`, shipmentLocationTrackingId);
  }

  getAllShipmentLocationTrackings(): Observable<GetShipmentLocationTrackingDto[]> {
    return this.apiService.get<GetShipmentLocationTrackingDto[]>(this.path);
  }

  createShipmentLocationTracking(shipmentLocationTracking: CreateShipmentLocationTrackingDto): Observable<void> {
    return this.apiService.post<void, CreateShipmentLocationTrackingDto>(this.path, shipmentLocationTracking);
  }

  updateShipmentLocationTracking(shipmentLocationTrackingId: number, shipmentLocationTracking: UpdateShipmentLocationTrackingDto): Observable<void> {
    return this.apiService.put<void, UpdateShipmentLocationTrackingDto>(`${this.path}/${shipmentLocationTrackingId}`, shipmentLocationTracking);
  }

  deleteShipmentLocationTracking(shipmentLocationTrackingId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${shipmentLocationTrackingId}`);
  }
}
