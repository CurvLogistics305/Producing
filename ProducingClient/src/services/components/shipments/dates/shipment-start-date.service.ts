import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateShipmentStartDateDto } from 'src/DTOs/shipments/dates/shipmentDate/createShipmentStartDateDto';
import { GetShipmentStartDateDto } from 'src/DTOs/shipments/dates/shipmentDate/getShipmentStartDateDto';
import { UpdateShipmentStartDateDto } from 'src/DTOs/shipments/dates/shipmentDate/updateShipmentStartDateDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class ShipmentStartDateService {
  private readonly path = 'ShipmentStartDates';

  constructor(private apiService: ApiService) { }

  getShipmentStartDateById(shipmentStartDateId: number): Observable<GetShipmentStartDateDto> {
    return this.apiService.getById<GetShipmentStartDateDto>(`${this.path}`, shipmentStartDateId);
  }

  getAllShipmentStartDates(): Observable<GetShipmentStartDateDto[]> {
    return this.apiService.get<GetShipmentStartDateDto[]>(this.path);
  }

  createShipmentStartDate(shipmentStartDate: CreateShipmentStartDateDto): Observable<void> {
    return this.apiService.post<void, CreateShipmentStartDateDto>(this.path, shipmentStartDate);
  }

  updateShipmentStartDate(shipmentStartDateId: number, shipmentStartDate: UpdateShipmentStartDateDto): Observable<void> {
    return this.apiService.put<void, UpdateShipmentStartDateDto>(`${this.path}/${shipmentStartDateId}`, shipmentStartDate);
  }

  deleteShipmentStartDate(shipmentStartDateId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${shipmentStartDateId}`);
  }
}
