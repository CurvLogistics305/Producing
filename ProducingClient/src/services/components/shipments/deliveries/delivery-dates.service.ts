import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateDeliveryDateDto } from 'src/DTOs/shipments/deliveries/deliveryDates/createDeliveryDateDto';
import { GetDeliveryDateDto } from 'src/DTOs/shipments/deliveries/deliveryDates/getDeliveryDateDto';
import { UpdateDeliveryDateDto } from 'src/DTOs/shipments/deliveries/deliveryDates/updateDeliveryDateDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class DeliveryDatesService {
  private readonly path = 'DeliveryDates';

  constructor(private apiService: ApiService) { }

  getDeliveryDateById(deliveryDateId: number): Observable<GetDeliveryDateDto> {
    return this.apiService.getById<GetDeliveryDateDto>(`${this.path}`, deliveryDateId);
  }

  getAllDeliveryDates(): Observable<GetDeliveryDateDto[]> {
    return this.apiService.get<GetDeliveryDateDto[]>(this.path);
  }

  createDeliveryDate(deliveryDate: CreateDeliveryDateDto): Observable<void> {
    return this.apiService.post<void, CreateDeliveryDateDto>(this.path, deliveryDate);
  }

  updateDeliveryDate(deliveryDateId: number, deliveryDate: UpdateDeliveryDateDto): Observable<void> {
    return this.apiService.put<void, UpdateDeliveryDateDto>(`${this.path}/${deliveryDateId}`, deliveryDate);
  }

  deleteDeliveryDate(deliveryDateId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${deliveryDateId}`);
  }
}
