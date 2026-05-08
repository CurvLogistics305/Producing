import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateShipmentEndDateDto } from 'src/DTOs/shipments/dates/shipmentEndDate/createShipmentEndDateDto';
import { GetShipmentEndDateDto } from 'src/DTOs/shipments/dates/shipmentEndDate/getShipmentEndDateDto';
import { UpdateShipmentEndDateDto } from 'src/DTOs/shipments/dates/shipmentEndDate/updateShipmentEndDateDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ShipmentEndDateService {

  private readonly path = 'ShipmentEndDates';

  constructor(private apiService: ApiService) { }

  getShipmentEndDateById(shipmentEndDateId: number): Observable<GetShipmentEndDateDto> {
    return this.apiService.getById<GetShipmentEndDateDto>(`${this.path}/`, shipmentEndDateId);
  }

  getAllShipmentEndDates(): Observable<GetShipmentEndDateDto[]> {
    return this.apiService.get<GetShipmentEndDateDto[]>(this.path);
  }

  createShipmentEndDate(shipmentEndDate: CreateShipmentEndDateDto): Observable<void> {
    return this.apiService.post<void, CreateShipmentEndDateDto>(this.path, shipmentEndDate);
  }

  updateShipmentEndDate(shipmentEndDateId: number, shipmentEndDate: UpdateShipmentEndDateDto): Observable<void> {
    return this.apiService.put<void, UpdateShipmentEndDateDto>(`${this.path}/${shipmentEndDateId}`, shipmentEndDate);
  }

  deleteShipmentEndDate(shipmentEndDateId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${shipmentEndDateId}`);
  }
}
