import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateCarrierStatusDto } from 'src/DTOs/carriers/carrierStatus/createCarrierStatusDto';
import { GetCarrierStatusDto } from 'src/DTOs/carriers/carrierStatus/getCarrierStatusDto';
import { UpdateCarrierStatusDto } from 'src/DTOs/carriers/carrierStatus/updateCarrierStatusDto';
import { ApiService } from 'src/services/global/api.service';

@Injectable({
  providedIn: 'root'
})
export class CarrierStatusService {
  private readonly path = 'CarrierStatuses';

  constructor(private apiService: ApiService) { }

  getAllCarrierStatuses(): Observable<GetCarrierStatusDto[]> {
    return this.apiService.get<GetCarrierStatusDto[]>(this.path);
  }

  getCarrierStatusById(carrierStatusId: number): Observable<GetCarrierStatusDto> {
    return this.apiService.get<GetCarrierStatusDto>(`${this.path}/${carrierStatusId}`);
  }

  createCarrierStatus(carrierStatusDto: CreateCarrierStatusDto): Observable<GetCarrierStatusDto> {
    return this.apiService.post<GetCarrierStatusDto, CreateCarrierStatusDto>(
      this.path,
      carrierStatusDto
    );
  }

  updateCarrierStatus(carrierStatusId: number, status: UpdateCarrierStatusDto): Observable<void> {
    return this.apiService.put<void, UpdateCarrierStatusDto>(`${this.path}/${carrierStatusId}`, status);
  }

  deleteCarrierStatus(carrierStatusId: number): Observable<void> {
    return this.apiService.delete<void>(`${this.path}/${carrierStatusId}`);
  }
}
