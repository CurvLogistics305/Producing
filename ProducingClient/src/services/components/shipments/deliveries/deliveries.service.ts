import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateDeliveryDto } from 'src/DTOs/shipments/deliveries/createDeliveryDto';
import { GetDeliveryDto } from 'src/DTOs/shipments/deliveries/getDeliveryDto';
import { UpdateDeliveryDto } from 'src/DTOs/shipments/deliveries/updateDeliveryDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class DeliveriesService {
  private readonly path = 'Deliveries';

  constructor(private apiService: ApiService) { }

  getDeliveryById(deliveryId: number): Observable<GetDeliveryDto> {
    return this.apiService.getById<GetDeliveryDto>(`${this.path}`, deliveryId);
  }

  getAllDeliveries(): Observable<GetDeliveryDto[]> {
    return this.apiService.get<GetDeliveryDto[]>(this.path);
  }

  createDelivery(delivery: CreateDeliveryDto): Observable<GetDeliveryDto> {
    return this.apiService.post<GetDeliveryDto, CreateDeliveryDto>(this.path, delivery);
  }

  updateDelivery(deliveryId: number, delivery: UpdateDeliveryDto): Observable<void> {
    return this.apiService.put<void, UpdateDeliveryDto>(`${this.path}/${deliveryId}`, delivery);
  }

  deleteDelivery(deliveryId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${deliveryId}`);
  }
}