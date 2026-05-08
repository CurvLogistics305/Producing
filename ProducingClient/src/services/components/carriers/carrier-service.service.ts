import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateCarrierServiceDto } from 'src/DTOs/carriers/carrierService/createCarrierServiceDto';
import { GetCarrierServiceDto } from 'src/DTOs/carriers/carrierService/getCarrierServiceDto';
import { UpdateCarrierServiceDto } from 'src/DTOs/carriers/carrierService/updateCarrierServiceDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class CarrierServiceService {
  private readonly path = 'CarrierServices';

  constructor(private apiService: ApiService) { }

  createCarrierService(carrierService: CreateCarrierServiceDto): Observable<void> {
    return this.apiService.post<void, CreateCarrierServiceDto>(this.path, carrierService);
  }

  getCarrierServiceById(serviceId: string): Observable<GetCarrierServiceDto> {
    return this.apiService.get<GetCarrierServiceDto>(`${this.path}/${serviceId}`);
  }

  getAllCarrierServices(): Observable<GetCarrierServiceDto[]> {
    return this.apiService.get<GetCarrierServiceDto[]>(this.path);
  }

  updateCarrierService(serviceId: string, carrierService: UpdateCarrierServiceDto): Observable<void> {
    return this.apiService.put<void, UpdateCarrierServiceDto>(`${this.path}/${serviceId}`, carrierService);
  }

  deleteCarrierService(serviceId: string): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${serviceId}`);
  }
}

