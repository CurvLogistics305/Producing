import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateDeliveryLocationDto } from 'src/DTOs/shipments/deliveries/deliveryLocations/createDeliveryLocationDto';
import { GetDeliveryLocationDto } from 'src/DTOs/shipments/deliveries/deliveryLocations/getDeliveryLocationDto';
import { UpdateDeliveryLocationDto } from 'src/DTOs/shipments/deliveries/deliveryLocations/updateDeliveryLocationDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class DeliveryLocationsService {
  export class DeliveryLocationService {
  private readonly path = 'DeliveryLocations';

  constructor(private apiService: ApiService) { }

  getDeliveryLocationById(deliveryLocationId: number): Observable<GetDeliveryLocationDto> {
    return this.apiService.getById<GetDeliveryLocationDto>(`${this.path}`, deliveryLocationId);
  }

  getAllDeliveryLocations(): Observable<GetDeliveryLocationDto[]> {
    return this.apiService.get<GetDeliveryLocationDto[]>(this.path);
  }

  createDeliveryLocation(deliveryLocation: CreateDeliveryLocationDto): Observable<void> {
    return this.apiService.post<void, CreateDeliveryLocationDto>(this.path, deliveryLocation);
  }

  updateDeliveryLocation(deliveryLocationId: number, deliveryLocation: UpdateDeliveryLocationDto): Observable<void> {
    return this.apiService.put<void, UpdateDeliveryLocationDto>(`${this.path}/${deliveryLocationId}`, deliveryLocation);
  }

  deleteDeliveryLocation(deliveryLocationId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${deliveryLocationId}`);
  }
}

